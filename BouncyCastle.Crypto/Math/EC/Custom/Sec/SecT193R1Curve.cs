using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000512 RID: 1298
	internal class SecT193R1Curve : AbstractF2mCurve
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x000C33A4 File Offset: 0x000C23A4
		public SecT193R1Curve()
			: base(193, 15, 0, 0)
		{
			this.m_infinity = new SecT193R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("0017858FEB7A98975169E171F77B4087DE098AC8A911DF7B01")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("00FDFB49BFE6C3A89FACADAA7A1E5BBC7CC1C2E5D831478814")));
			this.m_order = new BigInteger(1, Hex.Decode("01000000000000000000000000C7F34A778F443ACC920EBA49"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000C3430 File Offset: 0x000C2430
		protected override ECCurve CloneCurve()
		{
			return new SecT193R1Curve();
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000C3444 File Offset: 0x000C2444
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002649 RID: 9801 RVA: 0x000C345C File Offset: 0x000C245C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x000C3470 File Offset: 0x000C2470
		public override int FieldSize
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000C3484 File Offset: 0x000C2484
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT193FieldElement(x);
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x000C3498 File Offset: 0x000C2498
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT193R1Point(this, x, y, withCompression);
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x000C34B0 File Offset: 0x000C24B0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT193R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x000C34C8 File Offset: 0x000C24C8
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x000C34D8 File Offset: 0x000C24D8
		public virtual int M
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x000C34EC File Offset: 0x000C24EC
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x000C34FC File Offset: 0x000C24FC
		public virtual int K1
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000C350C File Offset: 0x000C250C
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x000C351C File Offset: 0x000C251C
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0400155D RID: 5469
		private const int SecT193R1_DEFAULT_COORDS = 6;

		// Token: 0x0400155E RID: 5470
		protected readonly SecT193R1Point m_infinity;
	}
}
