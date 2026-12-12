using System;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200008F RID: 143
	public class OcspIdentifier : Asn1Encodable
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x0000F57C File Offset: 0x0000E57C
		public static OcspIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is OcspIdentifier)
			{
				return (OcspIdentifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OcspIdentifier((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OcspIdentifier' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000F5CC File Offset: 0x0000E5CC
		private OcspIdentifier(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.ocspResponderID = ResponderID.GetInstance(seq[0].ToAsn1Object());
			this.producedAt = (DerGeneralizedTime)seq[1].ToAsn1Object();
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000F644 File Offset: 0x0000E644
		public OcspIdentifier(ResponderID ocspResponderID, DateTime producedAt)
		{
			if (ocspResponderID == null)
			{
				throw new ArgumentNullException();
			}
			this.ocspResponderID = ocspResponderID;
			this.producedAt = new DerGeneralizedTime(producedAt);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000F674 File Offset: 0x0000E674
		public ResponderID OcspResponderID
		{
			get
			{
				return this.ocspResponderID;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000F688 File Offset: 0x0000E688
		public DateTime ProducedAt
		{
			get
			{
				return this.producedAt.ToDateTime();
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000F6A0 File Offset: 0x0000E6A0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.ocspResponderID, this.producedAt });
		}

		// Token: 0x04000245 RID: 581
		private readonly ResponderID ocspResponderID;

		// Token: 0x04000246 RID: 582
		private readonly DerGeneralizedTime producedAt;
	}
}
