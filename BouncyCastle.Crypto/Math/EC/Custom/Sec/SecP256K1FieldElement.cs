using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004EC RID: 1260
	internal class SecP256K1FieldElement : ECFieldElement
	{
		// Token: 0x060023EB RID: 9195 RVA: 0x000B82E0 File Offset: 0x000B72E0
		public SecP256K1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP256K1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP256K1FieldElement", "x");
			}
			this.x = SecP256K1Field.FromBigInteger(x);
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000B832C File Offset: 0x000B732C
		public SecP256K1FieldElement()
		{
			this.x = Nat256.Create();
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000B834C File Offset: 0x000B734C
		protected internal SecP256K1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060023EE RID: 9198 RVA: 0x000B8368 File Offset: 0x000B7368
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero(this.x);
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x000B8380 File Offset: 0x000B7380
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne(this.x);
			}
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000B8398 File Offset: 0x000B7398
		public override bool TestBitZero()
		{
			return Nat256.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000B83B4 File Offset: 0x000B73B4
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger(this.x);
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060023F2 RID: 9202 RVA: 0x000B83CC File Offset: 0x000B73CC
		public override string FieldName
		{
			get
			{
				return "SecP256K1Field";
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x000B83E0 File Offset: 0x000B73E0
		public override int FieldSize
		{
			get
			{
				return SecP256K1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000B83F8 File Offset: 0x000B73F8
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			SecP256K1Field.Add(this.x, ((SecP256K1FieldElement)b).x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x000B8428 File Offset: 0x000B7428
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat256.Create();
			SecP256K1Field.AddOne(this.x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x000B8450 File Offset: 0x000B7450
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			SecP256K1Field.Subtract(this.x, ((SecP256K1FieldElement)b).x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x000B8480 File Offset: 0x000B7480
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			SecP256K1Field.Multiply(this.x, ((SecP256K1FieldElement)b).x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x000B84B0 File Offset: 0x000B74B0
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat256.Create();
			Mod.Invert(SecP256K1Field.P, ((SecP256K1FieldElement)b).x, array);
			SecP256K1Field.Multiply(array, this.x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x000B84EC File Offset: 0x000B74EC
		public override ECFieldElement Negate()
		{
			uint[] array = Nat256.Create();
			SecP256K1Field.Negate(this.x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000B8514 File Offset: 0x000B7514
		public override ECFieldElement Square()
		{
			uint[] array = Nat256.Create();
			SecP256K1Field.Square(this.x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x000B853C File Offset: 0x000B753C
		public override ECFieldElement Invert()
		{
			uint[] array = Nat256.Create();
			Mod.Invert(SecP256K1Field.P, this.x, array);
			return new SecP256K1FieldElement(array);
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x000B8568 File Offset: 0x000B7568
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat256.IsZero(array) || Nat256.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat256.Create();
			SecP256K1Field.Square(array, array2);
			SecP256K1Field.Multiply(array2, array, array2);
			uint[] array3 = Nat256.Create();
			SecP256K1Field.Square(array2, array3);
			SecP256K1Field.Multiply(array3, array, array3);
			uint[] array4 = Nat256.Create();
			SecP256K1Field.SquareN(array3, 3, array4);
			SecP256K1Field.Multiply(array4, array3, array4);
			uint[] array5 = array4;
			SecP256K1Field.SquareN(array4, 3, array5);
			SecP256K1Field.Multiply(array5, array3, array5);
			uint[] array6 = array5;
			SecP256K1Field.SquareN(array5, 2, array6);
			SecP256K1Field.Multiply(array6, array2, array6);
			uint[] array7 = Nat256.Create();
			SecP256K1Field.SquareN(array6, 11, array7);
			SecP256K1Field.Multiply(array7, array6, array7);
			uint[] array8 = array6;
			SecP256K1Field.SquareN(array7, 22, array8);
			SecP256K1Field.Multiply(array8, array7, array8);
			uint[] array9 = Nat256.Create();
			SecP256K1Field.SquareN(array8, 44, array9);
			SecP256K1Field.Multiply(array9, array8, array9);
			uint[] array10 = Nat256.Create();
			SecP256K1Field.SquareN(array9, 88, array10);
			SecP256K1Field.Multiply(array10, array9, array10);
			uint[] array11 = array9;
			SecP256K1Field.SquareN(array10, 44, array11);
			SecP256K1Field.Multiply(array11, array8, array11);
			uint[] array12 = array8;
			SecP256K1Field.SquareN(array11, 3, array12);
			SecP256K1Field.Multiply(array12, array3, array12);
			uint[] array13 = array12;
			SecP256K1Field.SquareN(array13, 23, array13);
			SecP256K1Field.Multiply(array13, array7, array13);
			SecP256K1Field.SquareN(array13, 6, array13);
			SecP256K1Field.Multiply(array13, array2, array13);
			SecP256K1Field.SquareN(array13, 2, array13);
			uint[] array14 = array2;
			SecP256K1Field.Square(array13, array14);
			if (!Nat256.Eq(array, array14))
			{
				return null;
			}
			return new SecP256K1FieldElement(array13);
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x000B86F8 File Offset: 0x000B76F8
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP256K1FieldElement);
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x000B8714 File Offset: 0x000B7714
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP256K1FieldElement);
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x000B8730 File Offset: 0x000B7730
		public virtual bool Equals(SecP256K1FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq(this.x, other.x));
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x000B875C File Offset: 0x000B775C
		public override int GetHashCode()
		{
			return SecP256K1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 8);
		}

		// Token: 0x04001524 RID: 5412
		public static readonly BigInteger Q = SecP256K1Curve.q;

		// Token: 0x04001525 RID: 5413
		protected internal readonly uint[] x;
	}
}
