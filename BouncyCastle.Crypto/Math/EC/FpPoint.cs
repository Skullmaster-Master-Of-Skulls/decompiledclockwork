using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x0200054F RID: 1359
	public class FpPoint : AbstractFpPoint
	{
		// Token: 0x0600292A RID: 10538 RVA: 0x000D09EC File Offset: 0x000CF9EC
		public FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y)
			: this(curve, x, y, false)
		{
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000D0A04 File Offset: 0x000CFA04
		public FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000D0A34 File Offset: 0x000CFA34
		internal FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000D0A50 File Offset: 0x000CFA50
		protected override ECPoint Detach()
		{
			return new FpPoint(null, this.AffineXCoord, this.AffineYCoord);
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x000D0A70 File Offset: 0x000CFA70
		public override ECFieldElement GetZCoord(int index)
		{
			if (index == 1 && 4 == this.CurveCoordinateSystem)
			{
				return this.GetJacobianModifiedW();
			}
			return base.GetZCoord(index);
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000D0A98 File Offset: 0x000CFA98
		public override ECPoint Add(ECPoint b)
		{
			if (base.IsInfinity)
			{
				return b;
			}
			if (b.IsInfinity)
			{
				return this;
			}
			if (this == b)
			{
				return this.Twice();
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement rawXCoord2 = b.RawXCoord;
			ECFieldElement rawYCoord2 = b.RawYCoord;
			switch (coordinateSystem)
			{
			case 0:
			{
				ECFieldElement ecfieldElement = rawXCoord2.Subtract(rawXCoord);
				ECFieldElement ecfieldElement2 = rawYCoord2.Subtract(rawYCoord);
				if (!ecfieldElement.IsZero)
				{
					ECFieldElement ecfieldElement3 = ecfieldElement2.Divide(ecfieldElement);
					ECFieldElement ecfieldElement4 = ecfieldElement3.Square().Subtract(rawXCoord).Subtract(rawXCoord2);
					ECFieldElement ecfieldElement5 = ecfieldElement3.Multiply(rawXCoord.Subtract(ecfieldElement4)).Subtract(rawYCoord);
					return new FpPoint(this.Curve, ecfieldElement4, ecfieldElement5, base.IsCompressed);
				}
				if (ecfieldElement2.IsZero)
				{
					return this.Twice();
				}
				return this.Curve.Infinity;
			}
			case 1:
			{
				ECFieldElement ecfieldElement6 = base.RawZCoords[0];
				ECFieldElement ecfieldElement7 = b.RawZCoords[0];
				bool isOne = ecfieldElement6.IsOne;
				bool isOne2 = ecfieldElement7.IsOne;
				ECFieldElement ecfieldElement8 = (isOne ? rawYCoord2 : rawYCoord2.Multiply(ecfieldElement6));
				ECFieldElement ecfieldElement9 = (isOne2 ? rawYCoord : rawYCoord.Multiply(ecfieldElement7));
				ECFieldElement ecfieldElement10 = ecfieldElement8.Subtract(ecfieldElement9);
				ECFieldElement ecfieldElement11 = (isOne ? rawXCoord2 : rawXCoord2.Multiply(ecfieldElement6));
				ECFieldElement ecfieldElement12 = (isOne2 ? rawXCoord : rawXCoord.Multiply(ecfieldElement7));
				ECFieldElement ecfieldElement13 = ecfieldElement11.Subtract(ecfieldElement12);
				if (!ecfieldElement13.IsZero)
				{
					ECFieldElement ecfieldElement14 = (isOne ? ecfieldElement7 : (isOne2 ? ecfieldElement6 : ecfieldElement6.Multiply(ecfieldElement7)));
					ECFieldElement ecfieldElement15 = ecfieldElement13.Square();
					ECFieldElement ecfieldElement16 = ecfieldElement15.Multiply(ecfieldElement13);
					ECFieldElement ecfieldElement17 = ecfieldElement15.Multiply(ecfieldElement12);
					ECFieldElement ecfieldElement18 = ecfieldElement10.Square().Multiply(ecfieldElement14).Subtract(ecfieldElement16)
						.Subtract(this.Two(ecfieldElement17));
					ECFieldElement ecfieldElement19 = ecfieldElement13.Multiply(ecfieldElement18);
					ECFieldElement ecfieldElement20 = ecfieldElement17.Subtract(ecfieldElement18).MultiplyMinusProduct(ecfieldElement10, ecfieldElement9, ecfieldElement16);
					ECFieldElement ecfieldElement21 = ecfieldElement16.Multiply(ecfieldElement14);
					return new FpPoint(curve, ecfieldElement19, ecfieldElement20, new ECFieldElement[] { ecfieldElement21 }, base.IsCompressed);
				}
				if (ecfieldElement10.IsZero)
				{
					return this.Twice();
				}
				return curve.Infinity;
			}
			case 2:
			case 4:
			{
				ECFieldElement ecfieldElement22 = base.RawZCoords[0];
				ECFieldElement ecfieldElement23 = b.RawZCoords[0];
				bool isOne3 = ecfieldElement22.IsOne;
				ECFieldElement ecfieldElement24 = null;
				ECFieldElement ecfieldElement31;
				ECFieldElement ecfieldElement32;
				ECFieldElement ecfieldElement33;
				if (!isOne3 && ecfieldElement22.Equals(ecfieldElement23))
				{
					ECFieldElement ecfieldElement25 = rawXCoord.Subtract(rawXCoord2);
					ECFieldElement ecfieldElement26 = rawYCoord.Subtract(rawYCoord2);
					if (ecfieldElement25.IsZero)
					{
						if (ecfieldElement26.IsZero)
						{
							return this.Twice();
						}
						return curve.Infinity;
					}
					else
					{
						ECFieldElement ecfieldElement27 = ecfieldElement25.Square();
						ECFieldElement ecfieldElement28 = rawXCoord.Multiply(ecfieldElement27);
						ECFieldElement ecfieldElement29 = rawXCoord2.Multiply(ecfieldElement27);
						ECFieldElement ecfieldElement30 = ecfieldElement28.Subtract(ecfieldElement29).Multiply(rawYCoord);
						ecfieldElement31 = ecfieldElement26.Square().Subtract(ecfieldElement28).Subtract(ecfieldElement29);
						ecfieldElement32 = ecfieldElement28.Subtract(ecfieldElement31).Multiply(ecfieldElement26).Subtract(ecfieldElement30);
						ecfieldElement33 = ecfieldElement25;
						if (isOne3)
						{
							ecfieldElement24 = ecfieldElement27;
						}
						else
						{
							ecfieldElement33 = ecfieldElement33.Multiply(ecfieldElement22);
						}
					}
				}
				else
				{
					ECFieldElement ecfieldElement34;
					ECFieldElement ecfieldElement35;
					if (isOne3)
					{
						ecfieldElement34 = rawXCoord2;
						ecfieldElement35 = rawYCoord2;
					}
					else
					{
						ECFieldElement ecfieldElement36 = ecfieldElement22.Square();
						ecfieldElement34 = ecfieldElement36.Multiply(rawXCoord2);
						ECFieldElement ecfieldElement37 = ecfieldElement36.Multiply(ecfieldElement22);
						ecfieldElement35 = ecfieldElement37.Multiply(rawYCoord2);
					}
					bool isOne4 = ecfieldElement23.IsOne;
					ECFieldElement ecfieldElement38;
					ECFieldElement ecfieldElement39;
					if (isOne4)
					{
						ecfieldElement38 = rawXCoord;
						ecfieldElement39 = rawYCoord;
					}
					else
					{
						ECFieldElement ecfieldElement40 = ecfieldElement23.Square();
						ecfieldElement38 = ecfieldElement40.Multiply(rawXCoord);
						ECFieldElement ecfieldElement41 = ecfieldElement40.Multiply(ecfieldElement23);
						ecfieldElement39 = ecfieldElement41.Multiply(rawYCoord);
					}
					ECFieldElement ecfieldElement42 = ecfieldElement38.Subtract(ecfieldElement34);
					ECFieldElement ecfieldElement43 = ecfieldElement39.Subtract(ecfieldElement35);
					if (ecfieldElement42.IsZero)
					{
						if (ecfieldElement43.IsZero)
						{
							return this.Twice();
						}
						return curve.Infinity;
					}
					else
					{
						ECFieldElement ecfieldElement44 = ecfieldElement42.Square();
						ECFieldElement ecfieldElement45 = ecfieldElement44.Multiply(ecfieldElement42);
						ECFieldElement ecfieldElement46 = ecfieldElement44.Multiply(ecfieldElement38);
						ecfieldElement31 = ecfieldElement43.Square().Add(ecfieldElement45).Subtract(this.Two(ecfieldElement46));
						ecfieldElement32 = ecfieldElement46.Subtract(ecfieldElement31).MultiplyMinusProduct(ecfieldElement43, ecfieldElement45, ecfieldElement39);
						ecfieldElement33 = ecfieldElement42;
						if (!isOne3)
						{
							ecfieldElement33 = ecfieldElement33.Multiply(ecfieldElement22);
						}
						if (!isOne4)
						{
							ecfieldElement33 = ecfieldElement33.Multiply(ecfieldElement23);
						}
						if (ecfieldElement33 == ecfieldElement42)
						{
							ecfieldElement24 = ecfieldElement44;
						}
					}
				}
				ECFieldElement[] array;
				if (coordinateSystem == 4)
				{
					ECFieldElement ecfieldElement47 = this.CalculateJacobianModifiedW(ecfieldElement33, ecfieldElement24);
					array = new ECFieldElement[] { ecfieldElement33, ecfieldElement47 };
				}
				else
				{
					array = new ECFieldElement[] { ecfieldElement33 };
				}
				return new FpPoint(curve, ecfieldElement31, ecfieldElement32, array, base.IsCompressed);
			}
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x000D0F5C File Offset: 0x000CFF5C
		public override ECPoint Twice()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			ECFieldElement rawYCoord = base.RawYCoord;
			if (rawYCoord.IsZero)
			{
				return curve.Infinity;
			}
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement rawXCoord = base.RawXCoord;
			switch (coordinateSystem)
			{
			case 0:
			{
				ECFieldElement ecfieldElement = rawXCoord.Square();
				ECFieldElement ecfieldElement2 = this.Three(ecfieldElement).Add(this.Curve.A).Divide(this.Two(rawYCoord));
				ECFieldElement ecfieldElement3 = ecfieldElement2.Square().Subtract(this.Two(rawXCoord));
				ECFieldElement ecfieldElement4 = ecfieldElement2.Multiply(rawXCoord.Subtract(ecfieldElement3)).Subtract(rawYCoord);
				return new FpPoint(this.Curve, ecfieldElement3, ecfieldElement4, base.IsCompressed);
			}
			case 1:
			{
				ECFieldElement ecfieldElement5 = base.RawZCoords[0];
				bool isOne = ecfieldElement5.IsOne;
				ECFieldElement ecfieldElement6 = curve.A;
				if (!ecfieldElement6.IsZero && !isOne)
				{
					ecfieldElement6 = ecfieldElement6.Multiply(ecfieldElement5.Square());
				}
				ecfieldElement6 = ecfieldElement6.Add(this.Three(rawXCoord.Square()));
				ECFieldElement ecfieldElement7 = (isOne ? rawYCoord : rawYCoord.Multiply(ecfieldElement5));
				ECFieldElement ecfieldElement8 = (isOne ? rawYCoord.Square() : ecfieldElement7.Multiply(rawYCoord));
				ECFieldElement ecfieldElement9 = rawXCoord.Multiply(ecfieldElement8);
				ECFieldElement ecfieldElement10 = this.Four(ecfieldElement9);
				ECFieldElement ecfieldElement11 = ecfieldElement6.Square().Subtract(this.Two(ecfieldElement10));
				ECFieldElement ecfieldElement12 = this.Two(ecfieldElement7);
				ECFieldElement ecfieldElement13 = ecfieldElement11.Multiply(ecfieldElement12);
				ECFieldElement ecfieldElement14 = this.Two(ecfieldElement8);
				ECFieldElement ecfieldElement15 = ecfieldElement10.Subtract(ecfieldElement11).Multiply(ecfieldElement6).Subtract(this.Two(ecfieldElement14.Square()));
				ECFieldElement ecfieldElement16 = (isOne ? this.Two(ecfieldElement14) : ecfieldElement12.Square());
				ECFieldElement ecfieldElement17 = this.Two(ecfieldElement16).Multiply(ecfieldElement7);
				return new FpPoint(curve, ecfieldElement13, ecfieldElement15, new ECFieldElement[] { ecfieldElement17 }, base.IsCompressed);
			}
			case 2:
			{
				ECFieldElement ecfieldElement18 = base.RawZCoords[0];
				bool isOne2 = ecfieldElement18.IsOne;
				ECFieldElement ecfieldElement19 = rawYCoord.Square();
				ECFieldElement ecfieldElement20 = ecfieldElement19.Square();
				ECFieldElement a = curve.A;
				ECFieldElement ecfieldElement21 = a.Negate();
				ECFieldElement ecfieldElement23;
				ECFieldElement ecfieldElement24;
				if (ecfieldElement21.ToBigInteger().Equals(BigInteger.ValueOf(3L)))
				{
					ECFieldElement ecfieldElement22 = (isOne2 ? ecfieldElement18 : ecfieldElement18.Square());
					ecfieldElement23 = this.Three(rawXCoord.Add(ecfieldElement22).Multiply(rawXCoord.Subtract(ecfieldElement22)));
					ecfieldElement24 = this.Four(ecfieldElement19.Multiply(rawXCoord));
				}
				else
				{
					ECFieldElement ecfieldElement25 = rawXCoord.Square();
					ecfieldElement23 = this.Three(ecfieldElement25);
					if (isOne2)
					{
						ecfieldElement23 = ecfieldElement23.Add(a);
					}
					else if (!a.IsZero)
					{
						ECFieldElement ecfieldElement26 = (isOne2 ? ecfieldElement18 : ecfieldElement18.Square());
						ECFieldElement ecfieldElement27 = ecfieldElement26.Square();
						if (ecfieldElement21.BitLength < a.BitLength)
						{
							ecfieldElement23 = ecfieldElement23.Subtract(ecfieldElement27.Multiply(ecfieldElement21));
						}
						else
						{
							ecfieldElement23 = ecfieldElement23.Add(ecfieldElement27.Multiply(a));
						}
					}
					ecfieldElement24 = this.Four(rawXCoord.Multiply(ecfieldElement19));
				}
				ECFieldElement ecfieldElement28 = ecfieldElement23.Square().Subtract(this.Two(ecfieldElement24));
				ECFieldElement ecfieldElement29 = ecfieldElement24.Subtract(ecfieldElement28).Multiply(ecfieldElement23).Subtract(this.Eight(ecfieldElement20));
				ECFieldElement ecfieldElement30 = this.Two(rawYCoord);
				if (!isOne2)
				{
					ecfieldElement30 = ecfieldElement30.Multiply(ecfieldElement18);
				}
				return new FpPoint(curve, ecfieldElement28, ecfieldElement29, new ECFieldElement[] { ecfieldElement30 }, base.IsCompressed);
			}
			case 4:
				return this.TwiceJacobianModified(true);
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x000D12F4 File Offset: 0x000D02F4
		public override ECPoint TwicePlus(ECPoint b)
		{
			if (this == b)
			{
				return this.ThreeTimes();
			}
			if (base.IsInfinity)
			{
				return b;
			}
			if (b.IsInfinity)
			{
				return this.Twice();
			}
			ECFieldElement rawYCoord = base.RawYCoord;
			if (rawYCoord.IsZero)
			{
				return b;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			int num = coordinateSystem;
			if (num != 0)
			{
				if (num != 4)
				{
					return this.Twice().Add(b);
				}
				return this.TwiceJacobianModified(false).Add(b);
			}
			else
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement rawXCoord2 = b.RawXCoord;
				ECFieldElement rawYCoord2 = b.RawYCoord;
				ECFieldElement ecfieldElement = rawXCoord2.Subtract(rawXCoord);
				ECFieldElement ecfieldElement2 = rawYCoord2.Subtract(rawYCoord);
				if (ecfieldElement.IsZero)
				{
					if (ecfieldElement2.IsZero)
					{
						return this.ThreeTimes();
					}
					return this;
				}
				else
				{
					ECFieldElement ecfieldElement3 = ecfieldElement.Square();
					ECFieldElement ecfieldElement4 = ecfieldElement2.Square();
					ECFieldElement ecfieldElement5 = ecfieldElement3.Multiply(this.Two(rawXCoord).Add(rawXCoord2)).Subtract(ecfieldElement4);
					if (ecfieldElement5.IsZero)
					{
						return this.Curve.Infinity;
					}
					ECFieldElement ecfieldElement6 = ecfieldElement5.Multiply(ecfieldElement);
					ECFieldElement ecfieldElement7 = ecfieldElement6.Invert();
					ECFieldElement ecfieldElement8 = ecfieldElement5.Multiply(ecfieldElement7).Multiply(ecfieldElement2);
					ECFieldElement ecfieldElement9 = this.Two(rawYCoord).Multiply(ecfieldElement3).Multiply(ecfieldElement)
						.Multiply(ecfieldElement7)
						.Subtract(ecfieldElement8);
					ECFieldElement ecfieldElement10 = ecfieldElement9.Subtract(ecfieldElement8).Multiply(ecfieldElement8.Add(ecfieldElement9)).Add(rawXCoord2);
					ECFieldElement ecfieldElement11 = rawXCoord.Subtract(ecfieldElement10).Multiply(ecfieldElement9).Subtract(rawYCoord);
					return new FpPoint(this.Curve, ecfieldElement10, ecfieldElement11, base.IsCompressed);
				}
			}
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000D1498 File Offset: 0x000D0498
		public override ECPoint ThreeTimes()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECFieldElement rawYCoord = base.RawYCoord;
			if (rawYCoord.IsZero)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			int num = coordinateSystem;
			if (num != 0)
			{
				if (num != 4)
				{
					return this.Twice().Add(this);
				}
				return this.TwiceJacobianModified(false).Add(this);
			}
			else
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement ecfieldElement = this.Two(rawYCoord);
				ECFieldElement ecfieldElement2 = ecfieldElement.Square();
				ECFieldElement ecfieldElement3 = this.Three(rawXCoord.Square()).Add(this.Curve.A);
				ECFieldElement ecfieldElement4 = ecfieldElement3.Square();
				ECFieldElement ecfieldElement5 = this.Three(rawXCoord).Multiply(ecfieldElement2).Subtract(ecfieldElement4);
				if (ecfieldElement5.IsZero)
				{
					return this.Curve.Infinity;
				}
				ECFieldElement ecfieldElement6 = ecfieldElement5.Multiply(ecfieldElement);
				ECFieldElement ecfieldElement7 = ecfieldElement6.Invert();
				ECFieldElement ecfieldElement8 = ecfieldElement5.Multiply(ecfieldElement7).Multiply(ecfieldElement3);
				ECFieldElement ecfieldElement9 = ecfieldElement2.Square().Multiply(ecfieldElement7).Subtract(ecfieldElement8);
				ECFieldElement ecfieldElement10 = ecfieldElement9.Subtract(ecfieldElement8).Multiply(ecfieldElement8.Add(ecfieldElement9)).Add(rawXCoord);
				ECFieldElement ecfieldElement11 = rawXCoord.Subtract(ecfieldElement10).Multiply(ecfieldElement9).Subtract(rawYCoord);
				return new FpPoint(this.Curve, ecfieldElement10, ecfieldElement11, base.IsCompressed);
			}
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000D15F4 File Offset: 0x000D05F4
		public override ECPoint TimesPow2(int e)
		{
			if (e < 0)
			{
				throw new ArgumentException("cannot be negative", "e");
			}
			if (e == 0 || base.IsInfinity)
			{
				return this;
			}
			if (e == 1)
			{
				return this.Twice();
			}
			ECCurve curve = this.Curve;
			ECFieldElement ecfieldElement = base.RawYCoord;
			if (ecfieldElement.IsZero)
			{
				return curve.Infinity;
			}
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement ecfieldElement2 = curve.A;
			ECFieldElement ecfieldElement3 = base.RawXCoord;
			ECFieldElement ecfieldElement4 = ((base.RawZCoords.Length < 1) ? curve.FromBigInteger(BigInteger.One) : base.RawZCoords[0]);
			if (!ecfieldElement4.IsOne)
			{
				switch (coordinateSystem)
				{
				case 1:
				{
					ECFieldElement ecfieldElement5 = ecfieldElement4.Square();
					ecfieldElement3 = ecfieldElement3.Multiply(ecfieldElement4);
					ecfieldElement = ecfieldElement.Multiply(ecfieldElement5);
					ecfieldElement2 = this.CalculateJacobianModifiedW(ecfieldElement4, ecfieldElement5);
					break;
				}
				case 2:
					ecfieldElement2 = this.CalculateJacobianModifiedW(ecfieldElement4, null);
					break;
				case 4:
					ecfieldElement2 = this.GetJacobianModifiedW();
					break;
				}
			}
			for (int i = 0; i < e; i++)
			{
				if (ecfieldElement.IsZero)
				{
					return curve.Infinity;
				}
				ECFieldElement ecfieldElement6 = ecfieldElement3.Square();
				ECFieldElement ecfieldElement7 = this.Three(ecfieldElement6);
				ECFieldElement ecfieldElement8 = this.Two(ecfieldElement);
				ECFieldElement ecfieldElement9 = ecfieldElement8.Multiply(ecfieldElement);
				ECFieldElement ecfieldElement10 = this.Two(ecfieldElement3.Multiply(ecfieldElement9));
				ECFieldElement ecfieldElement11 = ecfieldElement9.Square();
				ECFieldElement ecfieldElement12 = this.Two(ecfieldElement11);
				if (!ecfieldElement2.IsZero)
				{
					ecfieldElement7 = ecfieldElement7.Add(ecfieldElement2);
					ecfieldElement2 = this.Two(ecfieldElement12.Multiply(ecfieldElement2));
				}
				ecfieldElement3 = ecfieldElement7.Square().Subtract(this.Two(ecfieldElement10));
				ecfieldElement = ecfieldElement7.Multiply(ecfieldElement10.Subtract(ecfieldElement3)).Subtract(ecfieldElement12);
				ecfieldElement4 = (ecfieldElement4.IsOne ? ecfieldElement8 : ecfieldElement8.Multiply(ecfieldElement4));
			}
			switch (coordinateSystem)
			{
			case 0:
			{
				ECFieldElement ecfieldElement13 = ecfieldElement4.Invert();
				ECFieldElement ecfieldElement14 = ecfieldElement13.Square();
				ECFieldElement ecfieldElement15 = ecfieldElement14.Multiply(ecfieldElement13);
				return new FpPoint(curve, ecfieldElement3.Multiply(ecfieldElement14), ecfieldElement.Multiply(ecfieldElement15), base.IsCompressed);
			}
			case 1:
				ecfieldElement3 = ecfieldElement3.Multiply(ecfieldElement4);
				ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement4.Square());
				return new FpPoint(curve, ecfieldElement3, ecfieldElement, new ECFieldElement[] { ecfieldElement4 }, base.IsCompressed);
			case 2:
				return new FpPoint(curve, ecfieldElement3, ecfieldElement, new ECFieldElement[] { ecfieldElement4 }, base.IsCompressed);
			case 4:
				return new FpPoint(curve, ecfieldElement3, ecfieldElement, new ECFieldElement[] { ecfieldElement4, ecfieldElement2 }, base.IsCompressed);
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x000D18A4 File Offset: 0x000D08A4
		protected virtual ECFieldElement Two(ECFieldElement x)
		{
			return x.Add(x);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x000D18B8 File Offset: 0x000D08B8
		protected virtual ECFieldElement Three(ECFieldElement x)
		{
			return this.Two(x).Add(x);
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x000D18D4 File Offset: 0x000D08D4
		protected virtual ECFieldElement Four(ECFieldElement x)
		{
			return this.Two(this.Two(x));
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000D18F0 File Offset: 0x000D08F0
		protected virtual ECFieldElement Eight(ECFieldElement x)
		{
			return this.Four(this.Two(x));
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x000D190C File Offset: 0x000D090C
		protected virtual ECFieldElement DoubleProductFromSquares(ECFieldElement a, ECFieldElement b, ECFieldElement aSquared, ECFieldElement bSquared)
		{
			return a.Add(b).Square().Subtract(aSquared)
				.Subtract(bSquared);
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000D1934 File Offset: 0x000D0934
		public override ECPoint Negate()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			if (coordinateSystem != 0)
			{
				return new FpPoint(curve, base.RawXCoord, base.RawYCoord.Negate(), base.RawZCoords, base.IsCompressed);
			}
			return new FpPoint(curve, base.RawXCoord, base.RawYCoord.Negate(), base.IsCompressed);
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000D19A0 File Offset: 0x000D09A0
		protected virtual ECFieldElement CalculateJacobianModifiedW(ECFieldElement Z, ECFieldElement ZSquared)
		{
			ECFieldElement a = this.Curve.A;
			if (a.IsZero || Z.IsOne)
			{
				return a;
			}
			if (ZSquared == null)
			{
				ZSquared = Z.Square();
			}
			ECFieldElement ecfieldElement = ZSquared.Square();
			ECFieldElement ecfieldElement2 = a.Negate();
			if (ecfieldElement2.BitLength < a.BitLength)
			{
				ecfieldElement = ecfieldElement.Multiply(ecfieldElement2).Negate();
			}
			else
			{
				ecfieldElement = ecfieldElement.Multiply(a);
			}
			return ecfieldElement;
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000D1A0C File Offset: 0x000D0A0C
		protected virtual ECFieldElement GetJacobianModifiedW()
		{
			ECFieldElement[] rawZCoords = base.RawZCoords;
			ECFieldElement ecfieldElement = rawZCoords[1];
			if (ecfieldElement == null)
			{
				ecfieldElement = (rawZCoords[1] = this.CalculateJacobianModifiedW(rawZCoords[0], null));
			}
			return ecfieldElement;
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000D1A38 File Offset: 0x000D0A38
		protected virtual FpPoint TwiceJacobianModified(bool calculateW)
		{
			ECFieldElement rawXCoord = base.RawXCoord;
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = base.RawZCoords[0];
			ECFieldElement jacobianModifiedW = this.GetJacobianModifiedW();
			ECFieldElement ecfieldElement2 = rawXCoord.Square();
			ECFieldElement ecfieldElement3 = this.Three(ecfieldElement2).Add(jacobianModifiedW);
			ECFieldElement ecfieldElement4 = this.Two(rawYCoord);
			ECFieldElement ecfieldElement5 = ecfieldElement4.Multiply(rawYCoord);
			ECFieldElement ecfieldElement6 = this.Two(rawXCoord.Multiply(ecfieldElement5));
			ECFieldElement ecfieldElement7 = ecfieldElement3.Square().Subtract(this.Two(ecfieldElement6));
			ECFieldElement ecfieldElement8 = ecfieldElement5.Square();
			ECFieldElement ecfieldElement9 = this.Two(ecfieldElement8);
			ECFieldElement ecfieldElement10 = ecfieldElement3.Multiply(ecfieldElement6.Subtract(ecfieldElement7)).Subtract(ecfieldElement9);
			ECFieldElement ecfieldElement11 = (calculateW ? this.Two(ecfieldElement9.Multiply(jacobianModifiedW)) : null);
			ECFieldElement ecfieldElement12 = (ecfieldElement.IsOne ? ecfieldElement4 : ecfieldElement4.Multiply(ecfieldElement));
			return new FpPoint(this.Curve, ecfieldElement7, ecfieldElement10, new ECFieldElement[] { ecfieldElement12, ecfieldElement11 }, base.IsCompressed);
		}
	}
}
