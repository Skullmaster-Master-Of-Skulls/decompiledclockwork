using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004FD RID: 1277
	internal class SecT113R1Curve : AbstractF2mCurve
	{
		// Token: 0x060024F9 RID: 9465 RVA: 0x000BCF8C File Offset: 0x000BBF8C
		public SecT113R1Curve()
			: base(113, 9, 0, 0)
		{
			this.m_infinity = new SecT113R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("003088250CA6E7C7FE649CE85820F7")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("00E8BEE4D3E2260744188BE0E9C723")));
			this.m_order = new BigInteger(1, Hex.Decode("0100000000000000D9CCEC8A39E56F"));
			this.m_cofactor = BigInteger.Two;
			this.m_coord = 6;
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x000BD014 File Offset: 0x000BC014
		protected override ECCurve CloneCurve()
		{
			return new SecT113R1Curve();
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000BD028 File Offset: 0x000BC028
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 6;
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x000BD040 File Offset: 0x000BC040
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x000BD054 File Offset: 0x000BC054
		public override int FieldSize
		{
			get
			{
				return 113;
			}
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x000BD064 File Offset: 0x000BC064
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecT113FieldElement(x);
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x000BD078 File Offset: 0x000BC078
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecT113R1Point(this, x, y, withCompression);
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x000BD090 File Offset: 0x000BC090
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecT113R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x000BD0A8 File Offset: 0x000BC0A8
		public override bool IsKoblitz
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x000BD0B8 File Offset: 0x000BC0B8
		public virtual int M
		{
			get
			{
				return 113;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x000BD0C8 File Offset: 0x000BC0C8
		public virtual bool IsTrinomial
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06002504 RID: 9476 RVA: 0x000BD0D8 File Offset: 0x000BC0D8
		public virtual int K1
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x000BD0E8 File Offset: 0x000BC0E8
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x000BD0F8 File Offset: 0x000BC0F8
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001544 RID: 5444
		private const int SecT113R1_DEFAULT_COORDS = 6;

		// Token: 0x04001545 RID: 5445
		protected readonly SecT113R1Point m_infinity;
	}
}
