using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001DF RID: 479
	public class BerSet : DerSet
	{
		// Token: 0x06000BEC RID: 3052 RVA: 0x0002FAF0 File Offset: 0x0002EAF0
		public new static BerSet FromVector(Asn1EncodableVector v)
		{
			if (v.Count >= 1)
			{
				return new BerSet(v);
			}
			return BerSet.Empty;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0002FB14 File Offset: 0x0002EB14
		internal new static BerSet FromVector(Asn1EncodableVector v, bool needsSorting)
		{
			if (v.Count >= 1)
			{
				return new BerSet(v, needsSorting);
			}
			return BerSet.Empty;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0002FB38 File Offset: 0x0002EB38
		public BerSet()
		{
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0002FB4C File Offset: 0x0002EB4C
		public BerSet(Asn1Encodable obj)
			: base(obj)
		{
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0002FB60 File Offset: 0x0002EB60
		public BerSet(Asn1EncodableVector v)
			: base(v, false)
		{
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0002FB78 File Offset: 0x0002EB78
		internal BerSet(Asn1EncodableVector v, bool needsSorting)
			: base(v, needsSorting)
		{
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0002FB90 File Offset: 0x0002EB90
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(49);
				derOut.WriteByte(128);
				foreach (object obj in this)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					derOut.WriteObject(asn1Encodable);
				}
				derOut.WriteByte(0);
				derOut.WriteByte(0);
				return;
			}
			base.Encode(derOut);
		}

		// Token: 0x040007AD RID: 1965
		public new static readonly BerSet Empty = new BerSet();
	}
}
