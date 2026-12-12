using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000571 RID: 1393
	public class BasicOcspRespGenerator
	{
		// Token: 0x06002BAF RID: 11183 RVA: 0x000E6060 File Offset: 0x000E5060
		public BasicOcspRespGenerator(RespID responderID)
		{
			this.responderID = responderID;
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000E6088 File Offset: 0x000E5088
		public BasicOcspRespGenerator(AsymmetricKeyParameter publicKey)
		{
			this.responderID = new RespID(publicKey);
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000E60B4 File Offset: 0x000E50B4
		public void AddResponse(CertificateID certID, CertificateStatus certStatus)
		{
			this.list.Add(new BasicOcspRespGenerator.ResponseObject(certID, certStatus, DateTime.UtcNow, null));
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000E60DC File Offset: 0x000E50DC
		public void AddResponse(CertificateID certID, CertificateStatus certStatus, X509Extensions singleExtensions)
		{
			this.list.Add(new BasicOcspRespGenerator.ResponseObject(certID, certStatus, DateTime.UtcNow, singleExtensions));
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000E6104 File Offset: 0x000E5104
		public void AddResponse(CertificateID certID, CertificateStatus certStatus, DateTime nextUpdate, X509Extensions singleExtensions)
		{
			this.list.Add(new BasicOcspRespGenerator.ResponseObject(certID, certStatus, DateTime.UtcNow, nextUpdate, singleExtensions));
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000E612C File Offset: 0x000E512C
		public void AddResponse(CertificateID certID, CertificateStatus certStatus, DateTime thisUpdate, DateTime nextUpdate, X509Extensions singleExtensions)
		{
			this.list.Add(new BasicOcspRespGenerator.ResponseObject(certID, certStatus, thisUpdate, nextUpdate, singleExtensions));
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000E6154 File Offset: 0x000E5154
		public void SetResponseExtensions(X509Extensions responseExtensions)
		{
			this.responseExtensions = responseExtensions;
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000E6168 File Offset: 0x000E5168
		private BasicOcspResp GenerateResponse(ISignatureFactory signatureCalculator, X509Certificate[] chain, DateTime producedAt)
		{
			AlgorithmIdentifier algorithmIdentifier = (AlgorithmIdentifier)signatureCalculator.AlgorithmDetails;
			DerObjectIdentifier algorithm = algorithmIdentifier.Algorithm;
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.list)
			{
				BasicOcspRespGenerator.ResponseObject responseObject = (BasicOcspRespGenerator.ResponseObject)obj;
				try
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { responseObject.ToResponse() });
				}
				catch (Exception ex)
				{
					throw new OcspException("exception creating Request", ex);
				}
			}
			ResponseData responseData = new ResponseData(this.responderID.ToAsn1Object(), new DerGeneralizedTime(producedAt), new DerSequence(asn1EncodableVector), this.responseExtensions);
			DerBitString derBitString = null;
			try
			{
				IStreamCalculator streamCalculator = signatureCalculator.CreateCalculator();
				byte[] derEncoded = responseData.GetDerEncoded();
				streamCalculator.Stream.Write(derEncoded, 0, derEncoded.Length);
				Platform.Dispose(streamCalculator.Stream);
				derBitString = new DerBitString(((IBlockResult)streamCalculator.GetResult()).Collect());
			}
			catch (Exception ex2)
			{
				throw new OcspException("exception processing TBSRequest: " + ex2, ex2);
			}
			AlgorithmIdentifier sigAlgID = OcspUtilities.GetSigAlgID(algorithm);
			DerSequence derSequence = null;
			if (chain != null && chain.Length > 0)
			{
				Asn1EncodableVector asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[0]);
				try
				{
					for (int num = 0; num != chain.Length; num++)
					{
						asn1EncodableVector2.Add(new Asn1Encodable[] { X509CertificateStructure.GetInstance(Asn1Object.FromByteArray(chain[num].GetEncoded())) });
					}
				}
				catch (IOException ex3)
				{
					throw new OcspException("error processing certs", ex3);
				}
				catch (CertificateEncodingException ex4)
				{
					throw new OcspException("error encoding certs", ex4);
				}
				derSequence = new DerSequence(asn1EncodableVector2);
			}
			return new BasicOcspResp(new BasicOcspResponse(responseData, sigAlgID, derBitString, derSequence));
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000E6394 File Offset: 0x000E5394
		public BasicOcspResp Generate(string signingAlgorithm, AsymmetricKeyParameter privateKey, X509Certificate[] chain, DateTime thisUpdate)
		{
			return this.Generate(signingAlgorithm, privateKey, chain, thisUpdate, null);
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000E63B0 File Offset: 0x000E53B0
		public BasicOcspResp Generate(string signingAlgorithm, AsymmetricKeyParameter privateKey, X509Certificate[] chain, DateTime producedAt, SecureRandom random)
		{
			if (signingAlgorithm == null)
			{
				throw new ArgumentException("no signing algorithm specified");
			}
			return this.GenerateResponse(new Asn1SignatureFactory(signingAlgorithm, privateKey, random), chain, producedAt);
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000E63E0 File Offset: 0x000E53E0
		public BasicOcspResp Generate(ISignatureFactory signatureCalculatorFactory, X509Certificate[] chain, DateTime producedAt)
		{
			if (signatureCalculatorFactory == null)
			{
				throw new ArgumentException("no signature calculator specified");
			}
			return this.GenerateResponse(signatureCalculatorFactory, chain, producedAt);
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x000E6404 File Offset: 0x000E5404
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return OcspUtilities.AlgNames;
			}
		}

		// Token: 0x040015FC RID: 5628
		private readonly IList list = Platform.CreateArrayList();

		// Token: 0x040015FD RID: 5629
		private X509Extensions responseExtensions;

		// Token: 0x040015FE RID: 5630
		private RespID responderID;

		// Token: 0x02000572 RID: 1394
		private class ResponseObject
		{
			// Token: 0x06002BBB RID: 11195 RVA: 0x000E6418 File Offset: 0x000E5418
			public ResponseObject(CertificateID certId, CertificateStatus certStatus, DateTime thisUpdate, X509Extensions extensions)
				: this(certId, certStatus, new DerGeneralizedTime(thisUpdate), null, extensions)
			{
			}

			// Token: 0x06002BBC RID: 11196 RVA: 0x000E6438 File Offset: 0x000E5438
			public ResponseObject(CertificateID certId, CertificateStatus certStatus, DateTime thisUpdate, DateTime nextUpdate, X509Extensions extensions)
				: this(certId, certStatus, new DerGeneralizedTime(thisUpdate), new DerGeneralizedTime(nextUpdate), extensions)
			{
			}

			// Token: 0x06002BBD RID: 11197 RVA: 0x000E645C File Offset: 0x000E545C
			private ResponseObject(CertificateID certId, CertificateStatus certStatus, DerGeneralizedTime thisUpdate, DerGeneralizedTime nextUpdate, X509Extensions extensions)
			{
				this.certId = certId;
				if (certStatus == null)
				{
					this.certStatus = new CertStatus();
				}
				else if (certStatus is UnknownStatus)
				{
					this.certStatus = new CertStatus(2, DerNull.Instance);
				}
				else
				{
					RevokedStatus revokedStatus = (RevokedStatus)certStatus;
					CrlReason crlReason = (revokedStatus.HasRevocationReason ? new CrlReason(revokedStatus.RevocationReason) : null);
					this.certStatus = new CertStatus(new RevokedInfo(new DerGeneralizedTime(revokedStatus.RevocationTime), crlReason));
				}
				this.thisUpdate = thisUpdate;
				this.nextUpdate = nextUpdate;
				this.extensions = extensions;
			}

			// Token: 0x06002BBE RID: 11198 RVA: 0x000E64F4 File Offset: 0x000E54F4
			public SingleResponse ToResponse()
			{
				return new SingleResponse(this.certId.ToAsn1Object(), this.certStatus, this.thisUpdate, this.nextUpdate, this.extensions);
			}

			// Token: 0x040015FF RID: 5631
			internal CertificateID certId;

			// Token: 0x04001600 RID: 5632
			internal CertStatus certStatus;

			// Token: 0x04001601 RID: 5633
			internal DerGeneralizedTime thisUpdate;

			// Token: 0x04001602 RID: 5634
			internal DerGeneralizedTime nextUpdate;

			// Token: 0x04001603 RID: 5635
			internal X509Extensions extensions;
		}
	}
}
