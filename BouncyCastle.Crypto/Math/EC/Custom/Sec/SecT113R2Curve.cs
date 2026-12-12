using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000500 RID: 1280
	internal class SecT113R2Curve : AbstractF2mCurve
	{
		// Token: 0x06002519 RID: 9497 RVA: 0x000BDCC4 File Offset: 0x000BCCC4
		public SecT113R2Curve()
			: base(113, 9, 0, 0)
		{
			this.m_infinity = new SecT113R2Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("00689918DBEC7E5A0DD6DFC0AA55C7")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0095E9A9EC9B297BD4BF36E059184F")));
			this.m_order = new BigInteger(1, Hex.Decode("010000000000000108789B2496AF93"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000BDD4C File Offset: 0x000BCD4C
		protected override ECCurve CloneCurve()
		{
			return new SecT113R2Curve();
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000BDD60 File Offset: 0x000BCD60
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x000BDD78 File Offset: 0x000BCD78
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x000BDD8C File Offset: 0x000BCD8C
		public override int FieldSize
		{
			get
			{
				return 113;
			}
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000BDD9C File Offset: 0x000BCD9C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT113FieldElement(x);
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x000BDDB0 File Offset: 0x000BCDB0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT113R2Point(this, x, y, withCompression);
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x000BDDC8 File Offset: 0x000BCDC8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT113R2Point(this, x, y, zs, withCompression);
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x000BDDE0 File Offset: 0x000BCDE0
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06002522 RID: 9506 RVA: 0x000BDDF0 File Offset: 0x000BCDF0
		public virtual int M
		{
			get
			{
				return 113;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06002523 RID: 9507 RVA: 0x000BDE00 File Offset: 0x000BCE00
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x000BDE10 File Offset: 0x000BCE10
		public virtual int K1
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06002525 RID: 9509 RVA: 0x000BDE20 File Offset: 0x000BCE20
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x000BDE30 File Offset: 0x000BCE30
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001546 RID: 5446
		private const int SecT113R2_DEFAULT_COORDS = 6;

		// Token: 0x04001547 RID: 5447
		protected readonly SecT113R2Point m_infinity;
	}
}
