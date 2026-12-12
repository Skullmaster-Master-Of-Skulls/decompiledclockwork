using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000263 RID: 611
	public class CmsEnvelopedData
	{
		// Token: 0x06000EBA RID: 3770 RVA: 0x0003A01C File Offset: 0x0003901C
		public CmsEnvelopedData(byte[] envelopedData)
			: this(CmsUtilities.ReadContentInfo(envelopedData))
		{
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0003A038 File Offset: 0x00039038
		public CmsEnvelopedData(Stream envelopedData)
			: this(CmsUtilities.ReadContentInfo(envelopedData))
		{
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0003A054 File Offset: 0x00039054
		public CmsEnvelopedData(ContentInfo contentInfo)
		{
			this.contentInfo = contentInfo;
			EnvelopedData instance = EnvelopedData.GetInstance(contentInfo.Content);
			Asn1Set recipientInfos = instance.RecipientInfos;
			EncryptedContentInfo encryptedContentInfo = instance.EncryptedContentInfo;
			this.encAlg = encryptedContentInfo.ContentEncryptionAlgorithm;
			CmsReadable cmsReadable = new CmsProcessableByteArray(encryptedContentInfo.EncryptedContent.GetOctets());
			CmsSecureReadable cmsSecureReadable = new CmsEnvelopedHelper.CmsEnvelopedSecureReadable(this.encAlg, cmsReadable);
			this.recipientInfoStore = CmsEnvelopedHelper.BuildRecipientInformationStore(recipientInfos, cmsSecureReadable);
			this.unprotectedAttributes = instance.UnprotectedAttrs;
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0003A0D0 File Offset: 0x000390D0
		public AlgorithmIdentifier EncryptionAlgorithmID
		{
			get
			{
				return this.encAlg;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0003A0E4 File Offset: 0x000390E4
		public string EncryptionAlgOid
		{
			get
			{
				return this.encAlg.Algorithm.Id;
			}
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0003A104 File Offset: 0x00039104
		public RecipientInformationStore GetRecipientInfos()
		{
			return this.recipientInfoStore;
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0003A118 File Offset: 0x00039118
		public ContentInfo ContentInfo
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0003A12C File Offset: 0x0003912C
		public Org.BouncyCastle.Asn1.Cms.AttributeTable GetUnprotectedAttributes()
		{
			if (this.unprotectedAttributes == null)
			{
				return null;
			}
			return new Org.BouncyCastle.Asn1.Cms.AttributeTable(this.unprotectedAttributes);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0003A150 File Offset: 0x00039150
		public byte[] GetEncoded()
		{
			return this.contentInfo.GetEncoded();
		}

		// Token: 0x04000941 RID: 2369
		internal RecipientInformationStore recipientInfoStore;

		// Token: 0x04000942 RID: 2370
		internal ContentInfo contentInfo;

		// Token: 0x04000943 RID: 2371
		private AlgorithmIdentifier encAlg;

		// Token: 0x04000944 RID: 2372
		private Asn1Set unprotectedAttributes;
	}
}
