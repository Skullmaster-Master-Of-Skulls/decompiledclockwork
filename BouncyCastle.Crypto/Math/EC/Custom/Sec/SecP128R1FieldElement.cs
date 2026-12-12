using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004CE RID: 1230
	internal class SecP128R1FieldElement : ECFieldElement
	{
		// Token: 0x06002232 RID: 8754 RVA: 0x000B04BC File Offset: 0x000AF4BC
		public SecP128R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP128R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP128R1FieldElement", "x");
			}
			this.x = SecP128R1Field.FromBigInteger(x);
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x000B0508 File Offset: 0x000AF508
		public SecP128R1FieldElement()
		{
			this.x = Nat128.Create();
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000B0528 File Offset: 0x000AF528
		protected internal SecP128R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x000B0544 File Offset: 0x000AF544
		public override bool IsZero
		{
			get
			{
				return Nat128.IsZero(this.x);
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06002236 RID: 8758 RVA: 0x000B055C File Offset: 0x000AF55C
		public override bool IsOne
		{
			get
			{
				return Nat128.IsOne(this.x);
			}
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000B0574 File Offset: 0x000AF574
		public override bool TestBitZero()
		{
			return Nat128.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000B0590 File Offset: 0x000AF590
		public override BigInteger ToBigInteger()
		{
			return Nat128.ToBigInteger(this.x);
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x000B05A8 File Offset: 0x000AF5A8
		public override string FieldName
		{
			get
			{
				return "SecP128R1Field";
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x000B05BC File Offset: 0x000AF5BC
		public override int FieldSize
		{
			get
			{
				return SecP128R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000B05D4 File Offset: 0x000AF5D4
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat128.Create();
			SecP128R1Field.Add(this.x, ((SecP128R1FieldElement)b).x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x000B0604 File Offset: 0x000AF604
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat128.Create();
			SecP128R1Field.AddOne(this.x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000B062C File Offset: 0x000AF62C
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat128.Create();
			SecP128R1Field.Subtract(this.x, ((SecP128R1FieldElement)b).x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000B065C File Offset: 0x000AF65C
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat128.Create();
			SecP128R1Field.Multiply(this.x, ((SecP128R1FieldElement)b).x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x000B068C File Offset: 0x000AF68C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat128.Create();
			Mod.Invert(SecP128R1Field.P, ((SecP128R1FieldElement)b).x, array);
			SecP128R1Field.Multiply(array, this.x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000B06C8 File Offset: 0x000AF6C8
		public override ECFieldElement Negate()
		{
			uint[] array = Nat128.Create();
			SecP128R1Field.Negate(this.x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x000B06F0 File Offset: 0x000AF6F0
		public override ECFieldElement Square()
		{
			uint[] array = Nat128.Create();
			SecP128R1Field.Square(this.x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000B0718 File Offset: 0x000AF718
		public override ECFieldElement Invert()
		{
			uint[] array = Nat128.Create();
			Mod.Invert(SecP128R1Field.P, this.x, array);
			return new SecP128R1FieldElement(array);
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000B0744 File Offset: 0x000AF744
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat128.IsZero(array) || Nat128.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat128.Create();
			SecP128R1Field.Square(array, array2);
			SecP128R1Field.Multiply(array2, array, array2);
			uint[] array3 = Nat128.Create();
			SecP128R1Field.SquareN(array2, 2, array3);
			SecP128R1Field.Multiply(array3, array2, array3);
			uint[] array4 = Nat128.Create();
			SecP128R1Field.SquareN(array3, 4, array4);
			SecP128R1Field.Multiply(array4, array3, array4);
			uint[] array5 = array3;
			SecP128R1Field.SquareN(array4, 2, array5);
			SecP128R1Field.Multiply(array5, array2, array5);
			uint[] array6 = array2;
			SecP128R1Field.SquareN(array5, 10, array6);
			SecP128R1Field.Multiply(array6, array5, array6);
			uint[] array7 = array4;
			SecP128R1Field.SquareN(array6, 10, array7);
			SecP128R1Field.Multiply(array7, array5, array7);
			uint[] array8 = array5;
			SecP128R1Field.Square(array7, array8);
			SecP128R1Field.Multiply(array8, array, array8);
			uint[] array9 = array8;
			SecP128R1Field.SquareN(array9, 95, array9);
			uint[] array10 = array7;
			SecP128R1Field.Square(array9, array10);
			if (!Nat128.Eq(array, array10))
			{
				return null;
			}
			return new SecP128R1FieldElement(array9);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x000B083C File Offset: 0x000AF83C
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP128R1FieldElement);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x000B0858 File Offset: 0x000AF858
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP128R1FieldElement);
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x000B0874 File Offset: 0x000AF874
		public virtual bool Equals(SecP128R1FieldElement other)
		{
			return this == other || (other != null && Nat128.Eq(this.x, other.x));
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000B08A0 File Offset: 0x000AF8A0
		public override int GetHashCode()
		{
			return SecP128R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 4);
		}

		// Token: 0x040014D5 RID: 5333
		public static readonly BigInteger Q = SecP128R1Curve.q;

		// Token: 0x040014D6 RID: 5334
		protected internal readonly uint[] x;
	}
}
