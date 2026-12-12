using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000577 RID: 1399
	public class OcspReqGenerator
	{
		// Token: 0x06002BE2 RID: 11234 RVA: 0x000E6C84 File Offset: 0x000E5C84
		public void AddRequest(CertificateID certId)
		{
			this.list.Add(new OcspReqGenerator.RequestObject(certId, null));
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000E6CA4 File Offset: 0x000E5CA4
		public void AddRequest(CertificateID certId, X509Extensions singleRequestExtensions)
		{
			this.list.Add(new OcspReqGenerator.RequestObject(certId, singleRequestExtensions));
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000E6CC4 File Offset: 0x000E5CC4
		public void SetRequestorName(X509Name requestorName)
		{
			try
			{
				this.requestorName = new GeneralName(4, requestorName);
			}
			catch (Exception ex)
			{
				throw new ArgumentException("cannot encode principal", ex);
			}
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000E6D0C File Offset: 0x000E5D0C
		public void SetRequestorName(GeneralName requestorName)
		{
			this.requestorName = requestorName;
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000E6D20 File Offset: 0x000E5D20
		public void SetRequestExtensions(X509Extensions requestExtensions)
		{
			this.requestExtensions = requestExtensions;
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000E6D34 File Offset: 0x000E5D34
		private OcspReq GenerateRequest(DerObjectIdentifier signingAlgorithm, AsymmetricKeyParameter privateKey, X509Certificate[] chain, SecureRandom random)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.list)
			{
				OcspReqGenerator.RequestObject requestObject = (OcspReqGenerator.RequestObject)obj;
				try
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { requestObject.ToRequest() });
				}
				catch (Exception ex)
				{
					throw new OcspException("exception creating Request", ex);
				}
			}
			TbsRequest tbsRequest = new TbsRequest(this.requestorName, new DerSequence(asn1EncodableVector), this.requestExtensions);
			ISigner signer = null;
			Signature signature = null;
			if (signingAlgorithm != null)
			{
				if (this.requestorName == null)
				{
					throw new OcspException("requestorName must be specified if request is signed.");
				}
				try
				{
					signer = SignerUtilities.GetSigner(signingAlgorithm.Id);
					if (random != null)
					{
						signer.Init(true, new ParametersWithRandom(privateKey, random));
					}
					else
					{
						signer.Init(true, privateKey);
					}
				}
				catch (Exception ex2)
				{
					throw new OcspException("exception creating signature: " + ex2, ex2);
				}
				DerBitString derBitString = null;
				try
				{
					byte[] encoded = tbsRequest.GetEncoded();
					signer.BlockUpdate(encoded, 0, encoded.Length);
					derBitString = new DerBitString(signer.GenerateSignature());
				}
				catch (Exception ex3)
				{
					throw new OcspException("exception processing TBSRequest: " + ex3, ex3);
				}
				AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(signingAlgorithm, DerNull.Instance);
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
					catch (IOException ex4)
					{
						throw new OcspException("error processing certs", ex4);
					}
					catch (CertificateEncodingException ex5)
					{
						throw new OcspException("error encoding certs", ex5);
					}
					signature = new Signature(algorithmIdentifier, derBitString, new DerSequence(asn1EncodableVector2));
				}
				else
				{
					signature = new Signature(algorithmIdentifier, derBitString);
				}
			}
			return new OcspReq(new OcspRequest(tbsRequest, signature));
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000E6FAC File Offset: 0x000E5FAC
		public OcspReq Generate()
		{
			return this.GenerateRequest(null, null, null, null);
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000E6FC4 File Offset: 0x000E5FC4
		public OcspReq Generate(string signingAlgorithm, AsymmetricKeyParameter privateKey, X509Certificate[] chain)
		{
			return this.Generate(signingAlgorithm, privateKey, chain, null);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000E6FDC File Offset: 0x000E5FDC
		public OcspReq Generate(string signingAlgorithm, AsymmetricKeyParameter privateKey, X509Certificate[] chain, SecureRandom random)
		{
			if (signingAlgorithm == null)
			{
				throw new ArgumentException("no signing algorithm specified");
			}
			OcspReq ocspReq;
			try
			{
				DerObjectIdentifier algorithmOid = OcspUtilities.GetAlgorithmOid(signingAlgorithm);
				ocspReq = this.GenerateRequest(algorithmOid, privateKey, chain, random);
			}
			catch (ArgumentException)
			{
				throw new ArgumentException("unknown signing algorithm specified: " + signingAlgorithm);
			}
			return ocspReq;
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x000E703C File Offset: 0x000E603C
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return OcspUtilities.AlgNames;
			}
		}

		// Token: 0x04001608 RID: 5640
		private IList list = Platform.CreateArrayList();

		// Token: 0x04001609 RID: 5641
		private GeneralName requestorName = null;

		// Token: 0x0400160A RID: 5642
		private X509Extensions requestExtensions = null;

		// Token: 0x02000578 RID: 1400
		private class RequestObject
		{
			// Token: 0x06002BED RID: 11245 RVA: 0x000E707C File Offset: 0x000E607C
			public RequestObject(CertificateID certId, X509Extensions extensions)
			{
				this.certId = certId;
				this.extensions = extensions;
			}

			// Token: 0x06002BEE RID: 11246 RVA: 0x000E70A0 File Offset: 0x000E60A0
			public Request ToRequest()
			{
				return new Request(this.certId.ToAsn1Object(), this.extensions);
			}

			// Token: 0x0400160B RID: 5643
			internal CertificateID certId;

			// Token: 0x0400160C RID: 5644
			internal X509Extensions extensions;
		}
	}
}
