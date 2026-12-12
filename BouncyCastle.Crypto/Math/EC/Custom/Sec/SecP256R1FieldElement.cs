using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F0 RID: 1264
	internal class SecP256R1FieldElement : ECFieldElement
	{
		// Token: 0x06002428 RID: 9256 RVA: 0x000B95B0 File Offset: 0x000B85B0
		public SecP256R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP256R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP256R1FieldElement", "x");
			}
			this.x = SecP256R1Field.FromBigInteger(x);
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000B95FC File Offset: 0x000B85FC
		public SecP256R1FieldElement()
		{
			this.x = Nat256.Create();
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000B961C File Offset: 0x000B861C
		protected internal SecP256R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x000B9638 File Offset: 0x000B8638
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero(this.x);
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x000B9650 File Offset: 0x000B8650
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne(this.x);
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000B9668 File Offset: 0x000B8668
		public override bool TestBitZero()
		{
			return Nat256.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x000B9684 File Offset: 0x000B8684
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger(this.x);
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x000B969C File Offset: 0x000B869C
		public override string FieldName
		{
			get
			{
				return "SecP256R1Field";
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x000B96B0 File Offset: 0x000B86B0
		public override int FieldSize
		{
			get
			{
				return SecP256R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000B96C8 File Offset: 0x000B86C8
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			SecP256R1Field.Add(this.x, ((SecP256R1FieldElement)b).x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000B96F8 File Offset: 0x000B86F8
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat256.Create();
			SecP256R1Field.AddOne(this.x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x000B9720 File Offset: 0x000B8720
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			SecP256R1Field.Subtract(this.x, ((SecP256R1FieldElement)b).x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000B9750 File Offset: 0x000B8750
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			SecP256R1Field.Multiply(this.x, ((SecP256R1FieldElement)b).x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x000B9780 File Offset: 0x000B8780
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			Mod.Invert(SecP256R1Field.P, ((SecP256R1FieldElement)b).x, array);
			SecP256R1Field.Multiply(array, this.x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x000B97BC File Offset: 0x000B87BC
		public override ECFieldElement Negate()
		{
			uint[] array = Nat256.Create();
			SecP256R1Field.Negate(this.x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x000B97E4 File Offset: 0x000B87E4
		public override ECFieldElement Square()
		{
			uint[] array = Nat256.Create();
			SecP256R1Field.Square(this.x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000B980C File Offset: 0x000B880C
		public override ECFieldElement Invert()
		{
			uint[] array = Nat256.Create();
			Mod.Invert(SecP256R1Field.P, this.x, array);
			return new SecP256R1FieldElement(array);
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x000B9838 File Offset: 0x000B8838
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat256.IsZero(array) || Nat256.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat256.Create();
			uint[] array3 = Nat256.Create();
			SecP256R1Field.Square(array, array2);
			SecP256R1Field.Multiply(array2, array, array2);
			SecP256R1Field.SquareN(array2, 2, array3);
			SecP256R1Field.Multiply(array3, array2, array3);
			SecP256R1Field.SquareN(array3, 4, array2);
			SecP256R1Field.Multiply(array2, array3, array2);
			SecP256R1Field.SquareN(array2, 8, array3);
			SecP256R1Field.Multiply(array3, array2, array3);
			SecP256R1Field.SquareN(array3, 16, array2);
			SecP256R1Field.Multiply(array2, array3, array2);
			SecP256R1Field.SquareN(array2, 32, array2);
			SecP256R1Field.Multiply(array2, array, array2);
			SecP256R1Field.SquareN(array2, 96, array2);
			SecP256R1Field.Multiply(array2, array, array2);
			SecP256R1Field.SquareN(array2, 94, array2);
			SecP256R1Field.Multiply(array2, array2, array3);
			if (!Nat256.Eq(array, array3))
			{
				return null;
			}
			return new SecP256R1FieldElement(array2);
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x000B9900 File Offset: 0x000B8900
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP256R1FieldElement);
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000B991C File Offset: 0x000B891C
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP256R1FieldElement);
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x000B9938 File Offset: 0x000B8938
		public virtual bool Equals(SecP256R1FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq(this.x, other.x));
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000B9964 File Offset: 0x000B8964
		public override int GetHashCode()
		{
			return SecP256R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 8);
		}

		// Token: 0x0400152D RID: 5421
		public static readonly BigInteger Q = SecP256R1Curve.q;

		// Token: 0x0400152E RID: 5422
		protected internal readonly uint[] x;
	}
}
