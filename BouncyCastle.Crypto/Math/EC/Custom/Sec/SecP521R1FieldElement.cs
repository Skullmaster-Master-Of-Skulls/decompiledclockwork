using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F8 RID: 1272
	internal class SecP521R1FieldElement : ECFieldElement
	{
		// Token: 0x0600249E RID: 9374 RVA: 0x000BB8F4 File Offset: 0x000BA8F4
		public SecP521R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP521R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP521R1FieldElement", "x");
			}
			this.x = SecP521R1Field.FromBigInteger(x);
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x000BB940 File Offset: 0x000BA940
		public SecP521R1FieldElement()
		{
			this.x = Nat.Create(17);
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000BB960 File Offset: 0x000BA960
		protected internal SecP521R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x000BB97C File Offset: 0x000BA97C
		public override bool IsZero
		{
			get
			{
				return Nat.IsZero(17, this.x);
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060024A2 RID: 9378 RVA: 0x000BB998 File Offset: 0x000BA998
		public override bool IsOne
		{
			get
			{
				return Nat.IsOne(17, this.x);
			}
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000BB9B4 File Offset: 0x000BA9B4
		public override bool TestBitZero()
		{
			return Nat.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000BB9D0 File Offset: 0x000BA9D0
		public override BigInteger ToBigInteger()
		{
			return Nat.ToBigInteger(17, this.x);
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x000BB9EC File Offset: 0x000BA9EC
		public override string FieldName
		{
			get
			{
				return "SecP521R1Field";
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060024A6 RID: 9382 RVA: 0x000BBA00 File Offset: 0x000BAA00
		public override int FieldSize
		{
			get
			{
				return SecP521R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000BBA18 File Offset: 0x000BAA18
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat.Create(17);
			SecP521R1Field.Add(this.x, ((SecP521R1FieldElement)b).x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000BBA4C File Offset: 0x000BAA4C
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat.Create(17);
			SecP521R1Field.AddOne(this.x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000BBA74 File Offset: 0x000BAA74
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat.Create(17);
			SecP521R1Field.Subtract(this.x, ((SecP521R1FieldElement)b).x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000BBAA8 File Offset: 0x000BAAA8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat.Create(17);
			SecP521R1Field.Multiply(this.x, ((SecP521R1FieldElement)b).x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000BBADC File Offset: 0x000BAADC
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat.Create(17);
			Mod.Invert(SecP521R1Field.P, ((SecP521R1FieldElement)b).x, array);
			SecP521R1Field.Multiply(array, this.x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000BBB1C File Offset: 0x000BAB1C
		public override ECFieldElement Negate()
		{
			uint[] array = Nat.Create(17);
			SecP521R1Field.Negate(this.x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000BBB44 File Offset: 0x000BAB44
		public override ECFieldElement Square()
		{
			uint[] array = Nat.Create(17);
			SecP521R1Field.Square(this.x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000BBB6C File Offset: 0x000BAB6C
		public override ECFieldElement Invert()
		{
			uint[] array = Nat.Create(17);
			Mod.Invert(SecP521R1Field.P, this.x, array);
			return new SecP521R1FieldElement(array);
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000BBB98 File Offset: 0x000BAB98
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat.IsZero(17, array) || Nat.IsOne(17, array))
			{
				return this;
			}
			uint[] array2 = Nat.Create(17);
			uint[] array3 = Nat.Create(17);
			SecP521R1Field.SquareN(array, 519, array2);
			SecP521R1Field.Square(array2, array3);
			if (!Nat.Eq(17, array, array3))
			{
				return null;
			}
			return new SecP521R1FieldElement(array2);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000BBBF8 File Offset: 0x000BABF8
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP521R1FieldElement);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000BBC14 File Offset: 0x000BAC14
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP521R1FieldElement);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000BBC30 File Offset: 0x000BAC30
		public virtual bool Equals(SecP521R1FieldElement other)
		{
			return this == other || (other != null && Nat.Eq(17, this.x, other.x));
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000BBC5C File Offset: 0x000BAC5C
		public override int GetHashCode()
		{
			return SecP521R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 17);
		}

		// Token: 0x0400153E RID: 5438
		public static readonly BigInteger Q = SecP521R1Curve.q;

		// Token: 0x0400153F RID: 5439
		protected internal readonly uint[] x;
	}
}
