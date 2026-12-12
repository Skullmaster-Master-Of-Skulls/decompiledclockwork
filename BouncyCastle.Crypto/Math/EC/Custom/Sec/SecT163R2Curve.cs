using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200050E RID: 1294
	internal class SecT163R2Curve : AbstractF2mCurve
	{
		// Token: 0x060025FA RID: 9722 RVA: 0x000C1FC0 File Offset: 0x000C0FC0
		public SecT163R2Curve()
			: base(163, 3, 6, 7)
		{
			this.m_infinity = new SecT163R2Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.One);
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("020A601907B8C953CA1481EB10512F78744A3205FD")));
			this.m_order = new BigInteger(1, Hex.Decode("040000000000000000000292FE77E70C12A4234C33"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x000C2040 File Offset: 0x000C1040
		protected override ECCurve CloneCurve()
		{
			return new SecT163R2Curve();
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x000C2054 File Offset: 0x000C1054
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x000C206C File Offset: 0x000C106C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000C2080 File Offset: 0x000C1080
		public override int FieldSize
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x000C2094 File Offset: 0x000C1094
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT163FieldElement(x);
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x000C20A8 File Offset: 0x000C10A8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT163R2Point(this, x, y, withCompression);
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x000C20C0 File Offset: 0x000C10C0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT163R2Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x000C20D8 File Offset: 0x000C10D8
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x000C20E8 File Offset: 0x000C10E8
		public virtual int M
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x000C20FC File Offset: 0x000C10FC
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x000C210C File Offset: 0x000C110C
		public virtual int K1
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x000C211C File Offset: 0x000C111C
		public virtual int K2
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x000C212C File Offset: 0x000C112C
		public virtual int K3
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x04001558 RID: 5464
		private const int SecT163R2_DEFAULT_COORDS = 6;

		// Token: 0x04001559 RID: 5465
		protected readonly SecT163R2Point m_infinity;
	}
}
