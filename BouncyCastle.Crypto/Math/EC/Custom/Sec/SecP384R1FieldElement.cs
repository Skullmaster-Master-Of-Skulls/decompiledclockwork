using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F4 RID: 1268
	internal class SecP384R1FieldElement : ECFieldElement
	{
		// Token: 0x06002464 RID: 9316 RVA: 0x000BA8B4 File Offset: 0x000B98B4
		public SecP384R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP384R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP384R1FieldElement", "x");
			}
			this.x = SecP384R1Field.FromBigInteger(x);
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000BA900 File Offset: 0x000B9900
		public SecP384R1FieldElement()
		{
			this.x = Nat.Create(12);
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000BA920 File Offset: 0x000B9920
		protected internal SecP384R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x000BA93C File Offset: 0x000B993C
		public override bool IsZero
		{
			get
			{
				return Nat.IsZero(12, this.x);
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x000BA958 File Offset: 0x000B9958
		public override bool IsOne
		{
			get
			{
				return Nat.IsOne(12, this.x);
			}
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000BA974 File Offset: 0x000B9974
		public override bool TestBitZero()
		{
			return Nat.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000BA990 File Offset: 0x000B9990
		public override BigInteger ToBigInteger()
		{
			return Nat.ToBigInteger(12, this.x);
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x000BA9AC File Offset: 0x000B99AC
		public override string FieldName
		{
			get
			{
				return "SecP384R1Field";
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x000BA9C0 File Offset: 0x000B99C0
		public override int FieldSize
		{
			get
			{
				return SecP384R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x000BA9D8 File Offset: 0x000B99D8
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat.Create(12);
			SecP384R1Field.Add(this.x, ((SecP384R1FieldElement)b).x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000BAA0C File Offset: 0x000B9A0C
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat.Create(12);
			SecP384R1Field.AddOne(this.x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000BAA34 File Offset: 0x000B9A34
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat.Create(12);
			SecP384R1Field.Subtract(this.x, ((SecP384R1FieldElement)b).x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000BAA68 File Offset: 0x000B9A68
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat.Create(12);
			SecP384R1Field.Multiply(this.x, ((SecP384R1FieldElement)b).x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000BAA9C File Offset: 0x000B9A9C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat.Create(12);
			Mod.Invert(SecP384R1Field.P, ((SecP384R1FieldElement)b).x, array);
			SecP384R1Field.Multiply(array, this.x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000BAADC File Offset: 0x000B9ADC
		public override ECFieldElement Negate()
		{
			uint[] array = Nat.Create(12);
			SecP384R1Field.Negate(this.x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000BAB04 File Offset: 0x000B9B04
		public override ECFieldElement Square()
		{
			uint[] array = Nat.Create(12);
			SecP384R1Field.Square(this.x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x000BAB2C File Offset: 0x000B9B2C
		public override ECFieldElement Invert()
		{
			uint[] array = Nat.Create(12);
			Mod.Invert(SecP384R1Field.P, this.x, array);
			return new SecP384R1FieldElement(array);
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000BAB58 File Offset: 0x000B9B58
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat.IsZero(12, array) || Nat.IsOne(12, array))
			{
				return this;
			}
			uint[] array2 = Nat.Create(12);
			uint[] array3 = Nat.Create(12);
			uint[] array4 = Nat.Create(12);
			uint[] array5 = Nat.Create(12);
			SecP384R1Field.Square(array, array2);
			SecP384R1Field.Multiply(array2, array, array2);
			SecP384R1Field.SquareN(array2, 2, array3);
			SecP384R1Field.Multiply(array3, array2, array3);
			SecP384R1Field.Square(array3, array3);
			SecP384R1Field.Multiply(array3, array, array3);
			SecP384R1Field.SquareN(array3, 5, array4);
			SecP384R1Field.Multiply(array4, array3, array4);
			SecP384R1Field.SquareN(array4, 5, array5);
			SecP384R1Field.Multiply(array5, array3, array5);
			SecP384R1Field.SquareN(array5, 15, array3);
			SecP384R1Field.Multiply(array3, array5, array3);
			SecP384R1Field.SquareN(array3, 2, array4);
			SecP384R1Field.Multiply(array2, array4, array2);
			SecP384R1Field.SquareN(array4, 28, array4);
			SecP384R1Field.Multiply(array3, array4, array3);
			SecP384R1Field.SquareN(array3, 60, array4);
			SecP384R1Field.Multiply(array4, array3, array4);
			uint[] array6 = array3;
			SecP384R1Field.SquareN(array4, 120, array6);
			SecP384R1Field.Multiply(array6, array4, array6);
			SecP384R1Field.SquareN(array6, 15, array6);
			SecP384R1Field.Multiply(array6, array5, array6);
			SecP384R1Field.SquareN(array6, 33, array6);
			SecP384R1Field.Multiply(array6, array2, array6);
			SecP384R1Field.SquareN(array6, 64, array6);
			SecP384R1Field.Multiply(array6, array, array6);
			SecP384R1Field.SquareN(array6, 30, array2);
			SecP384R1Field.Square(array2, array3);
			if (!Nat.Eq(12, array, array3))
			{
				return null;
			}
			return new SecP384R1FieldElement(array2);
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x000BACB4 File Offset: 0x000B9CB4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP384R1FieldElement);
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x000BACD0 File Offset: 0x000B9CD0
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP384R1FieldElement);
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x000BACEC File Offset: 0x000B9CEC
		public virtual bool Equals(SecP384R1FieldElement other)
		{
			return this == other || (other != null && Nat.Eq(12, this.x, other.x));
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x000BAD18 File Offset: 0x000B9D18
		public override int GetHashCode()
		{
			return SecP384R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 12);
		}

		// Token: 0x04001537 RID: 5431
		public static readonly BigInteger Q = SecP384R1Curve.q;

		// Token: 0x04001538 RID: 5432
		protected internal readonly uint[] x;
	}
}
