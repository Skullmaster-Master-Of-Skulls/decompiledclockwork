using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x0200054B RID: 1355
	public class FpCurve : AbstractFpCurve
	{
		// Token: 0x060028C7 RID: 10439 RVA: 0x000CF18C File Offset: 0x000CE18C
		public FpCurve(BigInteger q, BigInteger a, BigInteger b)
			: this(q, a, b, null, null)
		{
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x000CF1A4 File Offset: 0x000CE1A4
		public FpCurve(BigInteger q, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor)
			: base(q)
		{
			this.m_q = q;
			this.m_r = FpFieldElement.CalculateResidue(q);
			this.m_infinity = new FpPoint(this, null, null);
			this.m_a = this.FromBigInteger(a);
			this.m_b = this.FromBigInteger(b);
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_coord = 4;
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x000CF20C File Offset: 0x000CE20C
		protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b)
			: this(q, r, a, b, null, null)
		{
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x000CF228 File Offset: 0x000CE228
		protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor)
			: base(q)
		{
			this.m_q = q;
			this.m_r = r;
			this.m_infinity = new FpPoint(this, null, null);
			this.m_a = a;
			this.m_b = b;
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_coord = 4;
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x000CF280 File Offset: 0x000CE280
		protected override ECCurve CloneCurve()
		{
			return new FpCurve(this.m_q, this.m_r, this.m_a, this.m_b, this.m_order, this.m_cofactor);
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x000CF2B8 File Offset: 0x000CE2B8
		public override bool SupportsCoordinateSystem(int coord)
		{
			switch (coord)
			{
			case 0:
			case 1:
			case 2:
			case 4:
				return true;
			}
			return false;
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000CF2E8 File Offset: 0x000CE2E8
		public virtual BigInteger Q
		{
			get
			{
				return this.m_q;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060028CE RID: 10446 RVA: 0x000CF2FC File Offset: 0x000CE2FC
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x000CF310 File Offset: 0x000CE310
		public override int FieldSize
		{
			get
			{
				return this.m_q.BitLength;
			}
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x000CF328 File Offset: 0x000CE328
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new FpFieldElement(this.m_q, this.m_r, x);
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x000CF348 File Offset: 0x000CE348
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new FpPoint(this, x, y, withCompression);
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x000CF360 File Offset: 0x000CE360
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new FpPoint(this, x, y, zs, withCompression);
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x000CF378 File Offset: 0x000CE378
		public override ECPoint ImportPoint(ECPoint p)
		{
			if (this != p.Curve && this.CoordinateSystem == 2 && !p.IsInfinity)
			{
				switch (p.Curve.CoordinateSystem)
				{
				case 2:
				case 3:
				case 4:
					return new FpPoint(this, this.FromBigInteger(p.RawXCoord.ToBigInteger()), this.FromBigInteger(p.RawYCoord.ToBigInteger()), new ECFieldElement[] { this.FromBigInteger(p.GetZCoord(0).ToBigInteger()) }, p.IsCompressed);
				}
			}
			return base.ImportPoint(p);
		}

		// Token: 0x040015A1 RID: 5537
		private const int FP_DEFAULT_COORDS = 4;

		// Token: 0x040015A2 RID: 5538
		protected readonly BigInteger m_q;

		// Token: 0x040015A3 RID: 5539
		protected readonly BigInteger m_r;

		// Token: 0x040015A4 RID: 5540
		protected readonly FpPoint m_infinity;
	}
}
