using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000671 RID: 1649
	public class X509V1CertificateGenerator
	{
		// Token: 0x0600343E RID: 13374 RVA: 0x0011CD1C File Offset: 0x0011BD1C
		public X509V1CertificateGenerator()
		{
			this.tbsGen = new V1TbsCertificateGenerator();
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x0011CD3C File Offset: 0x0011BD3C
		public void Reset()
		{
			this.tbsGen = new V1TbsCertificateGenerator();
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x0011CD54 File Offset: 0x0011BD54
		public void SetSerialNumber(BigInteger serialNumber)
		{
			if (serialNumber.SignValue <= 0)
			{
				throw new ArgumentException("serial number must be a positive integer", "serialNumber");
			}
			this.tbsGen.SetSerialNumber(new DerInteger(serialNumber));
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x0011CD8C File Offset: 0x0011BD8C
		public void SetIssuerDN(X509Name issuer)
		{
			this.tbsGen.SetIssuer(issuer);
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x0011CDA8 File Offset: 0x0011BDA8
		public void SetNotBefore(DateTime date)
		{
			this.tbsGen.SetStartDate(new Time(date));
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x0011CDC8 File Offset: 0x0011BDC8
		public void SetNotAfter(DateTime date)
		{
			this.tbsGen.SetEndDate(new Time(date));
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x0011CDE8 File Offset: 0x0011BDE8
		public void SetSubjectDN(X509Name subject)
		{
			this.tbsGen.SetSubject(subject);
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x0011CE04 File Offset: 0x0011BE04
		public void SetPublicKey(AsymmetricKeyParameter publicKey)
		{
			try
			{
				this.tbsGen.SetSubjectPublicKeyInfo(SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(publicKey));
			}
			catch (Exception ex)
			{
				throw new ArgumentException("unable to process key - " + ex.ToString());
			}
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x0011CE58 File Offset: 0x0011BE58
		[Obsolete("Not needed if Generate used with an ISignatureFactory")]
		public void SetSignatureAlgorithm(string signatureAlgorithm)
		{
			this.signatureAlgorithm = signatureAlgorithm;
			try
			{
				this.sigOID = X509Utilities.GetAlgorithmOid(signatureAlgorithm);
			}
			catch (Exception)
			{
				throw new ArgumentException("Unknown signature type requested", "signatureAlgorithm");
			}
			this.sigAlgId = X509Utilities.GetSigAlgID(this.sigOID, signatureAlgorithm);
			this.tbsGen.SetSignature(this.sigAlgId);
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x0011CECC File Offset: 0x0011BECC
		[Obsolete("Use Generate with an ISignatureFactory")]
		public X509Certificate Generate(AsymmetricKeyParameter privateKey)
		{
			return this.Generate(privateKey, null);
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x0011CEE4 File Offset: 0x0011BEE4
		[Obsolete("Use Generate with an ISignatureFactory")]
		public X509Certificate Generate(AsymmetricKeyParameter privateKey, SecureRandom random)
		{
			return this.Generate(new Asn1SignatureFactory(this.signatureAlgorithm, privateKey, random));
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x0011CF04 File Offset: 0x0011BF04
		public X509Certificate Generate(ISignatureFactory signatureCalculatorFactory)
		{
			this.tbsGen.SetSignature((AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails);
			TbsCertificateStructure tbsCertificateStructure = this.tbsGen.GenerateTbsCertificate();
			IStreamCalculator streamCalculator = signatureCalculatorFactory.CreateCalculator();
			byte[] derEncoded = tbsCertificateStructure.GetDerEncoded();
			streamCalculator.Stream.Write(derEncoded, 0, derEncoded.Length);
			Platform.Dispose(streamCalculator.Stream);
			return this.GenerateJcaObject(tbsCertificateStructure, (AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails, ((IBlockResult)streamCalculator.GetResult()).Collect());
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x0011CF80 File Offset: 0x0011BF80
		private X509Certificate GenerateJcaObject(TbsCertificateStructure tbsCert, AlgorithmIdentifier sigAlg, byte[] signature)
		{
			return new X509Certificate(new X509CertificateStructure(tbsCert, sigAlg, new DerBitString(signature)));
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x0011CFA0 File Offset: 0x0011BFA0
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return X509Utilities.GetAlgNames();
			}
		}

		// Token: 0x04001A18 RID: 6680
		private V1TbsCertificateGenerator tbsGen;

		// Token: 0x04001A19 RID: 6681
		private DerObjectIdentifier sigOID;

		// Token: 0x04001A1A RID: 6682
		private AlgorithmIdentifier sigAlgId;

		// Token: 0x04001A1B RID: 6683
		private string signatureAlgorithm;
	}
}
