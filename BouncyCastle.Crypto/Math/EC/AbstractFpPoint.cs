using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004CA RID: 1226
	public abstract class AbstractFpPoint : ECPointBase
	{
		// Token: 0x06002203 RID: 8707 RVA: 0x000AF5A0 File Offset: 0x000AE5A0
		protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000AF5B8 File Offset: 0x000AE5B8
		protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x000AF5D4 File Offset: 0x000AE5D4
		protected internal override bool CompressionYTilde
		{
			get
			{
				return this.AffineYCoord.TestBitZero();
			}
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000AF5EC File Offset: 0x000AE5EC
		protected override bool SatisfiesCurveEquation()
		{
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = this.Curve.A;
			ECFieldElement ecfieldElement2 = this.Curve.B;
			ECFieldElement ecfieldElement3 = rawYCoord.Square();
			switch (this.CurveCoordinateSystem)
			{
			case 0:
				break;
			case 1:
			{
				ECFieldElement ecfieldElement4 = base.RawZCoords[0];
				if (!ecfieldElement4.IsOne)
				{
					ECFieldElement ecfieldElement5 = ecfieldElement4.Square();
					ECFieldElement ecfieldElement6 = ecfieldElement4.Multiply(ecfieldElement5);
					ecfieldElement3 = ecfieldElement3.Multiply(ecfieldElement4);
					ecfieldElement = ecfieldElement.Multiply(ecfieldElement5);
					ecfieldElement2 = ecfieldElement2.Multiply(ecfieldElement6);
				}
				break;
			}
			case 2:
			case 3:
			case 4:
			{
				ECFieldElement ecfieldElement7 = base.RawZCoords[0];
				if (!ecfieldElement7.IsOne)
				{
					ECFieldElement ecfieldElement8 = ecfieldElement7.Square();
					ECFieldElement ecfieldElement9 = ecfieldElement8.Square();
					ECFieldElement ecfieldElement10 = ecfieldElement8.Multiply(ecfieldElement9);
					ecfieldElement = ecfieldElement.Multiply(ecfieldElement9);
					ecfieldElement2 = ecfieldElement2.Multiply(ecfieldElement10);
				}
				break;
			}
			default:
				throw new InvalidOperationException("unsupported coordinate system");
			}
			ECFieldElement ecfieldElement11 = rawXCoord.Square().Add(ecfieldElement).Multiply(rawXCoord)
				.Add(ecfieldElement2);
			return ecfieldElement3.Equals(ecfieldElement11);
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x000AF70C File Offset: 0x000AE70C
		public override ECPoint Subtract(ECPoint b)
		{
			if (b.IsInfinity)
			{
				return this;
			}
			return this.Add(b.Negate());
		}
	}
}
