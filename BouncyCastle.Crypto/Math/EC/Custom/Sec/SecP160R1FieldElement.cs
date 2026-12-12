using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D4 RID: 1236
	internal class SecP160R1FieldElement : ECFieldElement
	{
		// Token: 0x06002280 RID: 8832 RVA: 0x000B1C28 File Offset: 0x000B0C28
		public SecP160R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP160R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP160R1FieldElement", "x");
			}
			this.x = SecP160R1Field.FromBigInteger(x);
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000B1C74 File Offset: 0x000B0C74
		public SecP160R1FieldElement()
		{
			this.x = Nat160.Create();
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000B1C94 File Offset: 0x000B0C94
		protected internal SecP160R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x000B1CB0 File Offset: 0x000B0CB0
		public override bool IsZero
		{
			get
			{
				return Nat160.IsZero(this.x);
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x000B1CC8 File Offset: 0x000B0CC8
		public override bool IsOne
		{
			get
			{
				return Nat160.IsOne(this.x);
			}
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000B1CE0 File Offset: 0x000B0CE0
		public override bool TestBitZero()
		{
			return Nat160.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000B1CFC File Offset: 0x000B0CFC
		public override BigInteger ToBigInteger()
		{
			return Nat160.ToBigInteger(this.x);
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x000B1D14 File Offset: 0x000B0D14
		public override string FieldName
		{
			get
			{
				return "SecP160R1Field";
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x000B1D28 File Offset: 0x000B0D28
		public override int FieldSize
		{
			get
			{
				return SecP160R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000B1D40 File Offset: 0x000B0D40
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			SecP160R1Field.Add(this.x, ((SecP160R1FieldElement)b).x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000B1D70 File Offset: 0x000B0D70
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat160.Create();
			SecP160R1Field.AddOne(this.x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000B1D98 File Offset: 0x000B0D98
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			SecP160R1Field.Subtract(this.x, ((SecP160R1FieldElement)b).x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x000B1DC8 File Offset: 0x000B0DC8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			SecP160R1Field.Multiply(this.x, ((SecP160R1FieldElement)b).x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x000B1DF8 File Offset: 0x000B0DF8
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			Mod.Invert(SecP160R1Field.P, ((SecP160R1FieldElement)b).x, array);
			SecP160R1Field.Multiply(array, this.x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x000B1E34 File Offset: 0x000B0E34
		public override ECFieldElement Negate()
		{
			uint[] array = Nat160.Create();
			SecP160R1Field.Negate(this.x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x000B1E5C File Offset: 0x000B0E5C
		public override ECFieldElement Square()
		{
			uint[] array = Nat160.Create();
			SecP160R1Field.Square(this.x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x000B1E84 File Offset: 0x000B0E84
		public override ECFieldElement Invert()
		{
			uint[] array = Nat160.Create();
			Mod.Invert(SecP160R1Field.P, this.x, array);
			return new SecP160R1FieldElement(array);
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x000B1EB0 File Offset: 0x000B0EB0
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat160.IsZero(array) || Nat160.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat160.Create();
			SecP160R1Field.Square(array, array2);
			SecP160R1Field.Multiply(array2, array, array2);
			uint[] array3 = Nat160.Create();
			SecP160R1Field.SquareN(array2, 2, array3);
			SecP160R1Field.Multiply(array3, array2, array3);
			uint[] array4 = array2;
			SecP160R1Field.SquareN(array3, 4, array4);
			SecP160R1Field.Multiply(array4, array3, array4);
			uint[] array5 = array3;
			SecP160R1Field.SquareN(array4, 8, array5);
			SecP160R1Field.Multiply(array5, array4, array5);
			uint[] array6 = array4;
			SecP160R1Field.SquareN(array5, 16, array6);
			SecP160R1Field.Multiply(array6, array5, array6);
			uint[] array7 = array5;
			SecP160R1Field.SquareN(array6, 32, array7);
			SecP160R1Field.Multiply(array7, array6, array7);
			uint[] array8 = array6;
			SecP160R1Field.SquareN(array7, 64, array8);
			SecP160R1Field.Multiply(array8, array7, array8);
			uint[] array9 = array7;
			SecP160R1Field.Square(array8, array9);
			SecP160R1Field.Multiply(array9, array, array9);
			uint[] array10 = array9;
			SecP160R1Field.SquareN(array10, 29, array10);
			uint[] array11 = array8;
			SecP160R1Field.Square(array10, array11);
			if (!Nat160.Eq(array, array11))
			{
				return null;
			}
			return new SecP160R1FieldElement(array10);
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x000B1FBC File Offset: 0x000B0FBC
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP160R1FieldElement);
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x000B1FD8 File Offset: 0x000B0FD8
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP160R1FieldElement);
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x000B1FF4 File Offset: 0x000B0FF4
		public virtual bool Equals(SecP160R1FieldElement other)
		{
			return this == other || (other != null && Nat160.Eq(this.x, other.x));
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x000B2020 File Offset: 0x000B1020
		public override int GetHashCode()
		{
			return SecP160R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 5);
		}

		// Token: 0x040014E3 RID: 5347
		public static readonly BigInteger Q = SecP160R1Curve.q;

		// Token: 0x040014E4 RID: 5348
		protected internal readonly uint[] x;
	}
}
