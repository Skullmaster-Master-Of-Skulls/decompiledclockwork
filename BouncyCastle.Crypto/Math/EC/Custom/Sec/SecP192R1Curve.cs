using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004DE RID: 1246
	internal class SecP192R1Curve : AbstractFpCurve
	{
		// Token: 0x06002316 RID: 8982 RVA: 0x000B4724 File Offset: 0x000B3724
		public SecP192R1Curve()
			: base(SecP192R1Curve.q)
		{
			this.m_infinity = new SecP192R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("64210519E59C80E70FA7E9AB72243049FEB8DEECC146B9B1")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFF99DEF836146BC9B1B4D22831"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x000B47AC File Offset: 0x000B37AC
		protected override ECCurve CloneCurve()
		{
			return new SecP192R1Curve();
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x000B47C0 File Offset: 0x000B37C0
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000B47D8 File Offset: 0x000B37D8
		public virtual BigInteger Q
		{
			get
			{
				return SecP192R1Curve.q;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x0600231A RID: 8986 RVA: 0x000B47EC File Offset: 0x000B37EC
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x000B4800 File Offset: 0x000B3800
		public override int FieldSize
		{
			get
			{
				return SecP192R1Curve.q.BitLength;
			}
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000B4818 File Offset: 0x000B3818
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP192R1FieldElement(x);
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000B482C File Offset: 0x000B382C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP192R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x000B4844 File Offset: 0x000B3844
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP192R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040014FB RID: 5371
		private const int SecP192R1_DEFAULT_COORDS = 2;

		// Token: 0x040014FC RID: 5372
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFF"));

		// Token: 0x040014FD RID: 5373
		protected readonly SecP192R1Point m_infinity;
	}
}
