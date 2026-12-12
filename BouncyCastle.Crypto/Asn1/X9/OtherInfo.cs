using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x02000194 RID: 404
	public class OtherInfo : Asn1Encodable
	{
		// Token: 0x06000A5E RID: 2654 RVA: 0x0002A584 File Offset: 0x00029584
		public OtherInfo(KeySpecificInfo keyInfo, Asn1OctetString partyAInfo, Asn1OctetString suppPubInfo)
		{
			this.keyInfo = keyInfo;
			this.partyAInfo = partyAInfo;
			this.suppPubInfo = suppPubInfo;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0002A5AC File Offset: 0x000295AC
		public OtherInfo(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.keyInfo = new KeySpecificInfo((Asn1Sequence)enumerator.Current);
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				DerTaggedObject derTaggedObject = (DerTaggedObject)obj;
				if (derTaggedObject.TagNo == 0)
				{
					this.partyAInfo = (Asn1OctetString)derTaggedObject.GetObject();
				}
				else if (derTaggedObject.TagNo == 2)
				{
					this.suppPubInfo = (Asn1OctetString)derTaggedObject.GetObject();
				}
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0002A630 File Offset: 0x00029630
		public KeySpecificInfo KeyInfo
		{
			get
			{
				return this.keyInfo;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0002A644 File Offset: 0x00029644
		public Asn1OctetString PartyAInfo
		{
			get
			{
				return this.partyAInfo;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0002A658 File Offset: 0x00029658
		public Asn1OctetString SuppPubInfo
		{
			get
			{
				return this.suppPubInfo;
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0002A66C File Offset: 0x0002966C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.keyInfo });
			if (this.partyAInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.partyAInfo)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new DerTaggedObject(2, this.suppPubInfo)
			});
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040006F7 RID: 1783
		private KeySpecificInfo keyInfo;

		// Token: 0x040006F8 RID: 1784
		private Asn1OctetString partyAInfo;

		// Token: 0x040006F9 RID: 1785
		private Asn1OctetString suppPubInfo;
	}
}
