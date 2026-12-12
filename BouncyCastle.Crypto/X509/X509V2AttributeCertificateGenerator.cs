using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000673 RID: 1651
	public class X509V2AttributeCertificateGenerator
	{
		// Token: 0x06003466 RID: 13414 RVA: 0x0011D570 File Offset: 0x0011C570
		public X509V2AttributeCertificateGenerator()
		{
			this.acInfoGen = new V2AttributeCertificateInfoGenerator();
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x0011D59C File Offset: 0x0011C59C
		public void Reset()
		{
			this.acInfoGen = new V2AttributeCertificateInfoGenerator();
			this.extGenerator.Reset();
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x0011D5C0 File Offset: 0x0011C5C0
		public void SetHolder(AttributeCertificateHolder holder)
		{
			this.acInfoGen.SetHolder(holder.holder);
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x0011D5E0 File Offset: 0x0011C5E0
		public void SetIssuer(AttributeCertificateIssuer issuer)
		{
			this.acInfoGen.SetIssuer(AttCertIssuer.GetInstance(issuer.form));
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x0011D604 File Offset: 0x0011C604
		public void SetSerialNumber(BigInteger serialNumber)
		{
			this.acInfoGen.SetSerialNumber(new DerInteger(serialNumber));
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x0011D624 File Offset: 0x0011C624
		public void SetNotBefore(DateTime date)
		{
			this.acInfoGen.SetStartDate(new DerGeneralizedTime(date));
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x0011D644 File Offset: 0x0011C644
		public void SetNotAfter(DateTime date)
		{
			this.acInfoGen.SetEndDate(new DerGeneralizedTime(date));
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x0011D664 File Offset: 0x0011C664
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
				throw new ArgumentException("Unknown signature type requested");
			}
			this.sigAlgId = X509Utilities.GetSigAlgID(this.sigOID, signatureAlgorithm);
			this.acInfoGen.SetSignature(this.sigAlgId);
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x0011D6D4 File Offset: 0x0011C6D4
		public void AddAttribute(X509Attribute attribute)
		{
			this.acInfoGen.AddAttribute(AttributeX509.GetInstance(attribute.ToAsn1Object()));
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x0011D6F8 File Offset: 0x0011C6F8
		public void SetIssuerUniqueId(bool[] iui)
		{
			throw Platform.CreateNotImplementedException("SetIssuerUniqueId()");
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x0011D710 File Offset: 0x0011C710
		public void AddExtension(string oid, bool critical, Asn1Encodable extensionValue)
		{
			this.extGenerator.AddExtension(new DerObjectIdentifier(oid), critical, extensionValue);
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x0011D730 File Offset: 0x0011C730
		public void AddExtension(string oid, bool critical, byte[] extensionValue)
		{
			this.extGenerator.AddExtension(new DerObjectIdentifier(oid), critical, extensionValue);
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x0011D750 File Offset: 0x0011C750
		[Obsolete("Use Generate with an ISignatureFactory")]
		public IX509AttributeCertificate Generate(AsymmetricKeyParameter privateKey)
		{
			return this.Generate(privateKey, null);
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x0011D768 File Offset: 0x0011C768
		[Obsolete("Use Generate with an ISignatureFactory")]
		public IX509AttributeCertificate Generate(AsymmetricKeyParameter privateKey, SecureRandom random)
		{
			return this.Generate(new Asn1SignatureFactory(this.signatureAlgorithm, privateKey, random));
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x0011D788 File Offset: 0x0011C788
		public IX509AttributeCertificate Generate(ISignatureFactory signatureCalculatorFactory)
		{
			if (!this.extGenerator.IsEmpty)
			{
				this.acInfoGen.SetExtensions(this.extGenerator.Generate());
			}
			AttributeCertificateInfo attributeCertificateInfo = this.acInfoGen.GenerateAttributeCertificateInfo();
			byte[] derEncoded = attributeCertificateInfo.GetDerEncoded();
			IStreamCalculator streamCalculator = signatureCalculatorFactory.CreateCalculator();
			streamCalculator.Stream.Write(derEncoded, 0, derEncoded.Length);
			Platform.Dispose(streamCalculator.Stream);
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				attributeCertificateInfo,
				(AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails
			});
			IX509AttributeCertificate ix509AttributeCertificate;
			try
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerBitString(((IBlockResult)streamCalculator.GetResult()).Collect())
				});
				ix509AttributeCertificate = new X509V2AttributeCertificate(AttributeCertificate.GetInstance(new DerSequence(asn1EncodableVector)));
			}
			catch (Exception ex)
			{
				throw new CertificateEncodingException("constructed invalid certificate", ex);
			}
			return ix509AttributeCertificate;
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06003475 RID: 13429 RVA: 0x0011D888 File Offset: 0x0011C888
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return X509Utilities.GetAlgNames();
			}
		}

		// Token: 0x04001A1F RID: 6687
		private readonly X509ExtensionsGenerator extGenerator = new X509ExtensionsGenerator();

		// Token: 0x04001A20 RID: 6688
		private V2AttributeCertificateInfoGenerator acInfoGen;

		// Token: 0x04001A21 RID: 6689
		private DerObjectIdentifier sigOID;

		// Token: 0x04001A22 RID: 6690
		private AlgorithmIdentifier sigAlgId;

		// Token: 0x04001A23 RID: 6691
		private string signatureAlgorithm;
	}
}
