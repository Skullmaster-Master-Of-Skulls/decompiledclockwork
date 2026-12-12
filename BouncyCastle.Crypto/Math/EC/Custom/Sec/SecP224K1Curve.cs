using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004E2 RID: 1250
	internal class SecP224K1Curve : AbstractFpCurve
	{
		// Token: 0x06002353 RID: 9043 RVA: 0x000B58BC File Offset: 0x000B48BC
		public SecP224K1Curve()
			: base(SecP224K1Curve.q)
		{
			this.m_infinity = new SecP224K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(5L));
			this.m_order = new BigInteger(1, Hex.Decode("010000000000000000000000000001DCE8D2EC6184CAF0A971769FB1F7"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x000B5930 File Offset: 0x000B4930
		protected override ECCurve CloneCurve()
		{
			return new SecP224K1Curve();
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000B5944 File Offset: 0x000B4944
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x000B595C File Offset: 0x000B495C
		public virtual BigInteger Q
		{
			get
			{
				return SecP224K1Curve.q;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06002357 RID: 9047 RVA: 0x000B5970 File Offset: 0x000B4970
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x000B5984 File Offset: 0x000B4984
		public override int FieldSize
		{
			get
			{
				return SecP224K1Curve.q.BitLength;
			}
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x000B599C File Offset: 0x000B499C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP224K1FieldElement(x);
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000B59B0 File Offset: 0x000B49B0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP224K1Point(this, x, y, withCompression);
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000B59C8 File Offset: 0x000B49C8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP224K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x04001505 RID: 5381
		private const int SECP224K1_DEFAULT_COORDS = 2;

		// Token: 0x04001506 RID: 5382
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFE56D"));

		// Token: 0x04001507 RID: 5383
		protected readonly SecP224K1Point m_infinity;
	}
}
