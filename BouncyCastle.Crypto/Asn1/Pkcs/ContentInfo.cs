using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E1 RID: 225
	public class ContentInfo : Asn1Encodable
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x00017528 File Offset: 0x00016528
		public static ContentInfo GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			ContentInfo contentInfo = obj as ContentInfo;
			if (contentInfo != null)
			{
				return contentInfo;
			}
			return new ContentInfo(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00017554 File Offset: 0x00016554
		private ContentInfo(Asn1Sequence seq)
		{
			this.contentType = (DerObjectIdentifier)seq[0];
			if (seq.Count > 1)
			{
				this.content = ((Asn1TaggedObject)seq[1]).GetObject();
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001759C File Offset: 0x0001659C
		public ContentInfo(DerObjectIdentifier contentType, Asn1Encodable content)
		{
			this.contentType = contentType;
			this.content = content;
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x000175C0 File Offset: 0x000165C0
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x000175D4 File Offset: 0x000165D4
		public Asn1Encodable Content
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000175E8 File Offset: 0x000165E8
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.contentType });
			if (this.content != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new BerTaggedObject(0, this.content)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x040003B5 RID: 949
		private readonly DerObjectIdentifier contentType;

		// Token: 0x040003B6 RID: 950
		private readonly Asn1Encodable content;
	}
}
