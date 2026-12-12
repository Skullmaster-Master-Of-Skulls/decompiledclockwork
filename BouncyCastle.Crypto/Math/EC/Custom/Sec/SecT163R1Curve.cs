using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200050C RID: 1292
	internal class SecT163R1Curve : AbstractF2mCurve
	{
		// Token: 0x060025E2 RID: 9698 RVA: 0x000C1770 File Offset: 0x000C0770
		public SecT163R1Curve()
			: base(163, 3, 6, 7)
		{
			this.m_infinity = new SecT163R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("07B6882CAAEFA84F9554FF8428BD88E246D2782AE2")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0713612DCDDCB40AAB946BDA29CA91F73AF958AFD9")));
			this.m_order = new BigInteger(1, Hex.Decode("03FFFFFFFFFFFFFFFFFFFF48AAB689C29CA710279B"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000C17FC File Offset: 0x000C07FC
		protected override ECCurve CloneCurve()
		{
			return new SecT163R1Curve();
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x000C1810 File Offset: 0x000C0810
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060025E5 RID: 9701 RVA: 0x000C1828 File Offset: 0x000C0828
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x000C183C File Offset: 0x000C083C
		public override int FieldSize
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000C1850 File Offset: 0x000C0850
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT163FieldElement(x);
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x000C1864 File Offset: 0x000C0864
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT163R1Point(this, x, y, withCompression);
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x000C187C File Offset: 0x000C087C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT163R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x000C1894 File Offset: 0x000C0894
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x000C18A4 File Offset: 0x000C08A4
		public virtual int M
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x000C18B8 File Offset: 0x000C08B8
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x000C18C8 File Offset: 0x000C08C8
		public virtual int K1
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x000C18D8 File Offset: 0x000C08D8
		public virtual int K2
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060025EF RID: 9711 RVA: 0x000C18E8 File Offset: 0x000C08E8
		public virtual int K3
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x04001556 RID: 5462
		private const int SecT163R1_DEFAULT_COORDS = 6;

		// Token: 0x04001557 RID: 5463
		protected readonly SecT163R1Point m_infinity;
	}
}
