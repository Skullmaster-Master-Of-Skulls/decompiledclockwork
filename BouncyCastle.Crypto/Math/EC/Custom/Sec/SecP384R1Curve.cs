using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F2 RID: 1266
	internal class SecP384R1Curve : AbstractFpCurve
	{
		// Token: 0x06002448 RID: 9288 RVA: 0x000B9FC8 File Offset: 0x000B8FC8
		public SecP384R1Curve()
			: base(SecP384R1Curve.q)
		{
			this.m_infinity = new SecP384R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFF0000000000000000FFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("B3312FA7E23EE7E4988E056BE3F82D19181D9C6EFE8141120314088F5013875AC656398D8A2ED19D2A85C8EDD3EC2AEF")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFC7634D81F4372DDF581A0DB248B0A77AECEC196ACCC52973"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000BA050 File Offset: 0x000B9050
		protected override ECCurve CloneCurve()
		{
			return new SecP384R1Curve();
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x000BA064 File Offset: 0x000B9064
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x000BA07C File Offset: 0x000B907C
		public virtual BigInteger Q
		{
			get
			{
				return SecP384R1Curve.q;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x000BA090 File Offset: 0x000B9090
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x000BA0A4 File Offset: 0x000B90A4
		public override int FieldSize
		{
			get
			{
				return SecP384R1Curve.q.BitLength;
			}
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x000BA0BC File Offset: 0x000B90BC
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP384R1FieldElement(x);
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x000BA0D0 File Offset: 0x000B90D0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP384R1Point(this, x, y, withCompression);
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x000BA0E8 File Offset: 0x000B90E8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP384R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x0400152F RID: 5423
		private const int SecP384R1_DEFAULT_COORDS = 2;

		// Token: 0x04001530 RID: 5424
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFF0000000000000000FFFFFFFF"));

		// Token: 0x04001531 RID: 5425
		protected readonly SecP384R1Point m_infinity;
	}
}
