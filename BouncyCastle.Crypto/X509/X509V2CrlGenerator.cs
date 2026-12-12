using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000674 RID: 1652
	public class X509V2CrlGenerator
	{
		// Token: 0x06003476 RID: 13430 RVA: 0x0011D89C File Offset: 0x0011C89C
		public X509V2CrlGenerator()
		{
			this.tbsGen = new V2TbsCertListGenerator();
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x0011D8C8 File Offset: 0x0011C8C8
		public void Reset()
		{
			this.tbsGen = new V2TbsCertListGenerator();
			this.extGenerator.Reset();
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x0011D8EC File Offset: 0x0011C8EC
		public void SetIssuerDN(X509Name issuer)
		{
			this.tbsGen.SetIssuer(issuer);
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x0011D908 File Offset: 0x0011C908
		public void SetThisUpdate(DateTime date)
		{
			this.tbsGen.SetThisUpdate(new Time(date));
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x0011D928 File Offset: 0x0011C928
		public void SetNextUpdate(DateTime date)
		{
			this.tbsGen.SetNextUpdate(new Time(date));
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x0011D948 File Offset: 0x0011C948
		public void AddCrlEntry(BigInteger userCertificate, DateTime revocationDate, int reason)
		{
			this.tbsGen.AddCrlEntry(new DerInteger(userCertificate), new Time(revocationDate), reason);
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x0011D970 File Offset: 0x0011C970
		public void AddCrlEntry(BigInteger userCertificate, DateTime revocationDate, int reason, DateTime invalidityDate)
		{
			this.tbsGen.AddCrlEntry(new DerInteger(userCertificate), new Time(revocationDate), reason, new DerGeneralizedTime(invalidityDate));
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x0011D99C File Offset: 0x0011C99C
		public void AddCrlEntry(BigInteger userCertificate, DateTime revocationDate, X509Extensions extensions)
		{
			this.tbsGen.AddCrlEntry(new DerInteger(userCertificate), new Time(revocationDate), extensions);
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x0011D9C4 File Offset: 0x0011C9C4
		public void AddCrl(X509Crl other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			ISet revokedCertificates = other.GetRevokedCertificates();
			if (revokedCertificates != null)
			{
				foreach (object obj in revokedCertificates)
				{
					X509CrlEntry x509CrlEntry = (X509CrlEntry)obj;
					try
					{
						this.tbsGen.AddCrlEntry(Asn1Sequence.GetInstance(Asn1Object.FromByteArray(x509CrlEntry.GetEncoded())));
					}
					catch (IOException ex)
					{
						throw new CrlException("exception processing encoding of CRL", ex);
					}
				}
			}
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x0011DA7C File Offset: 0x0011CA7C
		[Obsolete("Not needed if Generate used with an ISignatureFactory")]
		public void SetSignatureAlgorithm(string signatureAlgorithm)
		{
			this.signatureAlgorithm = signatureAlgorithm;
			try
			{
				this.sigOID = X509Utilities.GetAlgorithmOid(signatureAlgorithm);
			}
			catch (Exception ex)
			{
				throw new ArgumentException("Unknown signature type requested", ex);
			}
			this.sigAlgId = X509Utilities.GetSigAlgID(this.sigOID, signatureAlgorithm);
			this.tbsGen.SetSignature(this.sigAlgId);
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x0011DAEC File Offset: 0x0011CAEC
		public void AddExtension(string oid, bool critical, Asn1Encodable extensionValue)
		{
			this.extGenerator.AddExtension(new DerObjectIdentifier(oid), critical, extensionValue);
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x0011DB0C File Offset: 0x0011CB0C
		public void AddExtension(DerObjectIdentifier oid, bool critical, Asn1Encodable extensionValue)
		{
			this.extGenerator.AddExtension(oid, critical, extensionValue);
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x0011DB28 File Offset: 0x0011CB28
		public void AddExtension(string oid, bool critical, byte[] extensionValue)
		{
			this.extGenerator.AddExtension(new DerObjectIdentifier(oid), critical, new DerOctetString(extensionValue));
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x0011DB50 File Offset: 0x0011CB50
		public void AddExtension(DerObjectIdentifier oid, bool critical, byte[] extensionValue)
		{
			this.extGenerator.AddExtension(oid, critical, new DerOctetString(extensionValue));
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x0011DB70 File Offset: 0x0011CB70
		[Obsolete("Use Generate with an ISignatureFactory")]
		public X509Crl Generate(AsymmetricKeyParameter privateKey)
		{
			return this.Generate(privateKey, null);
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x0011DB88 File Offset: 0x0011CB88
		[Obsolete("Use Generate with an ISignatureFactory")]
		public X509Crl Generate(AsymmetricKeyParameter privateKey, SecureRandom random)
		{
			return this.Generate(new Asn1SignatureFactory(this.signatureAlgorithm, privateKey, random));
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x0011DBA8 File Offset: 0x0011CBA8
		public X509Crl Generate(ISignatureFactory signatureCalculatorFactory)
		{
			this.tbsGen.SetSignature((AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails);
			TbsCertificateList tbsCertificateList = this.GenerateCertList();
			IStreamCalculator streamCalculator = signatureCalculatorFactory.CreateCalculator();
			byte[] derEncoded = tbsCertificateList.GetDerEncoded();
			streamCalculator.Stream.Write(derEncoded, 0, derEncoded.Length);
			Platform.Dispose(streamCalculator.Stream);
			return this.GenerateJcaObject(tbsCertificateList, (AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails, ((IBlockResult)streamCalculator.GetResult()).Collect());
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x0011DC20 File Offset: 0x0011CC20
		private TbsCertificateList GenerateCertList()
		{
			if (!this.extGenerator.IsEmpty)
			{
				this.tbsGen.SetExtensions(this.extGenerator.Generate());
			}
			return this.tbsGen.GenerateTbsCertList();
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x0011DC5C File Offset: 0x0011CC5C
		private X509Crl GenerateJcaObject(TbsCertificateList tbsCrl, AlgorithmIdentifier algId, byte[] signature)
		{
			return new X509Crl(CertificateList.GetInstance(new DerSequence(new Asn1Encodable[]
			{
				tbsCrl,
				algId,
				new DerBitString(signature)
			})));
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06003489 RID: 13449 RVA: 0x0011DC94 File Offset: 0x0011CC94
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return X509Utilities.GetAlgNames();
			}
		}

		// Token: 0x04001A24 RID: 6692
		private readonly X509ExtensionsGenerator extGenerator = new X509ExtensionsGenerator();

		// Token: 0x04001A25 RID: 6693
		private V2TbsCertListGenerator tbsGen;

		// Token: 0x04001A26 RID: 6694
		private DerObjectIdentifier sigOID;

		// Token: 0x04001A27 RID: 6695
		private AlgorithmIdentifier sigAlgId;

		// Token: 0x04001A28 RID: 6696
		private string signatureAlgorithm;
	}
}
