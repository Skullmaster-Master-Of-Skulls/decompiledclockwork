using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000265 RID: 613
	public class CmsEnvelopedDataParser : CmsContentInfoParser
	{
		// Token: 0x06000EC8 RID: 3784 RVA: 0x0003A480 File Offset: 0x00039480
		public CmsEnvelopedDataParser(byte[] envelopedData)
			: this(new MemoryStream(envelopedData, false))
		{
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0003A49C File Offset: 0x0003949C
		public CmsEnvelopedDataParser(Stream envelopedData)
			: base(envelopedData)
		{
			this._attrNotRead = true;
			this.envelopedData = new EnvelopedDataParser((Asn1SequenceParser)this.contentInfo.GetContent(16));
			Asn1Set instance = Asn1Set.GetInstance(this.envelopedData.GetRecipientInfos().ToAsn1Object());
			EncryptedContentInfoParser encryptedContentInfo = this.envelopedData.GetEncryptedContentInfo();
			this._encAlg = encryptedContentInfo.ContentEncryptionAlgorithm;
			CmsReadable cmsReadable = new CmsProcessableInputStream(((Asn1OctetStringParser)encryptedContentInfo.GetEncryptedContent(4)).GetOctetStream());
			CmsSecureReadable cmsSecureReadable = new CmsEnvelopedHelper.CmsEnvelopedSecureReadable(this._encAlg, cmsReadable);
			this.recipientInfoStore = CmsEnvelopedHelper.BuildRecipientInformationStore(instance, cmsSecureReadable);
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0003A534 File Offset: 0x00039534
		public AlgorithmIdentifier EncryptionAlgorithmID
		{
			get
			{
				return this._encAlg;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0003A548 File Offset: 0x00039548
		public string EncryptionAlgOid
		{
			get
			{
				return this._encAlg.Algorithm.Id;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0003A568 File Offset: 0x00039568
		public Asn1Object EncryptionAlgParams
		{
			get
			{
				Asn1Encodable parameters = this._encAlg.Parameters;
				if (parameters != null)
				{
					return parameters.ToAsn1Object();
				}
				return null;
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0003A58C File Offset: 0x0003958C
		public RecipientInformationStore GetRecipientInfos()
		{
			return this.recipientInfoStore;
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003A5A0 File Offset: 0x000395A0
		public Org.BouncyCastle.Asn1.Cms.AttributeTable GetUnprotectedAttributes()
		{
			if (this._unprotectedAttributes == null && this._attrNotRead)
			{
				Asn1SetParser unprotectedAttrs = this.envelopedData.GetUnprotectedAttrs();
				this._attrNotRead = false;
				if (unprotectedAttrs != null)
				{
					Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
					IAsn1Convertible asn1Convertible;
					while ((asn1Convertible = unprotectedAttrs.ReadObject()) != null)
					{
						Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)asn1Convertible;
						asn1EncodableVector.Add(new Asn1Encodable[] { asn1SequenceParser.ToAsn1Object() });
					}
					this._unprotectedAttributes = new Org.BouncyCastle.Asn1.Cms.AttributeTable(new DerSet(asn1EncodableVector));
				}
			}
			return this._unprotectedAttributes;
		}

		// Token: 0x04000945 RID: 2373
		internal RecipientInformationStore recipientInfoStore;

		// Token: 0x04000946 RID: 2374
		internal EnvelopedDataParser envelopedData;

		// Token: 0x04000947 RID: 2375
		private AlgorithmIdentifier _encAlg;

		// Token: 0x04000948 RID: 2376
		private Org.BouncyCastle.Asn1.Cms.AttributeTable _unprotectedAttributes;

		// Token: 0x04000949 RID: 2377
		private bool _attrNotRead;
	}
}
