using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004CC RID: 1228
	internal class SecP128R1Curve : AbstractFpCurve
	{
		// Token: 0x06002215 RID: 8725 RVA: 0x000AFE64 File Offset: 0x000AEE64
		public SecP128R1Curve()
			: base(SecP128R1Curve.q)
		{
			this.m_infinity = new SecP128R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFDFFFFFFFFFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("E87579C11079F43DD824993C2CEE5ED3")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFE0000000075A30D1B9038A115"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x000AFEEC File Offset: 0x000AEEEC
		protected override ECCurve CloneCurve()
		{
			return new SecP128R1Curve();
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x000AFF00 File Offset: 0x000AEF00
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x000AFF18 File Offset: 0x000AEF18
		public virtual BigInteger Q
		{
			get
			{
				return SecP128R1Curve.q;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x000AFF2C File Offset: 0x000AEF2C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x000AFF40 File Offset: 0x000AEF40
		public override int FieldSize
		{
			get
			{
				return SecP128R1Curve.q.BitLength;
			}
		}

		// Token: 0x0600221B RID: 8731 RVA: 0x000AFF58 File Offset: 0x000AEF58
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP128R1FieldElement(x);
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x000AFF6C File Offset: 0x000AEF6C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP128R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x000AFF84 File Offset: 0x000AEF84
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP128R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014CD RID: 5325
		private const int SecP128R1_DEFAULT_COORDS = 2;

		// Token: 0x040014CE RID: 5326
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFDFFFFFFFFFFFFFFFFFFFFFFFF"));

		// Token: 0x040014CF RID: 5327
		protected readonly SecP128R1Point m_infinity;
	}
}
