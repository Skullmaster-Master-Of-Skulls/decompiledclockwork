using System;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000522 RID: 1314
	internal class SecT283K1Curve : AbstractF2mCurve
	{
		// Token: 0x0600275D RID: 10077 RVA: 0x000C85B8 File Offset: 0x000C75B8
		public SecT283K1Curve()
			: base(283, 5, 7, 12)
		{
			this.m_infinity = new SecT283K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.One);
			this.m_order = new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFE9AE2ED07577265DFF7F94451E061E163C61"));
			this.m_cofactor = BigInteger.ValueOf(4L);
			this.m_coord = 6;
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000C8630 File Offset: 0x000C7630
		protected override ECCurve CloneCurve()
		{
			return new SecT283K1Curve();
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x000C8644 File Offset: 0x000C7644
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000C865C File Offset: 0x000C765C
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			return new WTauNafMultiplier();
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002761 RID: 10081 RVA: 0x000C8670 File Offset: 0x000C7670
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x000C8684 File Offset: 0x000C7684
		public override int FieldSize
		{
			get
			{
				return 283;
			}
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x000C8698 File Offset: 0x000C7698
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT283FieldElement(x);
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x000C86AC File Offset: 0x000C76AC
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT283K1Point(this, x, y, withCompression);
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x000C86C4 File Offset: 0x000C76C4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT283K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x000C86DC File Offset: 0x000C76DC
		public override bool IsKoblitz
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x000C86EC File Offset: 0x000C76EC
		public virtual int M
		{
			get
			{
				return 283;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x000C8700 File Offset: 0x000C7700
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x000C8710 File Offset: 0x000C7710
		public virtual int K1
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x000C8720 File Offset: 0x000C7720
		public virtual int K2
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000C8730 File Offset: 0x000C7730
		public virtual int K3
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x04001571 RID: 5489
		private const int SecT283K1_DEFAULT_COORDS = 6;

		// Token: 0x04001572 RID: 5490
		protected readonly SecT283K1Point m_infinity;
	}
}
