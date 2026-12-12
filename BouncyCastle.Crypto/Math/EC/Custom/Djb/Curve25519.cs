using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Djb
{
	// Token: 0x020004C4 RID: 1220
	internal class Curve25519 : AbstractFpCurve
	{
		// Token: 0x06002180 RID: 8576 RVA: 0x000AE014 File Offset: 0x000AD014
		public Curve25519()
			: base(Curve25519.q)
		{
			this.m_infinity = new Curve25519Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("2AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA984914A144")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("7B425ED097B425ED097B425ED097B425ED097B425ED097B4260B5E9C7710C864")));
			this.m_order = new BigInteger(1, Hex.Decode("1000000000000000000000000000000014DEF9DEA2F79CD65812631A5CF5D3ED"));
			this.m_cofactor = BigInteger.ValueOf(8L);
			this.m_coord = 4;
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000AE09C File Offset: 0x000AD09C
		protected override ECCurve CloneCurve()
		{
			return new Curve25519();
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000AE0B0 File Offset: 0x000AD0B0
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 4;
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x000AE0C8 File Offset: 0x000AD0C8
		public virtual BigInteger Q
		{
			get
			{
				return Curve25519.q;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x000AE0DC File Offset: 0x000AD0DC
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x000AE0F0 File Offset: 0x000AD0F0
		public override int FieldSize
		{
			get
			{
				return Curve25519.q.BitLength;
			}
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x000AE108 File Offset: 0x000AD108
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new Curve25519FieldElement(x);
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x000AE11C File Offset: 0x000AD11C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new Curve25519Point(this, x, y, withCompression);
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000AE134 File Offset: 0x000AD134
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new Curve25519Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014BC RID: 5308
		private const int Curve25519_DEFAULT_COORDS = 4;

		// Token: 0x040014BD RID: 5309
		public static readonly BigInteger q = Nat256.ToBigInteger(Curve25519Field.P);

		// Token: 0x040014BE RID: 5310
		protected readonly Curve25519Point m_infinity;
	}
}
