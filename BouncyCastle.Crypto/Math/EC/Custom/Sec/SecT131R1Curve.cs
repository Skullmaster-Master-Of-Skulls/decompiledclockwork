using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000504 RID: 1284
	internal class SecT131R1Curve : AbstractF2mCurve
	{
		// Token: 0x06002565 RID: 9573 RVA: 0x000BF1D4 File Offset: 0x000BE1D4
		public SecT131R1Curve()
			: base(131, 2, 3, 8)
		{
			this.m_infinity = new SecT131R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("07A11B09A76B562144418FF3FF8C2570B8")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0217C05610884B63B9C6C7291678F9D341")));
			this.m_order = new BigInteger(1, Hex.Decode("0400000000000000023123953A9464B54D"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000BF260 File Offset: 0x000BE260
		protected override ECCurve CloneCurve()
		{
			return new SecT131R1Curve();
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000BF274 File Offset: 0x000BE274
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06002568 RID: 9576 RVA: 0x000BF28C File Offset: 0x000BE28C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06002569 RID: 9577 RVA: 0x000BF2A0 File Offset: 0x000BE2A0
		public override int FieldSize
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000BF2B4 File Offset: 0x000BE2B4
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT131FieldElement(x);
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x000BF2C8 File Offset: 0x000BE2C8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT131R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x000BF2E0 File Offset: 0x000BE2E0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT131R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x000BF2F8 File Offset: 0x000BE2F8
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600256E RID: 9582 RVA: 0x000BF308 File Offset: 0x000BE308
		public virtual int M
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600256F RID: 9583 RVA: 0x000BF31C File Offset: 0x000BE31C
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06002570 RID: 9584 RVA: 0x000BF32C File Offset: 0x000BE32C
		public virtual int K1
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06002571 RID: 9585 RVA: 0x000BF33C File Offset: 0x000BE33C
		public virtual int K2
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x000BF34C File Offset: 0x000BE34C
		public virtual int K3
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x0400154C RID: 5452
		private const int SecT131R1_DEFAULT_COORDS = 6;

		// Token: 0x0400154D RID: 5453
		protected readonly SecT131R1Point m_infinity;
	}
}
