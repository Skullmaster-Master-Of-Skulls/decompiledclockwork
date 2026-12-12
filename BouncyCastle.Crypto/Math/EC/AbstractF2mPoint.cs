using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004FE RID: 1278
	public abstract class AbstractF2mPoint : ECPointBase
	{
		// Token: 0x06002507 RID: 9479 RVA: 0x000BD108 File Offset: 0x000BC108
		protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000BD120 File Offset: 0x000BC120
		protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000BD13C File Offset: 0x000BC13C
		protected override bool SatisfiesCurveEquation()
		{
			ECCurve curve = this.Curve;
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = curve.A;
			ECFieldElement ecfieldElement2 = curve.B;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement ecfieldElement4;
			ECFieldElement ecfieldElement5;
			if (coordinateSystem == 6)
			{
				ECFieldElement ecfieldElement3 = base.RawZCoords[0];
				bool isOne = ecfieldElement3.IsOne;
				if (rawXCoord.IsZero)
				{
					ecfieldElement4 = rawYCoord.Square();
					ecfieldElement5 = ecfieldElement2;
					if (!isOne)
					{
						ECFieldElement ecfieldElement6 = ecfieldElement3.Square();
						ecfieldElement5 = ecfieldElement5.Multiply(ecfieldElement6);
					}
				}
				else
				{
					ECFieldElement ecfieldElement7 = rawYCoord;
					ECFieldElement ecfieldElement8 = rawXCoord.Square();
					if (isOne)
					{
						ecfieldElement4 = ecfieldElement7.Square().Add(ecfieldElement7).Add(ecfieldElement);
						ecfieldElement5 = ecfieldElement8.Square().Add(ecfieldElement2);
					}
					else
					{
						ECFieldElement ecfieldElement9 = ecfieldElement3.Square();
						ECFieldElement ecfieldElement10 = ecfieldElement9.Square();
						ecfieldElement4 = ecfieldElement7.Add(ecfieldElement3).MultiplyPlusProduct(ecfieldElement7, ecfieldElement, ecfieldElement9);
						ecfieldElement5 = ecfieldElement8.SquarePlusProduct(ecfieldElement2, ecfieldElement10);
					}
					ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement8);
				}
			}
			else
			{
				ecfieldElement4 = rawYCoord.Add(rawXCoord).Multiply(rawYCoord);
				switch (coordinateSystem)
				{
				case 0:
					break;
				case 1:
				{
					ECFieldElement ecfieldElement11 = base.RawZCoords[0];
					if (!ecfieldElement11.IsOne)
					{
						ECFieldElement ecfieldElement12 = ecfieldElement11.Square();
						ECFieldElement ecfieldElement13 = ecfieldElement11.Multiply(ecfieldElement12);
						ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement11);
						ecfieldElement = ecfieldElement.Multiply(ecfieldElement11);
						ecfieldElement2 = ecfieldElement2.Multiply(ecfieldElement13);
					}
					break;
				}
				default:
					throw new InvalidOperationException("unsupported coordinate system");
				}
				ecfieldElement5 = rawXCoord.Add(ecfieldElement).Multiply(rawXCoord.Square()).Add(ecfieldElement2);
			}
			return ecfieldElement4.Equals(ecfieldElement5);
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000BD2DC File Offset: 0x000BC2DC
		public override ECPoint ScaleX(ECFieldElement scale)
		{
			if (base.IsInfinity)
			{
				return this;
			}
			switch (this.CurveCoordinateSystem)
			{
			case 5:
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement ecfieldElement = rawXCoord.Multiply(scale);
				ECFieldElement ecfieldElement2 = rawYCoord.Add(rawXCoord).Divide(scale).Add(ecfieldElement);
				return this.Curve.CreateRawPoint(rawXCoord, ecfieldElement2, base.RawZCoords, base.IsCompressed);
			}
			case 6:
			{
				ECFieldElement rawXCoord2 = base.RawXCoord;
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement3 = base.RawZCoords[0];
				ECFieldElement ecfieldElement4 = rawXCoord2.Multiply(scale.Square());
				ECFieldElement ecfieldElement5 = rawYCoord2.Add(rawXCoord2).Add(ecfieldElement4);
				ECFieldElement ecfieldElement6 = ecfieldElement3.Multiply(scale);
				return this.Curve.CreateRawPoint(rawXCoord2, ecfieldElement5, new ECFieldElement[] { ecfieldElement6 }, base.IsCompressed);
			}
			default:
				return base.ScaleX(scale);
			}
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000BD3C8 File Offset: 0x000BC3C8
		public override ECPoint ScaleY(ECFieldElement scale)
		{
			if (base.IsInfinity)
			{
				return this;
			}
			switch (this.CurveCoordinateSystem)
			{
			case 5:
			case 6:
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement ecfieldElement = rawYCoord.Add(rawXCoord).Multiply(scale).Add(rawXCoord);
				return this.Curve.CreateRawPoint(rawXCoord, ecfieldElement, base.RawZCoords, base.IsCompressed);
			}
			default:
				return base.ScaleY(scale);
			}
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000BD43C File Offset: 0x000BC43C
		public override ECPoint Subtract(ECPoint b)
		{
			if (b.IsInfinity)
			{
				return this;
			}
			return this.Add(b.Negate());
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x000BD460 File Offset: 0x000BC460
		public virtual AbstractF2mPoint Tau()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement rawXCoord = base.RawXCoord;
			switch (coordinateSystem)
			{
			case 0:
			case 5:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				return (AbstractF2mPoint)curve.CreateRawPoint(rawXCoord.Square(), rawYCoord.Square(), base.IsCompressed);
			}
			case 1:
			case 6:
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement = base.RawZCoords[0];
				return (AbstractF2mPoint)curve.CreateRawPoint(rawXCoord.Square(), rawYCoord2.Square(), new ECFieldElement[] { ecfieldElement.Square() }, base.IsCompressed);
			}
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x000BD52C File Offset: 0x000BC52C
		public virtual AbstractF2mPoint TauPow(int pow)
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement rawXCoord = base.RawXCoord;
			switch (coordinateSystem)
			{
			case 0:
			case 5:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				return (AbstractF2mPoint)curve.CreateRawPoint(rawXCoord.SquarePow(pow), rawYCoord.SquarePow(pow), base.IsCompressed);
			}
			case 1:
			case 6:
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement = base.RawZCoords[0];
				return (AbstractF2mPoint)curve.CreateRawPoint(rawXCoord.SquarePow(pow), rawYCoord2.SquarePow(pow), new ECFieldElement[] { ecfieldElement.SquarePow(pow) }, base.IsCompressed);
			}
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}
	}
}
