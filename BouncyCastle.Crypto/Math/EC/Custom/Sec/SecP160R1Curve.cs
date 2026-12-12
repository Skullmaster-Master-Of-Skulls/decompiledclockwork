using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D2 RID: 1234
	internal class SecP160R1Curve : AbstractFpCurve
	{
		// Token: 0x06002265 RID: 8805 RVA: 0x000B1620 File Offset: 0x000B0620
		public SecP160R1Curve()
			: base(SecP160R1Curve.q)
		{
			this.m_infinity = new SecP160R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF7FFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("1C97BEFC54BD7A8B65ACF89F81D4D4ADC565FA45")));
			this.m_order = new BigInteger(1, Hex.Decode("0100000000000000000001F4C8F927AED3CA752257"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x000B16A8 File Offset: 0x000B06A8
		protected override ECCurve CloneCurve()
		{
			return new SecP160R1Curve();
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x000B16BC File Offset: 0x000B06BC
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x000B16D4 File Offset: 0x000B06D4
		public virtual BigInteger Q
		{
			get
			{
				return SecP160R1Curve.q;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06002269 RID: 8809 RVA: 0x000B16E8 File Offset: 0x000B06E8
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x000B16FC File Offset: 0x000B06FC
		public override int FieldSize
		{
			get
			{
				return SecP160R1Curve.q.BitLength;
			}
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x000B1714 File Offset: 0x000B0714
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP160R1FieldElement(x);
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x000B1728 File Offset: 0x000B0728
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP160R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x000B1740 File Offset: 0x000B0740
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP160R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014DA RID: 5338
		private const int SecP160R1_DEFAULT_COORDS = 2;

		// Token: 0x040014DB RID: 5339
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF7FFFFFFF"));

		// Token: 0x040014DC RID: 5340
		protected readonly SecP160R1Point m_infinity;
	}
}
