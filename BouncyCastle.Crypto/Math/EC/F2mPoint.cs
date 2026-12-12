using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x02000550 RID: 1360
	public class F2mPoint : AbstractF2mPoint
	{
		// Token: 0x0600293D RID: 10557 RVA: 0x000D1B38 File Offset: 0x000D0B38
		public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y)
			: this(curve, x, y, false)
		{
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x000D1B50 File Offset: 0x000D0B50
		public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
			if (x != null)
			{
				F2mFieldElement.CheckFieldElements(x, y);
				if (curve != null)
				{
					F2mFieldElement.CheckFieldElements(x, curve.A);
				}
			}
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000D1B98 File Offset: 0x000D0B98
		internal F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000D1BB4 File Offset: 0x000D0BB4
		[Obsolete("Use ECCurve.Infinity property")]
		public F2mPoint(ECCurve curve)
			: this(curve, null, null)
		{
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000D1BCC File Offset: 0x000D0BCC
		protected override ECPoint Detach()
		{
			return new F2mPoint(null, this.AffineXCoord, this.AffineYCoord);
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06002942 RID: 10562 RVA: 0x000D1BEC File Offset: 0x000D0BEC
		public override ECFieldElement YCoord
		{
			get
			{
				int curveCoordinateSystem = this.CurveCoordinateSystem;
				switch (curveCoordinateSystem)
				{
				case 5:
				case 6:
				{
					ECFieldElement rawXCoord = base.RawXCoord;
					ECFieldElement rawYCoord = base.RawYCoord;
					if (base.IsInfinity || rawXCoord.IsZero)
					{
						return rawYCoord;
					}
					ECFieldElement ecfieldElement = rawYCoord.Add(rawXCoord).Multiply(rawXCoord);
					if (6 == curveCoordinateSystem)
					{
						ECFieldElement ecfieldElement2 = base.RawZCoords[0];
						if (!ecfieldElement2.IsOne)
						{
							ecfieldElement = ecfieldElement.Divide(ecfieldElement2);
						}
					}
					return ecfieldElement;
				}
				default:
					return base.RawYCoord;
				}
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x000D1C6C File Offset: 0x000D0C6C
		protected internal override bool CompressionYTilde
		{
			get
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				if (rawXCoord.IsZero)
				{
					return false;
				}
				ECFieldElement rawYCoord = base.RawYCoord;
				switch (this.CurveCoordinateSystem)
				{
				case 5:
				case 6:
					return rawYCoord.TestBitZero() != rawXCoord.TestBitZero();
				default:
					return rawYCoord.Divide(rawXCoord).TestBitZero();
				}
			}
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000D1CC8 File Offset: 0x000D0CC8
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
			ECCurve curve = this.Curve;
			int coordinateSystem = curve.CoordinateSystem;
			ECFieldElement ecfieldElement = base.RawXCoord;
			ECFieldElement rawXCoord = b.RawXCoord;
			int num = coordinateSystem;
			switch (num)
			{
			case 0:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement rawYCoord2 = b.RawYCoord;
				ECFieldElement ecfieldElement2 = ecfieldElement.Add(rawXCoord);
				ECFieldElement ecfieldElement3 = rawYCoord.Add(rawYCoord2);
				if (!ecfieldElement2.IsZero)
				{
					ECFieldElement ecfieldElement4 = ecfieldElement3.Divide(ecfieldElement2);
					ECFieldElement ecfieldElement5 = ecfieldElement4.Square().Add(ecfieldElement4).Add(ecfieldElement2)
						.Add(curve.A);
					ECFieldElement ecfieldElement6 = ecfieldElement4.Multiply(ecfieldElement.Add(ecfieldElement5)).Add(ecfieldElement5).Add(rawYCoord);
					return new F2mPoint(curve, ecfieldElement5, ecfieldElement6, base.IsCompressed);
				}
				if (ecfieldElement3.IsZero)
				{
					return this.Twice();
				}
				return curve.Infinity;
			}
			case 1:
			{
				ECFieldElement rawYCoord3 = base.RawYCoord;
				ECFieldElement ecfieldElement7 = base.RawZCoords[0];
				ECFieldElement rawYCoord4 = b.RawYCoord;
				ECFieldElement ecfieldElement8 = b.RawZCoords[0];
				bool isOne = ecfieldElement7.IsOne;
				ECFieldElement ecfieldElement9 = rawYCoord4;
				ECFieldElement ecfieldElement10 = rawXCoord;
				if (!isOne)
				{
					ecfieldElement9 = ecfieldElement9.Multiply(ecfieldElement7);
					ecfieldElement10 = ecfieldElement10.Multiply(ecfieldElement7);
				}
				bool isOne2 = ecfieldElement8.IsOne;
				ECFieldElement ecfieldElement11 = rawYCoord3;
				ECFieldElement ecfieldElement12 = ecfieldElement;
				if (!isOne2)
				{
					ecfieldElement11 = ecfieldElement11.Multiply(ecfieldElement8);
					ecfieldElement12 = ecfieldElement12.Multiply(ecfieldElement8);
				}
				ECFieldElement ecfieldElement13 = ecfieldElement9.Add(ecfieldElement11);
				ECFieldElement ecfieldElement14 = ecfieldElement10.Add(ecfieldElement12);
				if (!ecfieldElement14.IsZero)
				{
					ECFieldElement ecfieldElement15 = ecfieldElement14.Square();
					ECFieldElement ecfieldElement16 = ecfieldElement15.Multiply(ecfieldElement14);
					ECFieldElement ecfieldElement17 = (isOne ? ecfieldElement8 : (isOne2 ? ecfieldElement7 : ecfieldElement7.Multiply(ecfieldElement8)));
					ECFieldElement ecfieldElement18 = ecfieldElement13.Add(ecfieldElement14);
					ECFieldElement ecfieldElement19 = ecfieldElement18.MultiplyPlusProduct(ecfieldElement13, ecfieldElement15, curve.A).Multiply(ecfieldElement17).Add(ecfieldElement16);
					ECFieldElement ecfieldElement20 = ecfieldElement14.Multiply(ecfieldElement19);
					ECFieldElement ecfieldElement21 = (isOne2 ? ecfieldElement15 : ecfieldElement15.Multiply(ecfieldElement8));
					ECFieldElement ecfieldElement22 = ecfieldElement13.MultiplyPlusProduct(ecfieldElement, ecfieldElement14, rawYCoord3).MultiplyPlusProduct(ecfieldElement21, ecfieldElement18, ecfieldElement19);
					ECFieldElement ecfieldElement23 = ecfieldElement16.Multiply(ecfieldElement17);
					return new F2mPoint(curve, ecfieldElement20, ecfieldElement22, new ECFieldElement[] { ecfieldElement23 }, base.IsCompressed);
				}
				if (ecfieldElement13.IsZero)
				{
					return this.Twice();
				}
				return curve.Infinity;
			}
			default:
				if (num != 6)
				{
					throw new InvalidOperationException("unsupported coordinate system");
				}
				if (ecfieldElement.IsZero)
				{
					if (rawXCoord.IsZero)
					{
						return curve.Infinity;
					}
					return b.Add(this);
				}
				else
				{
					ECFieldElement rawYCoord5 = base.RawYCoord;
					ECFieldElement ecfieldElement24 = base.RawZCoords[0];
					ECFieldElement rawYCoord6 = b.RawYCoord;
					ECFieldElement ecfieldElement25 = b.RawZCoords[0];
					bool isOne3 = ecfieldElement24.IsOne;
					ECFieldElement ecfieldElement26 = rawXCoord;
					ECFieldElement ecfieldElement27 = rawYCoord6;
					if (!isOne3)
					{
						ecfieldElement26 = ecfieldElement26.Multiply(ecfieldElement24);
						ecfieldElement27 = ecfieldElement27.Multiply(ecfieldElement24);
					}
					bool isOne4 = ecfieldElement25.IsOne;
					ECFieldElement ecfieldElement28 = ecfieldElement;
					ECFieldElement ecfieldElement29 = rawYCoord5;
					if (!isOne4)
					{
						ecfieldElement28 = ecfieldElement28.Multiply(ecfieldElement25);
						ecfieldElement29 = ecfieldElement29.Multiply(ecfieldElement25);
					}
					ECFieldElement ecfieldElement30 = ecfieldElement29.Add(ecfieldElement27);
					ECFieldElement ecfieldElement31 = ecfieldElement28.Add(ecfieldElement26);
					if (!ecfieldElement31.IsZero)
					{
						ECFieldElement ecfieldElement34;
						ECFieldElement ecfieldElement36;
						ECFieldElement ecfieldElement37;
						if (rawXCoord.IsZero)
						{
							ECPoint ecpoint = this.Normalize();
							ecfieldElement = ecpoint.RawXCoord;
							ECFieldElement ycoord = ecpoint.YCoord;
							ECFieldElement ecfieldElement32 = rawYCoord6;
							ECFieldElement ecfieldElement33 = ycoord.Add(ecfieldElement32).Divide(ecfieldElement);
							ecfieldElement34 = ecfieldElement33.Square().Add(ecfieldElement33).Add(ecfieldElement)
								.Add(curve.A);
							if (ecfieldElement34.IsZero)
							{
								return new F2mPoint(curve, ecfieldElement34, curve.B.Sqrt(), base.IsCompressed);
							}
							ECFieldElement ecfieldElement35 = ecfieldElement33.Multiply(ecfieldElement.Add(ecfieldElement34)).Add(ecfieldElement34).Add(ycoord);
							ecfieldElement36 = ecfieldElement35.Divide(ecfieldElement34).Add(ecfieldElement34);
							ecfieldElement37 = curve.FromBigInteger(BigInteger.One);
						}
						else
						{
							ecfieldElement31 = ecfieldElement31.Square();
							ECFieldElement ecfieldElement38 = ecfieldElement30.Multiply(ecfieldElement28);
							ECFieldElement ecfieldElement39 = ecfieldElement30.Multiply(ecfieldElement26);
							ecfieldElement34 = ecfieldElement38.Multiply(ecfieldElement39);
							if (ecfieldElement34.IsZero)
							{
								return new F2mPoint(curve, ecfieldElement34, curve.B.Sqrt(), base.IsCompressed);
							}
							ECFieldElement ecfieldElement40 = ecfieldElement30.Multiply(ecfieldElement31);
							if (!isOne4)
							{
								ecfieldElement40 = ecfieldElement40.Multiply(ecfieldElement25);
							}
							ecfieldElement36 = ecfieldElement39.Add(ecfieldElement31).SquarePlusProduct(ecfieldElement40, rawYCoord5.Add(ecfieldElement24));
							ecfieldElement37 = ecfieldElement40;
							if (!isOne3)
							{
								ecfieldElement37 = ecfieldElement37.Multiply(ecfieldElement24);
							}
						}
						return new F2mPoint(curve, ecfieldElement34, ecfieldElement36, new ECFieldElement[] { ecfieldElement37 }, base.IsCompressed);
					}
					if (ecfieldElement30.IsZero)
					{
						return this.Twice();
					}
					return curve.Infinity;
				}
				break;
			}
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000D2180 File Offset: 0x000D1180
		public override ECPoint Twice()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			ECFieldElement rawXCoord = base.RawXCoord;
			if (rawXCoord.IsZero)
			{
				return curve.Infinity;
			}
			int coordinateSystem = curve.CoordinateSystem;
			int num = coordinateSystem;
			switch (num)
			{
			case 0:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement ecfieldElement = rawYCoord.Divide(rawXCoord).Add(rawXCoord);
				ECFieldElement ecfieldElement2 = ecfieldElement.Square().Add(ecfieldElement).Add(curve.A);
				ECFieldElement ecfieldElement3 = rawXCoord.SquarePlusProduct(ecfieldElement2, ecfieldElement.AddOne());
				return new F2mPoint(curve, ecfieldElement2, ecfieldElement3, base.IsCompressed);
			}
			case 1:
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement4 = base.RawZCoords[0];
				bool isOne = ecfieldElement4.IsOne;
				ECFieldElement ecfieldElement5 = (isOne ? rawXCoord : rawXCoord.Multiply(ecfieldElement4));
				ECFieldElement ecfieldElement6 = (isOne ? rawYCoord2 : rawYCoord2.Multiply(ecfieldElement4));
				ECFieldElement ecfieldElement7 = rawXCoord.Square();
				ECFieldElement ecfieldElement8 = ecfieldElement7.Add(ecfieldElement6);
				ECFieldElement ecfieldElement9 = ecfieldElement5;
				ECFieldElement ecfieldElement10 = ecfieldElement9.Square();
				ECFieldElement ecfieldElement11 = ecfieldElement8.Add(ecfieldElement9);
				ECFieldElement ecfieldElement12 = ecfieldElement11.MultiplyPlusProduct(ecfieldElement8, ecfieldElement10, curve.A);
				ECFieldElement ecfieldElement13 = ecfieldElement9.Multiply(ecfieldElement12);
				ECFieldElement ecfieldElement14 = ecfieldElement7.Square().MultiplyPlusProduct(ecfieldElement9, ecfieldElement12, ecfieldElement11);
				ECFieldElement ecfieldElement15 = ecfieldElement9.Multiply(ecfieldElement10);
				return new F2mPoint(curve, ecfieldElement13, ecfieldElement14, new ECFieldElement[] { ecfieldElement15 }, base.IsCompressed);
			}
			default:
			{
				if (num != 6)
				{
					throw new InvalidOperationException("unsupported coordinate system");
				}
				ECFieldElement rawYCoord3 = base.RawYCoord;
				ECFieldElement ecfieldElement16 = base.RawZCoords[0];
				bool isOne2 = ecfieldElement16.IsOne;
				ECFieldElement ecfieldElement17 = (isOne2 ? rawYCoord3 : rawYCoord3.Multiply(ecfieldElement16));
				ECFieldElement ecfieldElement18 = (isOne2 ? ecfieldElement16 : ecfieldElement16.Square());
				ECFieldElement a = curve.A;
				ECFieldElement ecfieldElement19 = (isOne2 ? a : a.Multiply(ecfieldElement18));
				ECFieldElement ecfieldElement20 = rawYCoord3.Square().Add(ecfieldElement17).Add(ecfieldElement19);
				if (ecfieldElement20.IsZero)
				{
					return new F2mPoint(curve, ecfieldElement20, curve.B.Sqrt(), base.IsCompressed);
				}
				ECFieldElement ecfieldElement21 = ecfieldElement20.Square();
				ECFieldElement ecfieldElement22 = (isOne2 ? ecfieldElement20 : ecfieldElement20.Multiply(ecfieldElement18));
				ECFieldElement b = curve.B;
				ECFieldElement ecfieldElement25;
				if (b.BitLength < curve.FieldSize >> 1)
				{
					ECFieldElement ecfieldElement23 = rawYCoord3.Add(rawXCoord).Square();
					ECFieldElement ecfieldElement24;
					if (b.IsOne)
					{
						ecfieldElement24 = ecfieldElement19.Add(ecfieldElement18).Square();
					}
					else
					{
						ecfieldElement24 = ecfieldElement19.SquarePlusProduct(b, ecfieldElement18.Square());
					}
					ecfieldElement25 = ecfieldElement23.Add(ecfieldElement20).Add(ecfieldElement18).Multiply(ecfieldElement23)
						.Add(ecfieldElement24)
						.Add(ecfieldElement21);
					if (a.IsZero)
					{
						ecfieldElement25 = ecfieldElement25.Add(ecfieldElement22);
					}
					else if (!a.IsOne)
					{
						ecfieldElement25 = ecfieldElement25.Add(a.AddOne().Multiply(ecfieldElement22));
					}
				}
				else
				{
					ECFieldElement ecfieldElement26 = (isOne2 ? rawXCoord : rawXCoord.Multiply(ecfieldElement16));
					ecfieldElement25 = ecfieldElement26.SquarePlusProduct(ecfieldElement20, ecfieldElement17).Add(ecfieldElement21).Add(ecfieldElement22);
				}
				return new F2mPoint(curve, ecfieldElement21, ecfieldElement25, new ECFieldElement[] { ecfieldElement22 }, base.IsCompressed);
			}
			}
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000D24B4 File Offset: 0x000D14B4
		public override ECPoint TwicePlus(ECPoint b)
		{
			if (base.IsInfinity)
			{
				return b;
			}
			if (b.IsInfinity)
			{
				return this.Twice();
			}
			ECCurve curve = this.Curve;
			ECFieldElement rawXCoord = base.RawXCoord;
			if (rawXCoord.IsZero)
			{
				return b;
			}
			int coordinateSystem = curve.CoordinateSystem;
			int num = coordinateSystem;
			if (num != 6)
			{
				return this.Twice().Add(b);
			}
			ECFieldElement rawXCoord2 = b.RawXCoord;
			ECFieldElement ecfieldElement = b.RawZCoords[0];
			if (rawXCoord2.IsZero || !ecfieldElement.IsOne)
			{
				return this.Twice().Add(b);
			}
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement2 = base.RawZCoords[0];
			ECFieldElement rawYCoord2 = b.RawYCoord;
			ECFieldElement ecfieldElement3 = rawXCoord.Square();
			ECFieldElement ecfieldElement4 = rawYCoord.Square();
			ECFieldElement ecfieldElement5 = ecfieldElement2.Square();
			ECFieldElement ecfieldElement6 = rawYCoord.Multiply(ecfieldElement2);
			ECFieldElement ecfieldElement7 = curve.A.Multiply(ecfieldElement5).Add(ecfieldElement4).Add(ecfieldElement6);
			ECFieldElement ecfieldElement8 = rawYCoord2.AddOne();
			ECFieldElement ecfieldElement9 = curve.A.Add(ecfieldElement8).Multiply(ecfieldElement5).Add(ecfieldElement4)
				.MultiplyPlusProduct(ecfieldElement7, ecfieldElement3, ecfieldElement5);
			ECFieldElement ecfieldElement10 = rawXCoord2.Multiply(ecfieldElement5);
			ECFieldElement ecfieldElement11 = ecfieldElement10.Add(ecfieldElement7).Square();
			if (ecfieldElement11.IsZero)
			{
				if (ecfieldElement9.IsZero)
				{
					return b.Twice();
				}
				return curve.Infinity;
			}
			else
			{
				if (ecfieldElement9.IsZero)
				{
					return new F2mPoint(curve, ecfieldElement9, curve.B.Sqrt(), base.IsCompressed);
				}
				ECFieldElement ecfieldElement12 = ecfieldElement9.Square().Multiply(ecfieldElement10);
				ECFieldElement ecfieldElement13 = ecfieldElement9.Multiply(ecfieldElement11).Multiply(ecfieldElement5);
				ECFieldElement ecfieldElement14 = ecfieldElement9.Add(ecfieldElement11).Square().MultiplyPlusProduct(ecfieldElement7, ecfieldElement8, ecfieldElement13);
				return new F2mPoint(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement13 }, base.IsCompressed);
			}
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000D2688 File Offset: 0x000D1688
		public override ECPoint Negate()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECFieldElement rawXCoord = base.RawXCoord;
			if (rawXCoord.IsZero)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			switch (curve.CoordinateSystem)
			{
			case 0:
			{
				ECFieldElement rawYCoord = base.RawYCoord;
				return new F2mPoint(curve, rawXCoord, rawYCoord.Add(rawXCoord), base.IsCompressed);
			}
			case 1:
			{
				ECFieldElement rawYCoord2 = base.RawYCoord;
				ECFieldElement ecfieldElement = base.RawZCoords[0];
				return new F2mPoint(curve, rawXCoord, rawYCoord2.Add(rawXCoord), new ECFieldElement[] { ecfieldElement }, base.IsCompressed);
			}
			case 5:
			{
				ECFieldElement rawYCoord3 = base.RawYCoord;
				return new F2mPoint(curve, rawXCoord, rawYCoord3.AddOne(), base.IsCompressed);
			}
			case 6:
			{
				ECFieldElement rawYCoord4 = base.RawYCoord;
				ECFieldElement ecfieldElement2 = base.RawZCoords[0];
				return new F2mPoint(curve, rawXCoord, rawYCoord4.Add(ecfieldElement2), new ECFieldElement[] { ecfieldElement2 }, base.IsCompressed);
			}
			}
			throw new InvalidOperationException("unsupported coordinate system");
		}
	}
}
