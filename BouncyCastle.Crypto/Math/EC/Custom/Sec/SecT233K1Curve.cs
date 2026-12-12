using System;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000518 RID: 1304
	internal class SecT233K1Curve : AbstractF2mCurve
	{
		// Token: 0x060026AA RID: 9898 RVA: 0x000C5150 File Offset: 0x000C4150
		public SecT233K1Curve()
			: base(233, 74, 0, 0)
		{
			this.m_infinity = new SecT233K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.One);
			this.m_order = new BigInteger(1, Hex.Decode("8000000000000000000000000000069D5BB915BCD46EFB1AD5F173ABDF"));
			this.m_cofactor = BigInteger.ValueOf(4L);
			this.m_coord = 6;
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000C51C8 File Offset: 0x000C41C8
		protected override ECCurve CloneCurve()
		{
			return new SecT233K1Curve();
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000C51DC File Offset: 0x000C41DC
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000C51F4 File Offset: 0x000C41F4
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			return new WTauNafMultiplier();
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060026AE RID: 9902 RVA: 0x000C5208 File Offset: 0x000C4208
		public override int FieldSize
		{
			get
			{
				return 233;
			}
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000C521C File Offset: 0x000C421C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT233FieldElement(x);
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000C5230 File Offset: 0x000C4230
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT233K1Point(this, x, y, withCompression);
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x000C5248 File Offset: 0x000C4248
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT233K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x000C5260 File Offset: 0x000C4260
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x000C5274 File Offset: 0x000C4274
		public override bool IsKoblitz
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x000C5284 File Offset: 0x000C4284
		public virtual int M
		{
			get
			{
				return 233;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x000C5298 File Offset: 0x000C4298
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000C52A8 File Offset: 0x000C42A8
		public virtual int K1
		{
			get
			{
				return 74;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x000C52B8 File Offset: 0x000C42B8
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x000C52C8 File Offset: 0x000C42C8
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001564 RID: 5476
		private const int SecT233K1_DEFAULT_COORDS = 6;

		// Token: 0x04001565 RID: 5477
		protected readonly SecT233K1Point m_infinity;
	}
}
