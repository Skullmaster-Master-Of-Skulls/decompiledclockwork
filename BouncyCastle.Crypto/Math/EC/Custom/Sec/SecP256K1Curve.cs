using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004EA RID: 1258
	internal class SecP256K1Curve : AbstractFpCurve
	{
		// Token: 0x060023D0 RID: 9168 RVA: 0x000B7D30 File Offset: 0x000B6D30
		public SecP256K1Curve()
			: base(SecP256K1Curve.q)
		{
			this.m_infinity = new SecP256K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(7L));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEBAAEDCE6AF48A03BBFD25E8CD0364141"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000B7DA4 File Offset: 0x000B6DA4
		protected override ECCurve CloneCurve()
		{
			return new SecP256K1Curve();
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000B7DB8 File Offset: 0x000B6DB8
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060023D3 RID: 9171 RVA: 0x000B7DD0 File Offset: 0x000B6DD0
		public virtual BigInteger Q
		{
			get
			{
				return SecP256K1Curve.q;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060023D4 RID: 9172 RVA: 0x000B7DE4 File Offset: 0x000B6DE4
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060023D5 RID: 9173 RVA: 0x000B7DF8 File Offset: 0x000B6DF8
		public override int FieldSize
		{
			get
			{
				return SecP256K1Curve.q.BitLength;
			}
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000B7E10 File Offset: 0x000B6E10
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP256K1FieldElement(x);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000B7E24 File Offset: 0x000B6E24
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP256K1Point(this, x, y, withCompression);
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000B7E3C File Offset: 0x000B6E3C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP256K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x0400151B RID: 5403
		private const int SECP256K1_DEFAULT_COORDS = 2;

		// Token: 0x0400151C RID: 5404
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFC2F"));

		// Token: 0x0400151D RID: 5405
		protected readonly SecP256K1Point m_infinity;
	}
}
