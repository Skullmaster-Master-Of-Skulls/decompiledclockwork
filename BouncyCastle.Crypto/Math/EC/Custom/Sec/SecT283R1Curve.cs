using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000524 RID: 1316
	internal class SecT283R1Curve : AbstractF2mCurve
	{
		// Token: 0x06002776 RID: 10102 RVA: 0x000C8DC8 File Offset: 0x000C7DC8
		public SecT283R1Curve()
			: base(283, 5, 7, 12)
		{
			this.m_infinity = new SecT283R1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.One);
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("027B680AC8B8596DA5A4AF8A19A0303FCA97FD7645309FA2A581485AF6263E313B79A2F5")));
			this.m_order = new BigInteger(1, Hex.Decode("03FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEF90399660FC938A90165B042A7CEFADB307"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x000C8E48 File Offset: 0x000C7E48
		protected override ECCurve CloneCurve()
		{
			return new SecT283R1Curve();
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x000C8E5C File Offset: 0x000C7E5C
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002779 RID: 10105 RVA: 0x000C8E74 File Offset: 0x000C7E74
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600277A RID: 10106 RVA: 0x000C8E88 File Offset: 0x000C7E88
		public override int FieldSize
		{
			get
			{
				return 283;
			}
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x000C8E9C File Offset: 0x000C7E9C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT283FieldElement(x);
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x000C8EB0 File Offset: 0x000C7EB0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT283R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x000C8EC8 File Offset: 0x000C7EC8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT283R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x000C8EE0 File Offset: 0x000C7EE0
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x0600277F RID: 10111 RVA: 0x000C8EF0 File Offset: 0x000C7EF0
		public virtual int M
		{
			get
			{
				return 283;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x000C8F04 File Offset: 0x000C7F04
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002781 RID: 10113 RVA: 0x000C8F14 File Offset: 0x000C7F14
		public virtual int K1
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x000C8F24 File Offset: 0x000C7F24
		public virtual int K2
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002783 RID: 10115 RVA: 0x000C8F34 File Offset: 0x000C7F34
		public virtual int K3
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x04001573 RID: 5491
		private const int SecT283R1_DEFAULT_COORDS = 6;

		// Token: 0x04001574 RID: 5492
		protected readonly SecT283R1Point m_infinity;
	}
}
