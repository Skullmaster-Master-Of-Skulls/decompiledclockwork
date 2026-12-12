using System;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000531 RID: 1329
	internal class SecT571R1Point : AbstractF2mPoint
	{
		// Token: 0x06002850 RID: 10320 RVA: 0x000CC85C File Offset: 0x000CB85C
		public SecT571R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y)
			: this(curve, x, y, false)
		{
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x000CC874 File Offset: 0x000CB874
		public SecT571R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000CC8A4 File Offset: 0x000CB8A4
		internal SecT571R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000CC8C0 File Offset: 0x000CB8C0
		protected override ECPoint Detach()
		{
			return new SecT571R1Point(null, this.AffineXCoord, this.AffineYCoord);
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x000CC8E0 File Offset: 0x000CB8E0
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

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002855 RID: 10325 RVA: 0x000CC938 File Offset: 0x000CB938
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

		// Token: 0x06002856 RID: 10326 RVA: 0x000CC970 File Offset: 0x000CB970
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
							return new SecT571R1Point(curve, ecfieldElement12, SecT571R1Curve.SecT571R1_B_SQRT, base.IsCompressed);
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
							return new SecT571R1Point(curve, ecfieldElement12, SecT571R1Curve.SecT571R1_B_SQRT, base.IsCompressed);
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
					return new SecT571R1Point(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement15 }, base.IsCompressed);
				}
				if (ecfieldElement8.IsZero)
				{
					return this.Twice();
				}
				return curve.Infinity;
			}
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000CCBD4 File Offset: 0x000CBBD4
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
			ECFieldElement ecfieldElement4 = rawYCoord.Square().Add(ecfieldElement2).Add(ecfieldElement3);
			if (ecfieldElement4.IsZero)
			{
				return new SecT571R1Point(curve, ecfieldElement4, SecT571R1Curve.SecT571R1_B_SQRT, base.IsCompressed);
			}
			ECFieldElement ecfieldElement5 = ecfieldElement4.Square();
			ECFieldElement ecfieldElement6 = (isOne ? ecfieldElement4 : ecfieldElement4.Multiply(ecfieldElement3));
			ECFieldElement ecfieldElement7 = (isOne ? rawXCoord : rawXCoord.Multiply(ecfieldElement));
			ECFieldElement ecfieldElement8 = ecfieldElement7.SquarePlusProduct(ecfieldElement4, ecfieldElement2).Add(ecfieldElement5).Add(ecfieldElement6);
			return new SecT571R1Point(curve, ecfieldElement5, ecfieldElement8, new ECFieldElement[] { ecfieldElement6 }, base.IsCompressed);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000CCCDC File Offset: 0x000CBCDC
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
			ECFieldElement ecfieldElement7 = ecfieldElement5.Add(ecfieldElement4).Add(ecfieldElement6);
			ECFieldElement ecfieldElement8 = rawYCoord2.AddOne();
			ECFieldElement ecfieldElement9 = rawYCoord2.Multiply(ecfieldElement5).Add(ecfieldElement4).MultiplyPlusProduct(ecfieldElement7, ecfieldElement3, ecfieldElement5);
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
					return new SecT571R1Point(curve, ecfieldElement9, SecT571R1Curve.SecT571R1_B_SQRT, base.IsCompressed);
				}
				ECFieldElement ecfieldElement12 = ecfieldElement9.Square().Multiply(ecfieldElement10);
				ECFieldElement ecfieldElement13 = ecfieldElement9.Multiply(ecfieldElement11).Multiply(ecfieldElement5);
				ECFieldElement ecfieldElement14 = ecfieldElement9.Add(ecfieldElement11).Square().MultiplyPlusProduct(ecfieldElement7, ecfieldElement8, ecfieldElement13);
				return new SecT571R1Point(curve, ecfieldElement12, ecfieldElement14, new ECFieldElement[] { ecfieldElement13 }, base.IsCompressed);
			}
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000CCE74 File Offset: 0x000CBE74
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
			return new SecT571R1Point(this.Curve, rawXCoord, rawYCoord.Add(ecfieldElement), new ECFieldElement[] { ecfieldElement }, base.IsCompressed);
		}
	}
}
