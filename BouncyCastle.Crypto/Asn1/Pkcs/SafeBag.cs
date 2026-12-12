using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000F5 RID: 245
	public class SafeBag : Asn1Encodable
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x00019A34 File Offset: 0x00018A34
		public SafeBag(DerObjectIdentifier oid, Asn1Object obj)
		{
			this.bagID = oid;
			this.bagValue = obj;
			this.bagAttributes = null;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00019A5C File Offset: 0x00018A5C
		public SafeBag(DerObjectIdentifier oid, Asn1Object obj, Asn1Set bagAttributes)
		{
			this.bagID = oid;
			this.bagValue = obj;
			this.bagAttributes = bagAttributes;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00019A84 File Offset: 0x00018A84
		public SafeBag(Asn1Sequence seq)
		{
			this.bagID = (DerObjectIdentifier)seq[0];
			this.bagValue = ((DerTaggedObject)seq[1]).GetObject();
			if (seq.Count == 3)
			{
				this.bagAttributes = (Asn1Set)seq[2];
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00019ADC File Offset: 0x00018ADC
		public DerObjectIdentifier BagID
		{
			get
			{
				return this.bagID;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00019AF0 File Offset: 0x00018AF0
		public Asn1Object BagValue
		{
			get
			{
				return this.bagValue;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00019B04 File Offset: 0x00018B04
		public Asn1Set BagAttributes
		{
			get
			{
				return this.bagAttributes;
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00019B18 File Offset: 0x00018B18
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.bagID,
				new DerTaggedObject(0, this.bagValue)
			});
			if (this.bagAttributes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.bagAttributes });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000473 RID: 1139
		private readonly DerObjectIdentifier bagID;

		// Token: 0x04000474 RID: 1140
		private readonly Asn1Object bagValue;

		// Token: 0x04000475 RID: 1141
		private readonly Asn1Set bagAttributes;
	}
}
