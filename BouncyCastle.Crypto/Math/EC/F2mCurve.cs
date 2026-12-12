using System;
using Org.BouncyCastle.Math.EC.Multiplier;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x0200054C RID: 1356
	public class F2mCurve : AbstractF2mCurve
	{
		// Token: 0x060028D4 RID: 10452 RVA: 0x000CF414 File Offset: 0x000CE414
		public F2mCurve(int m, int k, BigInteger a, BigInteger b)
			: this(m, k, 0, 0, a, b, null, null)
		{
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x000CF430 File Offset: 0x000CE430
		public F2mCurve(int m, int k, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor)
			: this(m, k, 0, 0, a, b, order, cofactor)
		{
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x000CF450 File Offset: 0x000CE450
		public F2mCurve(int m, int k1, int k2, int k3, BigInteger a, BigInteger b)
			: this(m, k1, k2, k3, a, b, null, null)
		{
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x000CF470 File Offset: 0x000CE470
		public F2mCurve(int m, int k1, int k2, int k3, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor)
			: base(m, k1, k2, k3)
		{
			this.m = m;
			this.k1 = k1;
			this.k2 = k2;
			this.k3 = k3;
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_infinity = new F2mPoint(this, null, null);
			if (k1 == 0)
			{
				throw new ArgumentException("k1 must be > 0");
			}
			if (k2 == 0)
			{
				if (k3 != 0)
				{
					throw new ArgumentException("k3 must be 0 if k2 == 0");
				}
			}
			else
			{
				if (k2 <= k1)
				{
					throw new ArgumentException("k2 must be > k1");
				}
				if (k3 <= k2)
				{
					throw new ArgumentException("k3 must be > k2");
				}
			}
			this.m_a = this.FromBigInteger(a);
			this.m_b = this.FromBigInteger(b);
			this.m_coord = 6;
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x000CF528 File Offset: 0x000CE528
		protected F2mCurve(int m, int k1, int k2, int k3, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor)
			: base(m, k1, k2, k3)
		{
			this.m = m;
			this.k1 = k1;
			this.k2 = k2;
			this.k3 = k3;
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_infinity = new F2mPoint(this, null, null);
			this.m_a = a;
			this.m_b = b;
			this.m_coord = 6;
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x000CF594 File Offset: 0x000CE594
		protected override ECCurve CloneCurve()
		{
			return new F2mCurve(this.m, this.k1, this.k2, this.k3, this.m_a, this.m_b, this.m_order, this.m_cofactor);
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x000CF5D8 File Offset: 0x000CE5D8
		public override bool SupportsCoordinateSystem(int coord)
		{
			switch (coord)
			{
			case 0:
			case 1:
				break;
			default:
				if (coord != 6)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x000CF5FC File Offset: 0x000CE5FC
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			if (this.IsKoblitz)
			{
				return new WTauNafMultiplier();
			}
			return base.CreateDefaultMultiplier();
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060028DC RID: 10460 RVA: 0x000CF620 File Offset: 0x000CE620
		public override int FieldSize
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000CF634 File Offset: 0x000CE634
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new F2mFieldElement(this.m, this.k1, this.k2, this.k3, x);
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000CF660 File Offset: 0x000CE660
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new F2mPoint(this, x, y, withCompression);
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000CF678 File Offset: 0x000CE678
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new F2mPoint(this, x, y, zs, withCompression);
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060028E0 RID: 10464 RVA: 0x000CF690 File Offset: 0x000CE690
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060028E1 RID: 10465 RVA: 0x000CF6A4 File Offset: 0x000CE6A4
		public int M
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x000CF6B8 File Offset: 0x000CE6B8
		public bool IsTrinomial()
		{
			return this.k2 == 0 && this.k3 == 0;
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060028E3 RID: 10467 RVA: 0x000CF6D8 File Offset: 0x000CE6D8
		public int K1
		{
			get
			{
				return this.k1;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x000CF6EC File Offset: 0x000CE6EC
		public int K2
		{
			get
			{
				return this.k2;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060028E5 RID: 10469 RVA: 0x000CF700 File Offset: 0x000CE700
		public int K3
		{
			get
			{
				return this.k3;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x000CF714 File Offset: 0x000CE714
		[Obsolete("Use 'Order' property instead")]
		public BigInteger N
		{
			get
			{
				return this.m_order;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x000CF728 File Offset: 0x000CE728
		[Obsolete("Use 'Cofactor' property instead")]
		public BigInteger H
		{
			get
			{
				return this.m_cofactor;
			}
		}

		// Token: 0x040015A5 RID: 5541
		private const int F2M_DEFAULT_COORDS = 6;

		// Token: 0x040015A6 RID: 5542
		private readonly int m;

		// Token: 0x040015A7 RID: 5543
		private readonly int k1;

		// Token: 0x040015A8 RID: 5544
		private readonly int k2;

		// Token: 0x040015A9 RID: 5545
		private readonly int k3;

		// Token: 0x040015AA RID: 5546
		protected readonly F2mPoint m_infinity;
	}
}
