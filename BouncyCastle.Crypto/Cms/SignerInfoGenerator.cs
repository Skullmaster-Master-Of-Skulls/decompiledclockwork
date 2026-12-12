using System;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200029B RID: 667
	public class SignerInfoGenerator
	{
		// Token: 0x06001046 RID: 4166 RVA: 0x000418D8 File Offset: 0x000408D8
		internal SignerInfoGenerator(SignerIdentifier sigId, ISignatureFactory signerFactory)
			: this(sigId, signerFactory, false)
		{
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x000418F0 File Offset: 0x000408F0
		internal SignerInfoGenerator(SignerIdentifier sigId, ISignatureFactory signerFactory, bool isDirectSignature)
		{
			this.sigId = sigId;
			this.contentSigner = signerFactory;
			this.isDirectSignature = isDirectSignature;
			if (this.isDirectSignature)
			{
				this.signedGen = null;
				this.unsignedGen = null;
				return;
			}
			this.signedGen = new DefaultSignedAttributeTableGenerator();
			this.unsignedGen = null;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00041944 File Offset: 0x00040944
		internal SignerInfoGenerator(SignerIdentifier sigId, ISignatureFactory contentSigner, CmsAttributeTableGenerator signedGen, CmsAttributeTableGenerator unsignedGen)
		{
			this.sigId = sigId;
			this.contentSigner = contentSigner;
			this.signedGen = signedGen;
			this.unsignedGen = unsignedGen;
			this.isDirectSignature = false;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0004197C File Offset: 0x0004097C
		internal void setAssociatedCertificate(X509Certificate certificate)
		{
			this.certificate = certificate;
		}

		// Token: 0x040009F8 RID: 2552
		internal X509Certificate certificate;

		// Token: 0x040009F9 RID: 2553
		internal ISignatureFactory contentSigner;

		// Token: 0x040009FA RID: 2554
		internal SignerIdentifier sigId;

		// Token: 0x040009FB RID: 2555
		internal CmsAttributeTableGenerator signedGen;

		// Token: 0x040009FC RID: 2556
		internal CmsAttributeTableGenerator unsignedGen;

		// Token: 0x040009FD RID: 2557
		private bool isDirectSignature;
	}
}
