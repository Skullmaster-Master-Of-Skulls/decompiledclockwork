using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000506 RID: 1286
	internal class SecT131R2Curve : AbstractF2mCurve
	{
		// Token: 0x0600257D RID: 9597 RVA: 0x000BFA24 File Offset: 0x000BEA24
		public SecT131R2Curve()
			: base(131, 2, 3, 8)
		{
			this.m_infinity = new SecT131R2Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("03E5A88919D7CAFCBF415F07C2176573B2")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("04B8266A46C55657AC734CE38F018F2192")));
			this.m_order = new BigInteger(1, Hex.Decode("0400000000000000016954A233049BA98F"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x000BFAB0 File Offset: 0x000BEAB0
		protected override ECCurve CloneCurve()
		{
			return new SecT131R2Curve();
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000BFAC4 File Offset: 0x000BEAC4
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x000BFADC File Offset: 0x000BEADC
		public override int FieldSize
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000BFAF0 File Offset: 0x000BEAF0
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT131FieldElement(x);
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000BFB04 File Offset: 0x000BEB04
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT131R2Point(this, x, y, withCompression);
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x000BFB1C File Offset: 0x000BEB1C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT131R2Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x000BFB34 File Offset: 0x000BEB34
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x000BFB48 File Offset: 0x000BEB48
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x000BFB58 File Offset: 0x000BEB58
		public virtual int M
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06002587 RID: 9607 RVA: 0x000BFB6C File Offset: 0x000BEB6C
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x000BFB7C File Offset: 0x000BEB7C
		public virtual int K1
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x000BFB8C File Offset: 0x000BEB8C
		public virtual int K2
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x000BFB9C File Offset: 0x000BEB9C
		public virtual int K3
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x0400154E RID: 5454
		private const int SecT131R2_DEFAULT_COORDS = 6;

		// Token: 0x0400154F RID: 5455
		protected readonly SecT131R2Point m_infinity;
	}
}
