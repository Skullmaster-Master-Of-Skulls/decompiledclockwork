using System;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000528 RID: 1320
	internal class SecT409K1Curve : AbstractF2mCurve
	{
		// Token: 0x060027C2 RID: 10178 RVA: 0x000CA2A8 File Offset: 0x000C92A8
		public SecT409K1Curve()
			: base(409, 87, 0, 0)
		{
			this.m_infinity = new SecT409K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.One);
			this.m_order = new BigInteger(1, Hex.Decode("7FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFE5F83B2D4EA20400EC4557D5ED3E3E7CA5B4B5C83B8E01E5FCF"));
			this.m_cofactor = BigInteger.ValueOf(4L);
			this.m_coord = 6;
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x000CA320 File Offset: 0x000C9320
		protected override ECCurve CloneCurve()
		{
			return new SecT409K1Curve();
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x000CA334 File Offset: 0x000C9334
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x000CA34C File Offset: 0x000C934C
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			return new WTauNafMultiplier();
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x000CA360 File Offset: 0x000C9360
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060027C7 RID: 10183 RVA: 0x000CA374 File Offset: 0x000C9374
		public override int FieldSize
		{
			get
			{
				return 409;
			}
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x000CA388 File Offset: 0x000C9388
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT409FieldElement(x);
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x000CA39C File Offset: 0x000C939C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT409K1Point(this, x, y, withCompression);
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x000CA3B4 File Offset: 0x000C93B4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT409K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x000CA3CC File Offset: 0x000C93CC
		public override bool IsKoblitz
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x000CA3DC File Offset: 0x000C93DC
		public virtual int M
		{
			get
			{
				return 409;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x000CA3F0 File Offset: 0x000C93F0
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000CA400 File Offset: 0x000C9400
		public virtual int K1
		{
			get
			{
				return 87;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x000CA410 File Offset: 0x000C9410
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000CA420 File Offset: 0x000C9420
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001578 RID: 5496
		private const int SecT409K1_DEFAULT_COORDS = 6;

		// Token: 0x04001579 RID: 5497
		protected readonly SecT409K1Point m_infinity;
	}
}
