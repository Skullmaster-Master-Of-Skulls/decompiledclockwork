using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000530 RID: 1328
	internal class SecT571R1Curve : AbstractF2mCurve
	{
		// Token: 0x06002841 RID: 10305 RVA: 0x000CC6B4 File Offset: 0x000CB6B4
		public SecT571R1Curve()
			: base(571, 2, 5, 10)
		{
			this.m_infinity = new SecT571R1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.One);
			this.m_b = SecT571R1Curve.SecT571R1_B;
			this.m_order = new BigInteger(1, Hex.Decode("03FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFE661CE18FF55987308059B186823851EC7DD9CA1161DE93D5174D66E8382E9BB2FE84E47"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000CC724 File Offset: 0x000CB724
		protected override ECCurve CloneCurve()
		{
			return new SecT571R1Curve();
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000CC738 File Offset: 0x000CB738
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x000CC750 File Offset: 0x000CB750
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002845 RID: 10309 RVA: 0x000CC764 File Offset: 0x000CB764
		public override int FieldSize
		{
			get
			{
				return 571;
			}
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x000CC778 File Offset: 0x000CB778
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT571FieldElement(x);
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000CC78C File Offset: 0x000CB78C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT571R1Point(this, x, y, withCompression);
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000CC7A4 File Offset: 0x000CB7A4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT571R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x000CC7BC File Offset: 0x000CB7BC
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x000CC7CC File Offset: 0x000CB7CC
		public virtual int M
		{
			get
			{
				return 571;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x000CC7E0 File Offset: 0x000CB7E0
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x000CC7F0 File Offset: 0x000CB7F0
		public virtual int K1
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x000CC800 File Offset: 0x000CB800
		public virtual int K2
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x000CC810 File Offset: 0x000CB810
		public virtual int K3
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x04001582 RID: 5506
		private const int SecT571R1_DEFAULT_COORDS = 6;

		// Token: 0x04001583 RID: 5507
		protected readonly SecT571R1Point m_infinity;

		// Token: 0x04001584 RID: 5508
		internal static readonly SecT571FieldElement SecT571R1_B = new SecT571FieldElement(new BigInteger(1, Hex.Decode("02F40E7E2221F295DE297117B7F3D62F5C6A97FFCB8CEFF1CD6BA8CE4A9A18AD84FFABBD8EFA59332BE7AD6756A66E294AFD185A78FF12AA520E4DE739BACA0C7FFEFF7F2955727A")));

		// Token: 0x04001585 RID: 5509
		internal static readonly SecT571FieldElement SecT571R1_B_SQRT = (SecT571FieldElement)SecT571R1Curve.SecT571R1_B.Sqrt();
	}
}
