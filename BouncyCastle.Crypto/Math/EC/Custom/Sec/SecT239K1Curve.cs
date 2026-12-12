using System;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200051E RID: 1310
	internal class SecT239K1Curve : AbstractF2mCurve
	{
		// Token: 0x0600270F RID: 9999 RVA: 0x000C6EE0 File Offset: 0x000C5EE0
		public SecT239K1Curve()
			: base(239, 158, 0, 0)
		{
			this.m_infinity = new SecT239K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.One);
			this.m_order = new BigInteger(1, Hex.Decode("2000000000000000000000000000005A79FEC67CB6E91F1C1DA800E478A5"));
			this.m_cofactor = BigInteger.ValueOf(4L);
			this.m_coord = 6;
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000C6F5C File Offset: 0x000C5F5C
		protected override ECCurve CloneCurve()
		{
			return new SecT239K1Curve();
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000C6F70 File Offset: 0x000C5F70
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000C6F88 File Offset: 0x000C5F88
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			return new WTauNafMultiplier();
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x000C6F9C File Offset: 0x000C5F9C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002714 RID: 10004 RVA: 0x000C6FB0 File Offset: 0x000C5FB0
		public override int FieldSize
		{
			get
			{
				return 239;
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000C6FC4 File Offset: 0x000C5FC4
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT239FieldElement(x);
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000C6FD8 File Offset: 0x000C5FD8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT239K1Point(this, x, y, withCompression);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000C6FF0 File Offset: 0x000C5FF0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT239K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002718 RID: 10008 RVA: 0x000C7008 File Offset: 0x000C6008
		public override bool IsKoblitz
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002719 RID: 10009 RVA: 0x000C7018 File Offset: 0x000C6018
		public virtual int M
		{
			get
			{
				return 239;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x0600271A RID: 10010 RVA: 0x000C702C File Offset: 0x000C602C
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600271B RID: 10011 RVA: 0x000C703C File Offset: 0x000C603C
		public virtual int K1
		{
			get
			{
				return 158;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x0600271C RID: 10012 RVA: 0x000C7050 File Offset: 0x000C6050
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x0600271D RID: 10013 RVA: 0x000C7060 File Offset: 0x000C6060
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0400156B RID: 5483
		private const int SecT239K1_DEFAULT_COORDS = 6;

		// Token: 0x0400156C RID: 5484
		protected readonly SecT239K1Point m_infinity;
	}
}
