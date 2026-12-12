using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F6 RID: 1270
	internal class SecP521R1Curve : AbstractFpCurve
	{
		// Token: 0x06002484 RID: 9348 RVA: 0x000BB3AC File Offset: 0x000BA3AC
		public SecP521R1Curve()
			: base(SecP521R1Curve.q)
		{
			this.m_infinity = new SecP521R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0051953EB9618E1C9A1F929A21A0B68540EEA2DA725B99B315F3B8B489918EF109E156193951EC7E937B1652C0BD3BB1BF073573DF883D2C34F1EF451FD46B503F00")));
			this.m_order = new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFA51868783BF2F966B7FCC0148F709A5D03BB5C9B8899C47AEBB6FB71E91386409"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000BB434 File Offset: 0x000BA434
		protected override ECCurve CloneCurve()
		{
			return new SecP521R1Curve();
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x000BB448 File Offset: 0x000BA448
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x000BB460 File Offset: 0x000BA460
		public virtual BigInteger Q
		{
			get
			{
				return SecP521R1Curve.q;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x000BB474 File Offset: 0x000BA474
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x000BB488 File Offset: 0x000BA488
		public override int FieldSize
		{
			get
			{
				return SecP521R1Curve.q.BitLength;
			}
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x000BB4A0 File Offset: 0x000BA4A0
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP521R1FieldElement(x);
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x000BB4B4 File Offset: 0x000BA4B4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP521R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x000BB4CC File Offset: 0x000BA4CC
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP521R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x04001539 RID: 5433
		private const int SecP521R1_DEFAULT_COORDS = 2;

		// Token: 0x0400153A RID: 5434
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF"));

		// Token: 0x0400153B RID: 5435
		protected readonly SecP521R1Point m_infinity;
	}
}
