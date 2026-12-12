using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000514 RID: 1300
	internal class SecT193R2Curve : AbstractF2mCurve
	{
		// Token: 0x0600265E RID: 9822 RVA: 0x000C3BF4 File Offset: 0x000C2BF4
		public SecT193R2Curve()
			: base(193, 15, 0, 0)
		{
			this.m_infinity = new SecT193R2Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("0163F35A5137C2CE3EA6ED8667190B0BC43ECD69977702709B")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("00C9BB9E8927D4D64C377E2AB2856A5B16E3EFB7F61D4316AE")));
			this.m_order = new BigInteger(1, Hex.Decode("010000000000000000000000015AAB561B005413CCD4EE99D5"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x000C3C80 File Offset: 0x000C2C80
		protected override ECCurve CloneCurve()
		{
			return new SecT193R2Curve();
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x000C3C94 File Offset: 0x000C2C94
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x000C3CAC File Offset: 0x000C2CAC
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x000C3CC0 File Offset: 0x000C2CC0
		public override int FieldSize
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x000C3CD4 File Offset: 0x000C2CD4
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT193FieldElement(x);
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x000C3CE8 File Offset: 0x000C2CE8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT193R2Point(this, x, y, withCompression);
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x000C3D00 File Offset: 0x000C2D00
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT193R2Point(this, x, y, zs, withCompression);
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x000C3D18 File Offset: 0x000C2D18
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x000C3D28 File Offset: 0x000C2D28
		public virtual int M
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x000C3D3C File Offset: 0x000C2D3C
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x000C3D4C File Offset: 0x000C2D4C
		public virtual int K1
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x000C3D5C File Offset: 0x000C2D5C
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600266B RID: 9835 RVA: 0x000C3D6C File Offset: 0x000C2D6C
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0400155F RID: 5471
		private const int SecT193R2_DEFAULT_COORDS = 6;

		// Token: 0x04001560 RID: 5472
		protected readonly SecT193R2Point m_infinity;
	}
}
