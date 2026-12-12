using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004E6 RID: 1254
	internal class SecP224R1Curve : AbstractFpCurve
	{
		// Token: 0x0600238E RID: 9102 RVA: 0x000B697C File Offset: 0x000B597C
		public SecP224R1Curve()
			: base(SecP224R1Curve.q)
		{
			this.m_infinity = new SecP224R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFE")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("B4050A850C04B3ABF54132565044B0B7D7BFD8BA270B39432355FFB4")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFF16A2E0B8F03E13DD29455C5C2A3D"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x000B6A04 File Offset: 0x000B5A04
		protected override ECCurve CloneCurve()
		{
			return new SecP224R1Curve();
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x000B6A18 File Offset: 0x000B5A18
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x000B6A30 File Offset: 0x000B5A30
		public virtual BigInteger Q
		{
			get
			{
				return SecP224R1Curve.q;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x000B6A44 File Offset: 0x000B5A44
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x000B6A58 File Offset: 0x000B5A58
		public override int FieldSize
		{
			get
			{
				return SecP224R1Curve.q.BitLength;
			}
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x000B6A70 File Offset: 0x000B5A70
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP224R1FieldElement(x);
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x000B6A84 File Offset: 0x000B5A84
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP224R1Point(this, x, y, withCompression);
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x000B6A9C File Offset: 0x000B5A9C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP224R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x04001511 RID: 5393
		private const int SecP224R1_DEFAULT_COORDS = 2;

		// Token: 0x04001512 RID: 5394
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF000000000000000000000001"));

		// Token: 0x04001513 RID: 5395
		protected readonly SecP224R1Point m_infinity;
	}
}
