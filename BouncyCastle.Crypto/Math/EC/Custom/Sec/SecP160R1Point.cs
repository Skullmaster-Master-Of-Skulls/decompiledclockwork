using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D5 RID: 1237
	internal class SecP160R1Point : AbstractFpPoint
	{
		// Token: 0x06002297 RID: 8855 RVA: 0x000B2060 File Offset: 0x000B1060
		public SecP160R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y)
			: this(curve, x, y, false)
		{
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x000B2078 File Offset: 0x000B1078
		public SecP160R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
			if (x == null != (y == null))
			{
				throw new ArgumentException("Exactly one of the field elements is null");
			}
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x000B20A8 File Offset: 0x000B10A8
		internal SecP160R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x000B20C4 File Offset: 0x000B10C4
		protected override ECPoint Detach()
		{
			return new SecP160R1Point(null, this.AffineXCoord, this.AffineYCoord);
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x000B20E4 File Offset: 0x000B10E4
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
			SecP160R1FieldElement secP160R1FieldElement = (SecP160R1FieldElement)base.RawXCoord;
			SecP160R1FieldElement secP160R1FieldElement2 = (SecP160R1FieldElement)base.RawYCoord;
			SecP160R1FieldElement secP160R1FieldElement3 = (SecP160R1FieldElement)b.RawXCoord;
			SecP160R1FieldElement secP160R1FieldElement4 = (SecP160R1FieldElement)b.RawYCoord;
			SecP160R1FieldElement secP160R1FieldElement5 = (SecP160R1FieldElement)base.RawZCoords[0];
			SecP160R1FieldElement secP160R1FieldElement6 = (SecP160R1FieldElement)b.RawZCoords[0];
			uint[] array = Nat160.CreateExt();
			uint[] array2 = Nat160.Create();
			uint[] array3 = Nat160.Create();
			uint[] array4 = Nat160.Create();
			bool isOne = secP160R1FieldElement5.IsOne;
			uint[] array5;
			uint[] array6;
			if (isOne)
			{
				array5 = secP160R1FieldElement3.x;
				array6 = secP160R1FieldElement4.x;
			}
			else
			{
				array6 = array3;
				SecP160R1Field.Square(secP160R1FieldElement5.x, array6);
				array5 = array2;
				SecP160R1Field.Multiply(array6, secP160R1FieldElement3.x, array5);
				SecP160R1Field.Multiply(array6, secP160R1FieldElement5.x, array6);
				SecP160R1Field.Multiply(array6, secP160R1FieldElement4.x, array6);
			}
			bool isOne2 = secP160R1FieldElement6.IsOne;
			uint[] array7;
			uint[] array8;
			if (isOne2)
			{
				array7 = secP160R1FieldElement.x;
				array8 = secP160R1FieldElement2.x;
			}
			else
			{
				array8 = array4;
				SecP160R1Field.Square(secP160R1FieldElement6.x, array8);
				array7 = array;
				SecP160R1Field.Multiply(array8, secP160R1FieldElement.x, array7);
				SecP160R1Field.Multiply(array8, secP160R1FieldElement6.x, array8);
				SecP160R1Field.Multiply(array8, secP160R1FieldElement2.x, array8);
			}
			uint[] array9 = Nat160.Create();
			SecP160R1Field.Subtract(array7, array5, array9);
			uint[] array10 = array2;
			SecP160R1Field.Subtract(array8, array6, array10);
			if (!Nat160.IsZero(array9))
			{
				uint[] array11 = array3;
				SecP160R1Field.Square(array9, array11);
				uint[] array12 = Nat160.Create();
				SecP160R1Field.Multiply(array11, array9, array12);
				uint[] array13 = array3;
				SecP160R1Field.Multiply(array11, array7, array13);
				SecP160R1Field.Negate(array12, array12);
				Nat160.Mul(array8, array12, array);
				uint num = Nat160.AddBothTo(array13, array13, array12);
				SecP160R1Field.Reduce32(num, array12);
				SecP160R1FieldElement secP160R1FieldElement7 = new SecP160R1FieldElement(array4);
				SecP160R1Field.Square(array10, secP160R1FieldElement7.x);
				SecP160R1Field.Subtract(secP160R1FieldElement7.x, array12, secP160R1FieldElement7.x);
				SecP160R1FieldElement secP160R1FieldElement8 = new SecP160R1FieldElement(array12);
				SecP160R1Field.Subtract(array13, secP160R1FieldElement7.x, secP160R1FieldElement8.x);
				SecP160R1Field.MultiplyAddToExt(secP160R1FieldElement8.x, array10, array);
				SecP160R1Field.Reduce(array, secP160R1FieldElement8.x);
				SecP160R1FieldElement secP160R1FieldElement9 = new SecP160R1FieldElement(array9);
				if (!isOne)
				{
					SecP160R1Field.Multiply(secP160R1FieldElement9.x, secP160R1FieldElement5.x, secP160R1FieldElement9.x);
				}
				if (!isOne2)
				{
					SecP160R1Field.Multiply(secP160R1FieldElement9.x, secP160R1FieldElement6.x, secP160R1FieldElement9.x);
				}
				ECFieldElement[] array14 = new ECFieldElement[] { secP160R1FieldElement9 };
				return new SecP160R1Point(curve, secP160R1FieldElement7, secP160R1FieldElement8, array14, base.IsCompressed);
			}
			if (Nat160.IsZero(array10))
			{
				return this.Twice();
			}
			return curve.Infinity;
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x000B23B4 File Offset: 0x000B13B4
		public override ECPoint Twice()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			ECCurve curve = this.Curve;
			SecP160R1FieldElement secP160R1FieldElement = (SecP160R1FieldElement)base.RawYCoord;
			if (secP160R1FieldElement.IsZero)
			{
				return curve.Infinity;
			}
			SecP160R1FieldElement secP160R1FieldElement2 = (SecP160R1FieldElement)base.RawXCoord;
			SecP160R1FieldElement secP160R1FieldElement3 = (SecP160R1FieldElement)base.RawZCoords[0];
			uint[] array = Nat160.Create();
			uint[] array2 = Nat160.Create();
			uint[] array3 = Nat160.Create();
			SecP160R1Field.Square(secP160R1FieldElement.x, array3);
			uint[] array4 = Nat160.Create();
			SecP160R1Field.Square(array3, array4);
			bool isOne = secP160R1FieldElement3.IsOne;
			uint[] array5 = secP160R1FieldElement3.x;
			if (!isOne)
			{
				array5 = array2;
				SecP160R1Field.Square(secP160R1FieldElement3.x, array5);
			}
			SecP160R1Field.Subtract(secP160R1FieldElement2.x, array5, array);
			uint[] array6 = array2;
			SecP160R1Field.Add(secP160R1FieldElement2.x, array5, array6);
			SecP160R1Field.Multiply(array6, array, array6);
			uint num = Nat160.AddBothTo(array6, array6, array6);
			SecP160R1Field.Reduce32(num, array6);
			uint[] array7 = array3;
			SecP160R1Field.Multiply(array3, secP160R1FieldElement2.x, array7);
			num = Nat.ShiftUpBits(5, array7, 2, 0U);
			SecP160R1Field.Reduce32(num, array7);
			num = Nat.ShiftUpBits(5, array4, 3, 0U, array);
			SecP160R1Field.Reduce32(num, array);
			SecP160R1FieldElement secP160R1FieldElement4 = new SecP160R1FieldElement(array4);
			SecP160R1Field.Square(array6, secP160R1FieldElement4.x);
			SecP160R1Field.Subtract(secP160R1FieldElement4.x, array7, secP160R1FieldElement4.x);
			SecP160R1Field.Subtract(secP160R1FieldElement4.x, array7, secP160R1FieldElement4.x);
			SecP160R1FieldElement secP160R1FieldElement5 = new SecP160R1FieldElement(array7);
			SecP160R1Field.Subtract(array7, secP160R1FieldElement4.x, secP160R1FieldElement5.x);
			SecP160R1Field.Multiply(secP160R1FieldElement5.x, array6, secP160R1FieldElement5.x);
			SecP160R1Field.Subtract(secP160R1FieldElement5.x, array, secP160R1FieldElement5.x);
			SecP160R1FieldElement secP160R1FieldElement6 = new SecP160R1FieldElement(array6);
			SecP160R1Field.Twice(secP160R1FieldElement.x, secP160R1FieldElement6.x);
			if (!isOne)
			{
				SecP160R1Field.Multiply(secP160R1FieldElement6.x, secP160R1FieldElement3.x, secP160R1FieldElement6.x);
			}
			return new SecP160R1Point(curve, secP160R1FieldElement4, secP160R1FieldElement5, new ECFieldElement[] { secP160R1FieldElement6 }, base.IsCompressed);
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x000B25C4 File Offset: 0x000B15C4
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
			return this.Twice().Add(b);
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x000B2614 File Offset: 0x000B1614
		public override ECPoint ThreeTimes()
		{
			if (base.IsInfinity || base.RawYCoord.IsZero)
			{
				return this;
			}
			return this.Twice().Add(this);
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x000B2644 File Offset: 0x000B1644
		public override ECPoint Negate()
		{
			if (base.IsInfinity)
			{
				return this;
			}
			return new SecP160R1Point(this.Curve, base.RawXCoord, base.RawYCoord.Negate(), base.RawZCoords, base.IsCompressed);
		}
	}
}
