using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004E4 RID: 1252
	internal class SecP224K1FieldElement : ECFieldElement
	{
		// Token: 0x0600236E RID: 9070 RVA: 0x000B5E5C File Offset: 0x000B4E5C
		public SecP224K1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP224K1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP224K1FieldElement", "x");
			}
			this.x = SecP224K1Field.FromBigInteger(x);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000B5EA8 File Offset: 0x000B4EA8
		public SecP224K1FieldElement()
		{
			this.x = Nat224.Create();
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000B5EC8 File Offset: 0x000B4EC8
		protected internal SecP224K1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x000B5EE4 File Offset: 0x000B4EE4
		public override bool IsZero
		{
			get
			{
				return Nat224.IsZero(this.x);
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x000B5EFC File Offset: 0x000B4EFC
		public override bool IsOne
		{
			get
			{
				return Nat224.IsOne(this.x);
			}
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000B5F14 File Offset: 0x000B4F14
		public override bool TestBitZero()
		{
			return Nat224.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000B5F30 File Offset: 0x000B4F30
		public override BigInteger ToBigInteger()
		{
			return Nat224.ToBigInteger(this.x);
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x000B5F48 File Offset: 0x000B4F48
		public override string FieldName
		{
			get
			{
				return "SecP224K1Field";
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x000B5F5C File Offset: 0x000B4F5C
		public override int FieldSize
		{
			get
			{
				return SecP224K1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000B5F74 File Offset: 0x000B4F74
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			SecP224K1Field.Add(this.x, ((SecP224K1FieldElement)b).x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000B5FA4 File Offset: 0x000B4FA4
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat224.Create();
			SecP224K1Field.AddOne(this.x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x000B5FCC File Offset: 0x000B4FCC
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			SecP224K1Field.Subtract(this.x, ((SecP224K1FieldElement)b).x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x000B5FFC File Offset: 0x000B4FFC
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			SecP224K1Field.Multiply(this.x, ((SecP224K1FieldElement)b).x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x000B602C File Offset: 0x000B502C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			Mod.Invert(SecP224K1Field.P, ((SecP224K1FieldElement)b).x, array);
			SecP224K1Field.Multiply(array, this.x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000B6068 File Offset: 0x000B5068
		public override ECFieldElement Negate()
		{
			uint[] array = Nat224.Create();
			SecP224K1Field.Negate(this.x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x000B6090 File Offset: 0x000B5090
		public override ECFieldElement Square()
		{
			uint[] array = Nat224.Create();
			SecP224K1Field.Square(this.x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x000B60B8 File Offset: 0x000B50B8
		public override ECFieldElement Invert()
		{
			uint[] array = Nat224.Create();
			Mod.Invert(SecP224K1Field.P, this.x, array);
			return new SecP224K1FieldElement(array);
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x000B60E4 File Offset: 0x000B50E4
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat224.IsZero(array) || Nat224.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat224.Create();
			SecP224K1Field.Square(array, array2);
			SecP224K1Field.Multiply(array2, array, array2);
			uint[] array3 = array2;
			SecP224K1Field.Square(array2, array3);
			SecP224K1Field.Multiply(array3, array, array3);
			uint[] array4 = Nat224.Create();
			SecP224K1Field.Square(array3, array4);
			SecP224K1Field.Multiply(array4, array, array4);
			uint[] array5 = Nat224.Create();
			SecP224K1Field.SquareN(array4, 4, array5);
			SecP224K1Field.Multiply(array5, array4, array5);
			uint[] array6 = Nat224.Create();
			SecP224K1Field.SquareN(array5, 3, array6);
			SecP224K1Field.Multiply(array6, array3, array6);
			uint[] array7 = array6;
			SecP224K1Field.SquareN(array6, 8, array7);
			SecP224K1Field.Multiply(array7, array5, array7);
			uint[] array8 = array5;
			SecP224K1Field.SquareN(array7, 4, array8);
			SecP224K1Field.Multiply(array8, array4, array8);
			uint[] array9 = array4;
			SecP224K1Field.SquareN(array8, 19, array9);
			SecP224K1Field.Multiply(array9, array7, array9);
			uint[] array10 = Nat224.Create();
			SecP224K1Field.SquareN(array9, 42, array10);
			SecP224K1Field.Multiply(array10, array9, array10);
			uint[] array11 = array9;
			SecP224K1Field.SquareN(array10, 23, array11);
			SecP224K1Field.Multiply(array11, array8, array11);
			uint[] array12 = array8;
			SecP224K1Field.SquareN(array11, 84, array12);
			SecP224K1Field.Multiply(array12, array10, array12);
			uint[] array13 = array12;
			SecP224K1Field.SquareN(array13, 20, array13);
			SecP224K1Field.Multiply(array13, array7, array13);
			SecP224K1Field.SquareN(array13, 3, array13);
			SecP224K1Field.Multiply(array13, array, array13);
			SecP224K1Field.SquareN(array13, 2, array13);
			SecP224K1Field.Multiply(array13, array, array13);
			SecP224K1Field.SquareN(array13, 4, array13);
			SecP224K1Field.Multiply(array13, array3, array13);
			SecP224K1Field.Square(array13, array13);
			uint[] array14 = array10;
			SecP224K1Field.Square(array13, array14);
			if (Nat224.Eq(array, array14))
			{
				return new SecP224K1FieldElement(array13);
			}
			SecP224K1Field.Multiply(array13, SecP224K1FieldElement.PRECOMP_POW2, array13);
			SecP224K1Field.Square(array13, array14);
			if (Nat224.Eq(array, array14))
			{
				return new SecP224K1FieldElement(array13);
			}
			return null;
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x000B62C0 File Offset: 0x000B52C0
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP224K1FieldElement);
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x000B62DC File Offset: 0x000B52DC
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP224K1FieldElement);
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x000B62F8 File Offset: 0x000B52F8
		public virtual bool Equals(SecP224K1FieldElement other)
		{
			return this == other || (other != null && Nat224.Eq(this.x, other.x));
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x000B6324 File Offset: 0x000B5324
		public override int GetHashCode()
		{
			return SecP224K1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 7);
		}

		// Token: 0x0400150E RID: 5390
		public static readonly BigInteger Q = SecP224K1Curve.q;

		// Token: 0x0400150F RID: 5391
		private static readonly uint[] PRECOMP_POW2 = new uint[] { 868209154U, 3707425075U, 579297866U, 3280018344U, 2824165628U, 514782679U, 2396984652U };

		// Token: 0x04001510 RID: 5392
		protected internal readonly uint[] x;
	}
}
