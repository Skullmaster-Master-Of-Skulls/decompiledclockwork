using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000042 RID: 66
	public class ContentInfoParser
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x00007C00 File Offset: 0x00006C00
		public ContentInfoParser(Asn1SequenceParser seq)
		{
			this.contentType = (DerObjectIdentifier)seq.ReadObject();
			this.content = (Asn1TaggedObjectParser)seq.ReadObject();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00007C38 File Offset: 0x00006C38
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00007C4C File Offset: 0x00006C4C
		public IAsn1Convertible GetContent(int tag)
		{
			if (this.content == null)
			{
				return null;
			}
			return this.content.GetObjectParser(tag, true);
		}

		// Token: 0x0400011B RID: 283
		private DerObjectIdentifier contentType;

		// Token: 0x0400011C RID: 284
		private Asn1TaggedObjectParser content;
	}
}
