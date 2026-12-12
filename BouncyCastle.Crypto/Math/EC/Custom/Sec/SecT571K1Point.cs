using System;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200052F RID: 1327
	internal class SecT571K1Point : AbstractF2mPoint
	{
		// Token: 0x06002837 RID: 10295 RVA: 0x000CC024 File Offset: 0x000CB024
		public SecT571K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y)
			: this(curve, x, y, false)
		{
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x000CC03C File Offset: 0x000CB03C
		public SecT571K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x000CC06C File Offset: 0x000CB06C
		internal SecT571K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x000CC088 File Offset: 0x000CB088
		protected override ECPoint Detach()
		{
			return new SecT571K1Point(null, this.AffineXCoord, this.AffineYCoord);
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x0600283B RID: 10299 RVA: 0x000CC0A8 File Offset: 0x000CB0A8
		public override ECFieldElement YCoord
		{
			get
			{
				ECFieldElement rawXCoord = base.RawXCoord;
				ECFieldElement rawYCoord = base.RawYCoord;
				if (base.IsInfinity || rawXCoord.IsZero)
				{
					return rawYCoord;
				}
				ECFieldElement ecfieldElement = rawYCoord.Add(rawXCoord).Multiply(rawXCoord);
				ECFieldElement ecfieldElement2 = base.RawZCoords[0];
				if (!ecfieldElement2.IsOne)
				{
					ecfieldElement = ecfieldElement.Divide(ecfieldElement2);
				}
				return ecfieldElement;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x000CC100 File Offset: 0x000CB100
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
				return rawYCoord.TestBitZero() != rawXCoord.TestBitZero();
			}
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x000CC138 File Offset: 0x000CB138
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
			ECFieldElement ecfieldElement = base.RawXCoord;
			ECFieldElement rawXCoord = b.RawXCoord;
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
				ECFieldElement rawYCoord = base.RawYCoord;
				ECFieldElement ecfieldElement2 = base.RawZCoords[0];
				ECFieldElement rawYCoord2 = b.RawYCoord;
				ECFieldElement ecfieldElement3 = b.RawZCoords[0];
				bool isOne = ecfieldElement2.IsOne;
				ECFieldElement ecfieldElement4 = rawXCoord;
				ECFieldElement ecfieldElement5 = rawYCoord2;
				if (!isOne)
				{
					ecfieldElement4 = ecfieldElement4.Multiply(ecfieldElement2);
					ecfieldElement5 = ecfieldElement5.Multiply(ecfieldElement2);
				}
				bool isOne2 = ecfieldElement3.IsOne;
				ECFieldElement ecfieldElement6 = ecfieldElement;
				ECFieldElement ecfieldElement7 = rawYCoord;
				if (!isOne2)
				{
					ecfieldElement6 = ecfieldElement6.Multiply(ecfieldElement3);
					ecfieldElement7 = ecfieldElement7.Multiply(ecfieldElement3);
				}
				ECFieldElement ecfieldElement8 = ecfieldElement7.Add(ecfieldElement5);
				ECFieldElement ecfieldElement9 = ecfieldElement6.Add(ecfieldElement4);
				if (!ecfieldElement9.IsZero)
				{
					ECFieldElement ecfieldElement12;
					ECFieldElement ecfieldElement14;
					ECFieldElement ecfieldElement15;
					if (rawXCoord.IsZero)
					{
						ECPoint ecpoint = this.Normalize();
						ecfieldElement = ecpoint.XCoord;
						ECFieldElement ycoord = ecpoint.YCoord;
						ECFieldElement ecfieldElement10 = rawYCoord2;
						ECFieldElement ecfieldElement11 = ycoord.Add(ecfieldElement10).Divide(ecfieldElement);
						ecfieldElement12 = ecfieldElement11.Square().Add(ecfieldElement11).Add(ecfieldElement)
							.AddOne();
						if (ecfieldElement12.IsZero)
						{
							return new SecT571K1Point(curve, ecfieldElement12, curve.B, base.IsCompressed);
						}
						ECFieldElement ecfieldElement13 = ecfieldElement11.Multiply(ecfieldElement.Add(ecfieldElement12)).Add(ecfieldElement12).Add(ycoord);
						ecfieldElement14 = ecfieldElement13.Divide(ecfieldElement12).Add(ecfieldElement12);
						ecfieldElement15 = curve.FromBigInteger(BigInteger.One);
					}
					else
					{
						ecfieldElement9 = ecfieldElement9.Square();
						ECFieldElement ecfieldElement16 = ecfieldElement8.Multiply(ecfieldElement6);
						ECFieldElement ecfieldElement17 = ecfieldElement8.Multiply(ecfieldElement4);
						ecfieldElement12 = ecfieldElement16.Multiply(ecfieldElement17);
						if (ecfieldElement12.IsZero)
						{
							return new SecT571K1Point(curve, ecfieldElement12, curve.B, base.IsCompressed);
						}
						ECFieldElement ecfieldElement18 = ecfieldElement8.Multiply(ecfieldElement9);
						if (!isOne2)
						{
							ecfieldElement18 = ecfieldElement18.Multiply(ecfieldElement3);
						}
						ecfieldElement14 = ecfieldElement17.Add(ecfieldElement9).SquarePlusProduct(ecfieldElement18, rawYCoord.Add(ecfieldElement2));
						ecfieldElement15 = ecfieldElement18;
						if (!isOne)
						{
							ecfieldElement15 = ecfieldElement15.Multiply(ecfieldElement2);
						}
					}
					return new SecT571K1Point(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement15 }, base.IsCompressed);
				}
				if (ecfieldElement8.IsZero)
				{
					return this.Twice();
				}
				return curve.Infinity;
			}
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000CC3A0 File Offset: 0x000CB3A0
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
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = base.RawZCoords[0];
			bool isOne = ecfieldElement.IsOne;
			ECFieldElement ecfieldElement2 = (isOne ? ecfieldElement : ecfieldElement.Square());
			ECFieldElement ecfieldElement3;
			if (isOne)
			{
				ecfieldElement3 = rawYCoord.Square().Add(rawYCoord);
			}
			else
			{
				ecfieldElement3 = rawYCoord.Add(ecfieldElement).Multiply(rawYCoord);
			}
			if (ecfieldElement3.IsZero)
			{
				return new SecT571K1Point(curve, ecfieldElement3, curve.B, base.IsCompressed);
			}
			ECFieldElement ecfieldElement4 = ecfieldElement3.Square();
			ECFieldElement ecfieldElement5 = (isOne ? ecfieldElement3 : ecfieldElement3.Multiply(ecfieldElement2));
			ECFieldElement ecfieldElement6 = rawYCoord.Add(rawXCoord).Square();
			ECFieldElement ecfieldElement7 = (isOne ? ecfieldElement : ecfieldElement2.Square());
			ECFieldElement ecfieldElement8 = ecfieldElement6.Add(ecfieldElement3).Add(ecfieldElement2).Multiply(ecfieldElement6)
				.Add(ecfieldElement7)
				.Add(ecfieldElement4)
				.Add(ecfieldElement5);
			return new SecT571K1Point(curve, ecfieldElement4, ecfieldElement8, new ECFieldElement[] { ecfieldElement5 }, base.IsCompressed);
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x000CC4C4 File Offset: 0x000CB4C4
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
			ECFieldElement ecfieldElement7 = ecfieldElement4.Add(ecfieldElement6);
			ECFieldElement ecfieldElement8 = rawYCoord2.AddOne();
			ECFieldElement ecfieldElement9 = ecfieldElement8.Multiply(ecfieldElement5).Add(ecfieldElement4).MultiplyPlusProduct(ecfieldElement7, ecfieldElement3, ecfieldElement5);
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
					return new SecT571K1Point(curve, ecfieldElement9, curve.B, base.IsCompressed);
				}
				ECFieldElement ecfieldElement12 = ecfieldElement9.Square().Multiply(ecfieldElement10);
				ECFieldElement ecfieldElement13 = ecfieldElement9.Multiply(ecfieldElement11).Multiply(ecfieldElement5);
				ECFieldElement ecfieldElement14 = ecfieldElement9.Add(ecfieldElement11).Square().MultiplyPlusProduct(ecfieldElement7, ecfieldElement8, ecfieldElement13);
				return new SecT571K1Point(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement13 }, base.IsCompressed);
			}
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x000CC654 File Offset: 0x000CB654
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
			ECFieldElement rawYCoord = base.RawYCoord;
			ECFieldElement ecfieldElement = base.RawZCoords[0];
			return new SecT571K1Point(this.Curve, rawXCoord, rawYCoord.Add(ecfieldElement), new ECFieldElement[] { ecfieldElement }, base.IsCompressed);
		}
	}
}
