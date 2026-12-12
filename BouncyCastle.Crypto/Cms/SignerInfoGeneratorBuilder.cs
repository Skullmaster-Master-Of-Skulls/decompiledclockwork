using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200029C RID: 668
	public class SignerInfoGeneratorBuilder
	{
		// Token: 0x0600104B RID: 4171 RVA: 0x000419A4 File Offset: 0x000409A4
		public SignerInfoGeneratorBuilder SetDirectSignature(bool hasNoSignedAttributes)
		{
			this.directSignature = hasNoSignedAttributes;
			return this;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x000419BC File Offset: 0x000409BC
		public SignerInfoGeneratorBuilder WithSignedAttributeGenerator(CmsAttributeTableGenerator signedGen)
		{
			this.signedGen = signedGen;
			return this;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x000419D4 File Offset: 0x000409D4
		public SignerInfoGeneratorBuilder WithUnsignedAttributeGenerator(CmsAttributeTableGenerator unsignedGen)
		{
			this.unsignedGen = unsignedGen;
			return this;
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x000419EC File Offset: 0x000409EC
		public SignerInfoGenerator Build(ISignatureFactory contentSigner, X509Certificate certificate)
		{
			SignerIdentifier signerIdentifier = new SignerIdentifier(new IssuerAndSerialNumber(certificate.IssuerDN, new DerInteger(certificate.SerialNumber)));
			SignerInfoGenerator signerInfoGenerator = this.CreateGenerator(contentSigner, signerIdentifier);
			signerInfoGenerator.setAssociatedCertificate(certificate);
			return signerInfoGenerator;
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00041A28 File Offset: 0x00040A28
		public SignerInfoGenerator Build(ISignatureFactory signerFactory, byte[] subjectKeyIdentifier)
		{
			SignerIdentifier signerIdentifier = new SignerIdentifier(new DerOctetString(subjectKeyIdentifier));
			return this.CreateGenerator(signerFactory, signerIdentifier);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00041A4C File Offset: 0x00040A4C
		private SignerInfoGenerator CreateGenerator(ISignatureFactory contentSigner, SignerIdentifier sigId)
		{
			if (this.directSignature)
			{
				return new SignerInfoGenerator(sigId, contentSigner, true);
			}
			if (this.signedGen != null || this.unsignedGen != null)
			{
				if (this.signedGen == null)
				{
					this.signedGen = new DefaultSignedAttributeTableGenerator();
				}
				return new SignerInfoGenerator(sigId, contentSigner, this.signedGen, this.unsignedGen);
			}
			return new SignerInfoGenerator(sigId, contentSigner);
		}

		// Token: 0x040009FE RID: 2558
		private bool directSignature;

		// Token: 0x040009FF RID: 2559
		private CmsAttributeTableGenerator signedGen;

		// Token: 0x04000A00 RID: 2560
		private CmsAttributeTableGenerator unsignedGen;
	}
}
