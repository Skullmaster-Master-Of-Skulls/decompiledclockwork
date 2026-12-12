using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Djb
{
	// Token: 0x020004C7 RID: 1223
	internal class Curve25519FieldElement : ECFieldElement
	{
		// Token: 0x060021BA RID: 8634 RVA: 0x000AE868 File Offset: 0x000AD868
		public Curve25519FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(Curve25519FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for Curve25519FieldElement", "x");
			}
			this.x = Curve25519Field.FromBigInteger(x);
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000AE8B4 File Offset: 0x000AD8B4
		public Curve25519FieldElement()
		{
			this.x = Nat256.Create();
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000AE8D4 File Offset: 0x000AD8D4
		protected internal Curve25519FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x000AE8F0 File Offset: 0x000AD8F0
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero(this.x);
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x000AE908 File Offset: 0x000AD908
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne(this.x);
			}
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000AE920 File Offset: 0x000AD920
		public override bool TestBitZero()
		{
			return Nat256.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000AE93C File Offset: 0x000AD93C
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger(this.x);
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x000AE954 File Offset: 0x000AD954
		public override string FieldName
		{
			get
			{
				return "Curve25519Field";
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x000AE968 File Offset: 0x000AD968
		public override int FieldSize
		{
			get
			{
				return Curve25519FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000AE980 File Offset: 0x000AD980
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			Curve25519Field.Add(this.x, ((Curve25519FieldElement)b).x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000AE9B0 File Offset: 0x000AD9B0
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat256.Create();
			Curve25519Field.AddOne(this.x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000AE9D8 File Offset: 0x000AD9D8
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			Curve25519Field.Subtract(this.x, ((Curve25519FieldElement)b).x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000AEA08 File Offset: 0x000ADA08
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			Curve25519Field.Multiply(this.x, ((Curve25519FieldElement)b).x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000AEA38 File Offset: 0x000ADA38
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			Mod.Invert(Curve25519Field.P, ((Curve25519FieldElement)b).x, array);
			Curve25519Field.Multiply(array, this.x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x000AEA74 File Offset: 0x000ADA74
		public override ECFieldElement Negate()
		{
			uint[] array = Nat256.Create();
			Curve25519Field.Negate(this.x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x000AEA9C File Offset: 0x000ADA9C
		public override ECFieldElement Square()
		{
			uint[] array = Nat256.Create();
			Curve25519Field.Square(this.x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x000AEAC4 File Offset: 0x000ADAC4
		public override ECFieldElement Invert()
		{
			uint[] array = Nat256.Create();
			Mod.Invert(Curve25519Field.P, this.x, array);
			return new Curve25519FieldElement(array);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000AEAF0 File Offset: 0x000ADAF0
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat256.IsZero(array) || Nat256.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat256.Create();
			Curve25519Field.Square(array, array2);
			Curve25519Field.Multiply(array2, array, array2);
			uint[] array3 = array2;
			Curve25519Field.Square(array2, array3);
			Curve25519Field.Multiply(array3, array, array3);
			uint[] array4 = Nat256.Create();
			Curve25519Field.Square(array3, array4);
			Curve25519Field.Multiply(array4, array, array4);
			uint[] array5 = Nat256.Create();
			Curve25519Field.SquareN(array4, 3, array5);
			Curve25519Field.Multiply(array5, array3, array5);
			uint[] array6 = array3;
			Curve25519Field.SquareN(array5, 4, array6);
			Curve25519Field.Multiply(array6, array4, array6);
			uint[] array7 = array5;
			Curve25519Field.SquareN(array6, 4, array7);
			Curve25519Field.Multiply(array7, array4, array7);
			uint[] array8 = array4;
			Curve25519Field.SquareN(array7, 15, array8);
			Curve25519Field.Multiply(array8, array7, array8);
			uint[] array9 = array7;
			Curve25519Field.SquareN(array8, 30, array9);
			Curve25519Field.Multiply(array9, array8, array9);
			uint[] array10 = array8;
			Curve25519Field.SquareN(array9, 60, array10);
			Curve25519Field.Multiply(array10, array9, array10);
			uint[] array11 = array9;
			Curve25519Field.SquareN(array10, 11, array11);
			Curve25519Field.Multiply(array11, array6, array11);
			uint[] array12 = array6;
			Curve25519Field.SquareN(array11, 120, array12);
			Curve25519Field.Multiply(array12, array10, array12);
			uint[] array13 = array12;
			Curve25519Field.Square(array13, array13);
			uint[] array14 = array10;
			Curve25519Field.Square(array13, array14);
			if (Nat256.Eq(array, array14))
			{
				return new Curve25519FieldElement(array13);
			}
			Curve25519Field.Multiply(array13, Curve25519FieldElement.PRECOMP_POW2, array13);
			Curve25519Field.Square(array13, array14);
			if (Nat256.Eq(array, array14))
			{
				return new Curve25519FieldElement(array13);
			}
			return null;
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x000AEC74 File Offset: 0x000ADC74
		public override bool Equals(object obj)
		{
			return this.Equals(obj as Curve25519FieldElement);
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x000AEC90 File Offset: 0x000ADC90
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as Curve25519FieldElement);
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x000AECAC File Offset: 0x000ADCAC
		public virtual bool Equals(Curve25519FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq(this.x, other.x));
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x000AECD8 File Offset: 0x000ADCD8
		public override int GetHashCode()
		{
			return Curve25519FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 8);
		}

		// Token: 0x040014C3 RID: 5315
		public static readonly BigInteger Q = Curve25519.q;

		// Token: 0x040014C4 RID: 5316
		private static readonly uint[] PRECOMP_POW2 = new uint[] { 1242472624U, 3303938855U, 2905597048U, 792926214U, 1039914919U, 726466713U, 1338105611U, 730014848U };

		// Token: 0x040014C5 RID: 5317
		protected internal readonly uint[] x;
	}
}
