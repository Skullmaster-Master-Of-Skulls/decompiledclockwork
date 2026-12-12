using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Oiw
{
	// Token: 0x020000DA RID: 218
	public class ElGamalParameter : Asn1Encodable
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x00016DA0 File Offset: 0x00015DA0
		public ElGamalParameter(BigInteger p, BigInteger g)
		{
			this.p = new DerInteger(p);
			this.g = new DerInteger(g);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00016DCC File Offset: 0x00015DCC
		public ElGamalParameter(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.p = DerInteger.GetInstance(seq[0]);
			this.g = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00016E1C File Offset: 0x00015E1C
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00016E34 File Offset: 0x00015E34
		public BigInteger G
		{
			get
			{
				return this.g.PositiveValue;
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00016E4C File Offset: 0x00015E4C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.p, this.g });
		}

		// Token: 0x0400039B RID: 923
		internal DerInteger p;

		// Token: 0x0400039C RID: 924
		internal DerInteger g;
	}
}
