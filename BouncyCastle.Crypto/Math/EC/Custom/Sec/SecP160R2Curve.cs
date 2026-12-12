using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D6 RID: 1238
	internal class SecP160R2Curve : AbstractFpCurve
	{
		// Token: 0x060022A0 RID: 8864 RVA: 0x000B2684 File Offset: 0x000B1684
		public SecP160R2Curve()
			: base(SecP160R2Curve.q)
		{
			this.m_infinity = new SecP160R2Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFAC70")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("B4E134D3FB59EB8BAB57274904664D5AF50388BA")));
			this.m_order = new BigInteger(1, Hex.Decode("0100000000000000000000351EE786A818F3A1A16B"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000B270C File Offset: 0x000B170C
		protected override ECCurve CloneCurve()
		{
			return new SecP160R2Curve();
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000B2720 File Offset: 0x000B1720
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x000B2738 File Offset: 0x000B1738
		public virtual BigInteger Q
		{
			get
			{
				return SecP160R2Curve.q;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x000B274C File Offset: 0x000B174C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x000B2760 File Offset: 0x000B1760
		public override int FieldSize
		{
			get
			{
				return SecP160R2Curve.q.BitLength;
			}
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x000B2778 File Offset: 0x000B1778
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP160R2FieldElement(x);
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000B278C File Offset: 0x000B178C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP160R2Point(this, x, y, withCompression);
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x000B27A4 File Offset: 0x000B17A4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP160R2Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014E5 RID: 5349
		private const int SecP160R2_DEFAULT_COORDS = 2;

		// Token: 0x040014E6 RID: 5350
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFAC73"));

		// Token: 0x040014E7 RID: 5351
		protected readonly SecP160R2Point m_infinity;
	}
}
