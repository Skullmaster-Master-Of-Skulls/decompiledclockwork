using System;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000501 RID: 1281
	internal class SecT113R2Point : AbstractF2mPoint
	{
		// Token: 0x06002527 RID: 9511 RVA: 0x000BDE40 File Offset: 0x000BCE40
		public SecT113R2Point(ECCurve curve, ECFieldElement x, ECFieldElement y)
			: this(curve, x, y, false)
		{
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000BDE58 File Offset: 0x000BCE58
		public SecT113R2Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x000BDE88 File Offset: 0x000BCE88
		internal SecT113R2Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x000BDEA4 File Offset: 0x000BCEA4
		protected override ECPoint Detach()
		{
			return new SecT113R2Point(null, this.AffineXCoord, this.AffineYCoord);
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x000BDEC4 File Offset: 0x000BCEC4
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

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x000BDF1C File Offset: 0x000BCF1C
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

		// Token: 0x0600252D RID: 9517 RVA: 0x000BDF54 File Offset: 0x000BCF54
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
							.Add(curve.A);
						if (ecfieldElement12.IsZero)
						{
							return new SecT113R2Point(curve, ecfieldElement12, curve.B.Sqrt(), base.IsCompressed);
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
							return new SecT113R2Point(curve, ecfieldElement12, curve.B.Sqrt(), base.IsCompressed);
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
					return new SecT113R2Point(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement15 }, base.IsCompressed);
				}
				if (ecfieldElement8.IsZero)
				{
					return this.Twice();
				}
				return curve.Infinity;
			}
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x000BE1CC File Offset: 0x000BD1CC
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
			ECFieldElement ecfieldElement2 = (isOne ? rawYCoord : rawYCoord.Multiply(ecfieldElement));
			ECFieldElement ecfieldElement3 = (isOne ? ecfieldElement : ecfieldElement.Square());
			ECFieldElement a = curve.A;
			ECFieldElement ecfieldElement4 = (isOne ? a : a.Multiply(ecfieldElement3));
			ECFieldElement ecfieldElement5 = rawYCoord.Square().Add(ecfieldElement2).Add(ecfieldElement4);
			if (ecfieldElement5.IsZero)
			{
				return new SecT113R2Point(curve, ecfieldElement5, curve.B.Sqrt(), base.IsCompressed);
			}
			ECFieldElement ecfieldElement6 = ecfieldElement5.Square();
			ECFieldElement ecfieldElement7 = (isOne ? ecfieldElement5 : ecfieldElement5.Multiply(ecfieldElement3));
			ECFieldElement ecfieldElement8 = (isOne ? rawXCoord : rawXCoord.Multiply(ecfieldElement));
			ECFieldElement ecfieldElement9 = ecfieldElement8.SquarePlusProduct(ecfieldElement5, ecfieldElement2).Add(ecfieldElement6).Add(ecfieldElement7);
			return new SecT113R2Point(curve, ecfieldElement6, ecfieldElement9, new ECFieldElement[] { ecfieldElement7 }, base.IsCompressed);
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x000BE2F4 File Offset: 0x000BD2F4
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
					return new SecT113R2Point(curve, ecfieldElement9, curve.B.Sqrt(), base.IsCompressed);
				}
				ECFieldElement ecfieldElement12 = ecfieldElement9.Square().Multiply(ecfieldElement10);
				ECFieldElement ecfieldElement13 = ecfieldElement9.Multiply(ecfieldElement11).Multiply(ecfieldElement5);
				ECFieldElement ecfieldElement14 = ecfieldElement9.Add(ecfieldElement11).Square().MultiplyPlusProduct(ecfieldElement7, ecfieldElement8, ecfieldElement13);
				return new SecT113R2Point(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement13 }, base.IsCompressed);
			}
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x000BE4A8 File Offset: 0x000BD4A8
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
			return new SecT113R2Point(this.Curve, rawXCoord, rawYCoord.Add(ecfieldElement), new ECFieldElement[] { ecfieldElement }, base.IsCompressed);
		}
	}
}
