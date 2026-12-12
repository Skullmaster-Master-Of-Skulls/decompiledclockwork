using System;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200050A RID: 1290
	internal class SecT163K1Curve : AbstractF2mCurve
	{
		// Token: 0x060025C9 RID: 9673 RVA: 0x000C0F70 File Offset: 0x000BFF70
		public SecT163K1Curve()
			: base(163, 3, 6, 7)
		{
			this.m_infinity = new SecT163K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.One);
			this.m_b = this.m_a;
			this.m_order = new BigInteger(1, Hex.Decode("04000000000000000000020108A2E0CC0D99F8A5EF"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000C0FE0 File Offset: 0x000BFFE0
		protected override ECCurve CloneCurve()
		{
			return new SecT163K1Curve();
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000C0FF4 File Offset: 0x000BFFF4
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000C100C File Offset: 0x000C000C
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			return new WTauNafMultiplier();
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x000C1020 File Offset: 0x000C0020
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x000C1034 File Offset: 0x000C0034
		public override int FieldSize
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x000C1048 File Offset: 0x000C0048
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT163FieldElement(x);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000C105C File Offset: 0x000C005C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT163K1Point(this, x, y, withCompression);
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000C1074 File Offset: 0x000C0074
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT163K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x000C108C File Offset: 0x000C008C
		public override bool IsKoblitz
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x000C109C File Offset: 0x000C009C
		public virtual int M
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x000C10B0 File Offset: 0x000C00B0
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x000C10C0 File Offset: 0x000C00C0
		public virtual int K1
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x000C10D0 File Offset: 0x000C00D0
		public virtual int K2
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060025D7 RID: 9687 RVA: 0x000C10E0 File Offset: 0x000C00E0
		public virtual int K3
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x04001554 RID: 5460
		private const int SecT163K1_DEFAULT_COORDS = 6;

		// Token: 0x04001555 RID: 5461
		protected readonly SecT163K1Point m_infinity;
	}
}
