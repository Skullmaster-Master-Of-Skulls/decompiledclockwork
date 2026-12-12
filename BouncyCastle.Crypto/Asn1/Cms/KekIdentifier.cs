using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200004A RID: 74
	public class KekIdentifier : Asn1Encodable
	{
		// Token: 0x060001DD RID: 477 RVA: 0x000086A0 File Offset: 0x000076A0
		public KekIdentifier(byte[] keyIdentifier, DerGeneralizedTime date, OtherKeyAttribute other)
		{
			this.keyIdentifier = new DerOctetString(keyIdentifier);
			this.date = date;
			this.other = other;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000086D0 File Offset: 0x000076D0
		public KekIdentifier(Asn1Sequence seq)
		{
			this.keyIdentifier = (Asn1OctetString)seq[0];
			switch (seq.Count)
			{
			case 1:
				return;
			case 2:
				if (seq[1] is DerGeneralizedTime)
				{
					this.date = (DerGeneralizedTime)seq[1];
					return;
				}
				this.other = OtherKeyAttribute.GetInstance(seq[2]);
				return;
			case 3:
				this.date = (DerGeneralizedTime)seq[1];
				this.other = OtherKeyAttribute.GetInstance(seq[2]);
				return;
			default:
				throw new ArgumentException("Invalid KekIdentifier");
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00008778 File Offset: 0x00007778
		public static KekIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return KekIdentifier.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008794 File Offset: 0x00007794
		public static KekIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is KekIdentifier)
			{
				return (KekIdentifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new KekIdentifier((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid KekIdentifier: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000087DC File Offset: 0x000077DC
		public Asn1OctetString KeyIdentifier
		{
			get
			{
				return this.keyIdentifier;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000087F0 File Offset: 0x000077F0
		public DerGeneralizedTime Date
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00008804 File Offset: 0x00007804
		public OtherKeyAttribute Other
		{
			get
			{
				return this.other;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008818 File Offset: 0x00007818
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.keyIdentifier });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.date, this.other });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000132 RID: 306
		private Asn1OctetString keyIdentifier;

		// Token: 0x04000133 RID: 307
		private DerGeneralizedTime date;

		// Token: 0x04000134 RID: 308
		private OtherKeyAttribute other;
	}
}
