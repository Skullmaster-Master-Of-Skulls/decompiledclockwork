using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004DA RID: 1242
	internal class SecP192K1Curve : AbstractFpCurve
	{
		// Token: 0x060022DB RID: 8923 RVA: 0x000B370C File Offset: 0x000B270C
		public SecP192K1Curve()
			: base(SecP192K1Curve.q)
		{
			this.m_infinity = new SecP192K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(3L));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFE26F2FC170F69466A74DEFD8D"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000B3780 File Offset: 0x000B2780
		protected override ECCurve CloneCurve()
		{
			return new SecP192K1Curve();
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000B3794 File Offset: 0x000B2794
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060022DE RID: 8926 RVA: 0x000B37AC File Offset: 0x000B27AC
		public virtual BigInteger Q
		{
			get
			{
				return SecP192K1Curve.q;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x000B37C0 File Offset: 0x000B27C0
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x000B37D4 File Offset: 0x000B27D4
		public override int FieldSize
		{
			get
			{
				return SecP192K1Curve.q.BitLength;
			}
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000B37EC File Offset: 0x000B27EC
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP192K1FieldElement(x);
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000B3800 File Offset: 0x000B2800
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP192K1Point(this, x, y, withCompression);
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x000B3818 File Offset: 0x000B2818
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP192K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014F0 RID: 5360
		private const int SECP192K1_DEFAULT_COORDS = 2;

		// Token: 0x040014F1 RID: 5361
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFEE37"));

		// Token: 0x040014F2 RID: 5362
		protected readonly SecP192K1Point m_infinity;
	}
}
