using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000257 RID: 599
	public class CmsAuthenticatedDataParser : CmsContentInfoParser
	{
		// Token: 0x06000E85 RID: 3717 RVA: 0x00039370 File Offset: 0x00038370
		public CmsAuthenticatedDataParser(byte[] envelopedData)
			: this(new MemoryStream(envelopedData, false))
		{
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0003938C File Offset: 0x0003838C
		public CmsAuthenticatedDataParser(Stream envelopedData)
			: base(envelopedData)
		{
			this.authAttrNotRead = true;
			this.authData = new AuthenticatedDataParser((Asn1SequenceParser)this.contentInfo.GetContent(16));
			Asn1Set instance = Asn1Set.GetInstance(this.authData.GetRecipientInfos().ToAsn1Object());
			this.macAlg = this.authData.GetMacAlgorithm();
			ContentInfoParser enapsulatedContentInfo = this.authData.GetEnapsulatedContentInfo();
			CmsReadable cmsReadable = new CmsProcessableInputStream(((Asn1OctetStringParser)enapsulatedContentInfo.GetContent(4)).GetOctetStream());
			CmsSecureReadable cmsSecureReadable = new CmsEnvelopedHelper.CmsAuthenticatedSecureReadable(this.macAlg, cmsReadable);
			this._recipientInfoStore = CmsEnvelopedHelper.BuildRecipientInformationStore(instance, cmsSecureReadable);
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00039428 File Offset: 0x00038428
		public AlgorithmIdentifier MacAlgorithmID
		{
			get
			{
				return this.macAlg;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0003943C File Offset: 0x0003843C
		public string MacAlgOid
		{
			get
			{
				return this.macAlg.Algorithm.Id;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x0003945C File Offset: 0x0003845C
		public Asn1Object MacAlgParams
		{
			get
			{
				Asn1Encodable parameters = this.macAlg.Parameters;
				if (parameters != null)
				{
					return parameters.ToAsn1Object();
				}
				return null;
			}
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00039480 File Offset: 0x00038480
		public RecipientInformationStore GetRecipientInfos()
		{
			return this._recipientInfoStore;
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00039494 File Offset: 0x00038494
		public byte[] GetMac()
		{
			if (this.mac == null)
			{
				this.GetAuthAttrs();
				this.mac = this.authData.GetMac().GetOctets();
			}
			return Arrays.Clone(this.mac);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000394D4 File Offset: 0x000384D4
		public Org.BouncyCastle.Asn1.Cms.AttributeTable GetAuthAttrs()
		{
			if (this.authAttrs == null && this.authAttrNotRead)
			{
				Asn1SetParser asn1SetParser = this.authData.GetAuthAttrs();
				this.authAttrNotRead = false;
				if (asn1SetParser != null)
				{
					Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
					IAsn1Convertible asn1Convertible;
					while ((asn1Convertible = asn1SetParser.ReadObject()) != null)
					{
						Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)asn1Convertible;
						asn1EncodableVector.Add(new Asn1Encodable[] { asn1SequenceParser.ToAsn1Object() });
					}
					this.authAttrs = new Org.BouncyCastle.Asn1.Cms.AttributeTable(new DerSet(asn1EncodableVector));
				}
			}
			return this.authAttrs;
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00039558 File Offset: 0x00038558
		public Org.BouncyCastle.Asn1.Cms.AttributeTable GetUnauthAttrs()
		{
			if (this.unauthAttrs == null && this.unauthAttrNotRead)
			{
				Asn1SetParser asn1SetParser = this.authData.GetUnauthAttrs();
				this.unauthAttrNotRead = false;
				if (asn1SetParser != null)
				{
					Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
					IAsn1Convertible asn1Convertible;
					while ((asn1Convertible = asn1SetParser.ReadObject()) != null)
					{
						Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)asn1Convertible;
						asn1EncodableVector.Add(new Asn1Encodable[] { asn1SequenceParser.ToAsn1Object() });
					}
					this.unauthAttrs = new Org.BouncyCastle.Asn1.Cms.AttributeTable(new DerSet(asn1EncodableVector));
				}
			}
			return this.unauthAttrs;
		}

		// Token: 0x0400091C RID: 2332
		internal RecipientInformationStore _recipientInfoStore;

		// Token: 0x0400091D RID: 2333
		internal AuthenticatedDataParser authData;

		// Token: 0x0400091E RID: 2334
		private AlgorithmIdentifier macAlg;

		// Token: 0x0400091F RID: 2335
		private byte[] mac;

		// Token: 0x04000920 RID: 2336
		private Org.BouncyCastle.Asn1.Cms.AttributeTable authAttrs;

		// Token: 0x04000921 RID: 2337
		private Org.BouncyCastle.Asn1.Cms.AttributeTable unauthAttrs;

		// Token: 0x04000922 RID: 2338
		private bool authAttrNotRead;

		// Token: 0x04000923 RID: 2339
		private bool unauthAttrNotRead;
	}
}
