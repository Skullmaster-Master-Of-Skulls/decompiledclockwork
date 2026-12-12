using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000048 RID: 72
	public class Evidence : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x000084D4 File Offset: 0x000074D4
		public Evidence(TimeStampTokenEvidence tstEvidence)
		{
			this.tstEvidence = tstEvidence;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000084F0 File Offset: 0x000074F0
		private Evidence(Asn1TaggedObject tagged)
		{
			if (tagged.TagNo == 0)
			{
				this.tstEvidence = TimeStampTokenEvidence.GetInstance(tagged, false);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00008518 File Offset: 0x00007518
		public static Evidence GetInstance(object obj)
		{
			if (obj is Evidence)
			{
				return (Evidence)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new Evidence(Asn1TaggedObject.GetInstance(obj));
			}
			throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00008564 File Offset: 0x00007564
		public virtual TimeStampTokenEvidence TstEvidence
		{
			get
			{
				return this.tstEvidence;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00008578 File Offset: 0x00007578
		public override Asn1Object ToAsn1Object()
		{
			if (this.tstEvidence != null)
			{
				return new DerTaggedObject(false, 0, this.tstEvidence);
			}
			return null;
		}

		// Token: 0x0400012F RID: 303
		private TimeStampTokenEvidence tstEvidence;
	}
}
