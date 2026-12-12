using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D8 RID: 1240
	internal class SecP160R2FieldElement : ECFieldElement
	{
		// Token: 0x060022BB RID: 8891 RVA: 0x000B2C18 File Offset: 0x000B1C18
		public SecP160R2FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP160R2FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP160R2FieldElement", "x");
			}
			this.x = SecP160R2Field.FromBigInteger(x);
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x000B2C64 File Offset: 0x000B1C64
		public SecP160R2FieldElement()
		{
			this.x = Nat160.Create();
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x000B2C84 File Offset: 0x000B1C84
		protected internal SecP160R2FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x000B2CA0 File Offset: 0x000B1CA0
		public override bool IsZero
		{
			get
			{
				return Nat160.IsZero(this.x);
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x000B2CB8 File Offset: 0x000B1CB8
		public override bool IsOne
		{
			get
			{
				return Nat160.IsOne(this.x);
			}
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000B2CD0 File Offset: 0x000B1CD0
		public override bool TestBitZero()
		{
			return Nat160.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x000B2CEC File Offset: 0x000B1CEC
		public override BigInteger ToBigInteger()
		{
			return Nat160.ToBigInteger(this.x);
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060022C2 RID: 8898 RVA: 0x000B2D04 File Offset: 0x000B1D04
		public override string FieldName
		{
			get
			{
				return "SecP160R2Field";
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060022C3 RID: 8899 RVA: 0x000B2D18 File Offset: 0x000B1D18
		public override int FieldSize
		{
			get
			{
				return SecP160R2FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000B2D30 File Offset: 0x000B1D30
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			SecP160R2Field.Add(this.x, ((SecP160R2FieldElement)b).x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000B2D60 File Offset: 0x000B1D60
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat160.Create();
			SecP160R2Field.AddOne(this.x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000B2D88 File Offset: 0x000B1D88
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			SecP160R2Field.Subtract(this.x, ((SecP160R2FieldElement)b).x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000B2DB8 File Offset: 0x000B1DB8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			SecP160R2Field.Multiply(this.x, ((SecP160R2FieldElement)b).x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000B2DE8 File Offset: 0x000B1DE8
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat160.Create();
			Mod.Invert(SecP160R2Field.P, ((SecP160R2FieldElement)b).x, array);
			SecP160R2Field.Multiply(array, this.x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000B2E24 File Offset: 0x000B1E24
		public override ECFieldElement Negate()
		{
			uint[] array = Nat160.Create();
			SecP160R2Field.Negate(this.x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x000B2E4C File Offset: 0x000B1E4C
		public override ECFieldElement Square()
		{
			uint[] array = Nat160.Create();
			SecP160R2Field.Square(this.x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000B2E74 File Offset: 0x000B1E74
		public override ECFieldElement Invert()
		{
			uint[] array = Nat160.Create();
			Mod.Invert(SecP160R2Field.P, this.x, array);
			return new SecP160R2FieldElement(array);
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x000B2EA0 File Offset: 0x000B1EA0
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat160.IsZero(array) || Nat160.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat160.Create();
			SecP160R2Field.Square(array, array2);
			SecP160R2Field.Multiply(array2, array, array2);
			uint[] array3 = Nat160.Create();
			SecP160R2Field.Square(array2, array3);
			SecP160R2Field.Multiply(array3, array, array3);
			uint[] array4 = Nat160.Create();
			SecP160R2Field.Square(array3, array4);
			SecP160R2Field.Multiply(array4, array, array4);
			uint[] array5 = Nat160.Create();
			SecP160R2Field.SquareN(array4, 3, array5);
			SecP160R2Field.Multiply(array5, array3, array5);
			uint[] array6 = array4;
			SecP160R2Field.SquareN(array5, 7, array6);
			SecP160R2Field.Multiply(array6, array5, array6);
			uint[] array7 = array5;
			SecP160R2Field.SquareN(array6, 3, array7);
			SecP160R2Field.Multiply(array7, array3, array7);
			uint[] array8 = Nat160.Create();
			SecP160R2Field.SquareN(array7, 14, array8);
			SecP160R2Field.Multiply(array8, array6, array8);
			uint[] array9 = array6;
			SecP160R2Field.SquareN(array8, 31, array9);
			SecP160R2Field.Multiply(array9, array8, array9);
			uint[] array10 = array8;
			SecP160R2Field.SquareN(array9, 62, array10);
			SecP160R2Field.Multiply(array10, array9, array10);
			uint[] array11 = array9;
			SecP160R2Field.SquareN(array10, 3, array11);
			SecP160R2Field.Multiply(array11, array3, array11);
			uint[] array12 = array11;
			SecP160R2Field.SquareN(array12, 18, array12);
			SecP160R2Field.Multiply(array12, array7, array12);
			SecP160R2Field.SquareN(array12, 2, array12);
			SecP160R2Field.Multiply(array12, array, array12);
			SecP160R2Field.SquareN(array12, 3, array12);
			SecP160R2Field.Multiply(array12, array2, array12);
			SecP160R2Field.SquareN(array12, 6, array12);
			SecP160R2Field.Multiply(array12, array3, array12);
			SecP160R2Field.SquareN(array12, 2, array12);
			SecP160R2Field.Multiply(array12, array, array12);
			uint[] array13 = array2;
			SecP160R2Field.Square(array12, array13);
			if (!Nat160.Eq(array, array13))
			{
				return null;
			}
			return new SecP160R2FieldElement(array12);
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x000B3044 File Offset: 0x000B2044
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP160R2FieldElement);
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x000B3060 File Offset: 0x000B2060
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP160R2FieldElement);
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x000B307C File Offset: 0x000B207C
		public virtual bool Equals(SecP160R2FieldElement other)
		{
			return this == other || (other != null && Nat160.Eq(this.x, other.x));
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x000B30A8 File Offset: 0x000B20A8
		public override int GetHashCode()
		{
			return SecP160R2FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 5);
		}

		// Token: 0x040014EE RID: 5358
		public static readonly BigInteger Q = SecP160R2Curve.q;

		// Token: 0x040014EF RID: 5359
		protected internal readonly uint[] x;
	}
}
