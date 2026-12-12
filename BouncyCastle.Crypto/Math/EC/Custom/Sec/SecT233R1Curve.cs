using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200051A RID: 1306
	internal class SecT233R1Curve : AbstractF2mCurve
	{
		// Token: 0x060026C3 RID: 9923 RVA: 0x000C5960 File Offset: 0x000C4960
		public SecT233R1Curve()
			: base(233, 74, 0, 0)
		{
			this.m_infinity = new SecT233R1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.One);
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0066647EDE6C332C7F8C0923BB58213B333B20E9CE4281FE115F7D8F90AD")));
			this.m_order = new BigInteger(1, Hex.Decode("01000000000000000000000000000013E974E72F8A6922031D2603CFE0D7"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x000C59E0 File Offset: 0x000C49E0
		protected override ECCurve CloneCurve()
		{
			return new SecT233R1Curve();
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x000C59F4 File Offset: 0x000C49F4
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x000C5A0C File Offset: 0x000C4A0C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x000C5A20 File Offset: 0x000C4A20
		public override int FieldSize
		{
			get
			{
				return 233;
			}
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x000C5A34 File Offset: 0x000C4A34
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT233FieldElement(x);
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x000C5A48 File Offset: 0x000C4A48
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT233R1Point(this, x, y, withCompression);
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x000C5A60 File Offset: 0x000C4A60
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT233R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x000C5A78 File Offset: 0x000C4A78
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x000C5A88 File Offset: 0x000C4A88
		public virtual int M
		{
			get
			{
				return 233;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000C5A9C File Offset: 0x000C4A9C
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x000C5AAC File Offset: 0x000C4AAC
		public virtual int K1
		{
			get
			{
				return 74;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000C5ABC File Offset: 0x000C4ABC
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x000C5ACC File Offset: 0x000C4ACC
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001566 RID: 5478
		private const int SecT233R1_DEFAULT_COORDS = 6;

		// Token: 0x04001567 RID: 5479
		protected readonly SecT233R1Point m_infinity;
	}
}
