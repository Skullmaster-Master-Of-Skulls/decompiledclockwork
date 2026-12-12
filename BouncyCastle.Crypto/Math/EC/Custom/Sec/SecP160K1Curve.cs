using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D0 RID: 1232
	internal class SecP160K1Curve : AbstractFpCurve
	{
		// Token: 0x06002252 RID: 8786 RVA: 0x000B0F04 File Offset: 0x000AFF04
		public SecP160K1Curve()
			: base(SecP160K1Curve.q)
		{
			this.m_infinity = new SecP160K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(7L));
			this.m_order = new BigInteger(1, Hex.Decode("0100000000000000000001B8FA16DFAB9ACA16B6B3"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x000B0F78 File Offset: 0x000AFF78
		protected override ECCurve CloneCurve()
		{
			return new SecP160K1Curve();
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x000B0F8C File Offset: 0x000AFF8C
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x000B0FA4 File Offset: 0x000AFFA4
		public virtual BigInteger Q
		{
			get
			{
				return SecP160K1Curve.q;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06002256 RID: 8790 RVA: 0x000B0FB8 File Offset: 0x000AFFB8
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x000B0FCC File Offset: 0x000AFFCC
		public override int FieldSize
		{
			get
			{
				return SecP160K1Curve.q.BitLength;
			}
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000B0FE4 File Offset: 0x000AFFE4
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP160R2FieldElement(x);
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000B0FF8 File Offset: 0x000AFFF8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP160K1Point(this, x, y, withCompression);
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000B1010 File Offset: 0x000B0010
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP160K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014D7 RID: 5335
		private const int SECP160K1_DEFAULT_COORDS = 2;

		// Token: 0x040014D8 RID: 5336
		public static readonly BigInteger q = SecP160R2Curve.q;

		// Token: 0x040014D9 RID: 5337
		protected readonly SecP160K1Point m_infinity;
	}
}
