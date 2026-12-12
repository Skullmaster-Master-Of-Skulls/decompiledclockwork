using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200052A RID: 1322
	internal class SecT409R1Curve : AbstractF2mCurve
	{
		// Token: 0x060027DB RID: 10203 RVA: 0x000CAAB8 File Offset: 0x000C9AB8
		public SecT409R1Curve()
			: base(409, 87, 0, 0)
		{
			this.m_infinity = new SecT409R1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.One);
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0021A5C2C8EE9FEB5C4B9A753B7B476B7FD6422EF1F3DD674761FA99D6AC27C8A9A197B272822F6CD57A55AA4F50AE317B13545F")));
			this.m_order = new BigInteger(1, Hex.Decode("010000000000000000000000000000000000000000000000000001E2AAD6A612F33307BE5FA47C3C9E052F838164CD37D9A21173"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x000CAB38 File Offset: 0x000C9B38
		protected override ECCurve CloneCurve()
		{
			return new SecT409R1Curve();
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x000CAB4C File Offset: 0x000C9B4C
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060027DE RID: 10206 RVA: 0x000CAB64 File Offset: 0x000C9B64
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x000CAB78 File Offset: 0x000C9B78
		public override int FieldSize
		{
			get
			{
				return 409;
			}
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x000CAB8C File Offset: 0x000C9B8C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT409FieldElement(x);
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x000CABA0 File Offset: 0x000C9BA0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT409R1Point(this, x, y, withCompression);
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x000CABB8 File Offset: 0x000C9BB8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT409R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060027E3 RID: 10211 RVA: 0x000CABD0 File Offset: 0x000C9BD0
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x000CABE0 File Offset: 0x000C9BE0
		public virtual int M
		{
			get
			{
				return 409;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060027E5 RID: 10213 RVA: 0x000CABF4 File Offset: 0x000C9BF4
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x000CAC04 File Offset: 0x000C9C04
		public virtual int K1
		{
			get
			{
				return 87;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060027E7 RID: 10215 RVA: 0x000CAC14 File Offset: 0x000C9C14
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060027E8 RID: 10216 RVA: 0x000CAC24 File Offset: 0x000C9C24
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0400157A RID: 5498
		private const int SecT409R1_DEFAULT_COORDS = 6;

		// Token: 0x0400157B RID: 5499
		protected readonly SecT409R1Point m_infinity;
	}
}
