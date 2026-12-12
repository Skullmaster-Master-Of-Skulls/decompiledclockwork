using System;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200052E RID: 1326
	internal class SecT571K1Curve : AbstractF2mCurve
	{
		// Token: 0x06002828 RID: 10280 RVA: 0x000CBE9C File Offset: 0x000CAE9C
		public SecT571K1Curve()
			: base(571, 2, 5, 10)
		{
			this.m_infinity = new SecT571K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.One);
			this.m_order = new BigInteger(1, Hex.Decode("020000000000000000000000000000000000000000000000000000000000000000000000131850E1F19A63E4B391A8DB917F4138B630D84BE5D639381E91DEB45CFE778F637C1001"));
			this.m_cofactor = BigInteger.ValueOf(4L);
			this.m_coord = 6;
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x000CBF14 File Offset: 0x000CAF14
		protected override ECCurve CloneCurve()
		{
			return new SecT571K1Curve();
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x000CBF28 File Offset: 0x000CAF28
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x000CBF40 File Offset: 0x000CAF40
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			return new WTauNafMultiplier();
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600282C RID: 10284 RVA: 0x000CBF54 File Offset: 0x000CAF54
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x000CBF68 File Offset: 0x000CAF68
		public override int FieldSize
		{
			get
			{
				return 571;
			}
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000CBF7C File Offset: 0x000CAF7C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT571FieldElement(x);
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000CBF90 File Offset: 0x000CAF90
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT571K1Point(this, x, y, withCompression);
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000CBFA8 File Offset: 0x000CAFA8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT571K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x000CBFC0 File Offset: 0x000CAFC0
		public override bool IsKoblitz
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002832 RID: 10290 RVA: 0x000CBFD0 File Offset: 0x000CAFD0
		public virtual int M
		{
			get
			{
				return 571;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x000CBFE4 File Offset: 0x000CAFE4
		public virtual bool IsTrinomial
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x000CBFF4 File Offset: 0x000CAFF4
		public virtual int K1
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x000CC004 File Offset: 0x000CB004
		public virtual int K2
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002836 RID: 10294 RVA: 0x000CC014 File Offset: 0x000CB014
		public virtual int K3
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x04001580 RID: 5504
		private const int SecT571K1_DEFAULT_COORDS = 6;

		// Token: 0x04001581 RID: 5505
		protected readonly SecT571K1Point m_infinity;
	}
}
