using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004EE RID: 1262
	internal class SecP256R1Curve : AbstractFpCurve
	{
		// Token: 0x0600240B RID: 9227 RVA: 0x000B8D7C File Offset: 0x000B7D7C
		public SecP256R1Curve()
			: base(SecP256R1Curve.q)
		{
			this.m_infinity = new SecP256R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFF00000001000000000000000000000000FFFFFFFFFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("5AC635D8AA3A93E7B3EBBD55769886BC651D06B0CC53B0F63BCE3C3E27D2604B")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFF00000000FFFFFFFFFFFFFFFFBCE6FAADA7179E84F3B9CAC2FC632551"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x000B8E04 File Offset: 0x000B7E04
		protected override ECCurve CloneCurve()
		{
			return new SecP256R1Curve();
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x000B8E18 File Offset: 0x000B7E18
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x000B8E30 File Offset: 0x000B7E30
		public virtual BigInteger Q
		{
			get
			{
				return SecP256R1Curve.q;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000B8E44 File Offset: 0x000B7E44
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x000B8E58 File Offset: 0x000B7E58
		public override int FieldSize
		{
			get
			{
				return SecP256R1Curve.q.BitLength;
			}
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x000B8E70 File Offset: 0x000B7E70
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP256R1FieldElement(x);
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000B8E84 File Offset: 0x000B7E84
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP256R1Point(this, x, y, withCompression);
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000B8E9C File Offset: 0x000B7E9C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP256R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x04001526 RID: 5414
		private const int SecP256R1_DEFAULT_COORDS = 2;

		// Token: 0x04001527 RID: 5415
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFF00000001000000000000000000000000FFFFFFFFFFFFFFFFFFFFFFFF"));

		// Token: 0x04001528 RID: 5416
		protected readonly SecP256R1Point m_infinity;
	}
}
