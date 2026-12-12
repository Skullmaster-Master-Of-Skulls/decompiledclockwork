using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004E8 RID: 1256
	internal class SecP224R1FieldElement : ECFieldElement
	{
		// Token: 0x060023AB RID: 9131 RVA: 0x000B716C File Offset: 0x000B616C
		public SecP224R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP224R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP224R1FieldElement", "x");
			}
			this.x = SecP224R1Field.FromBigInteger(x);
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000B71B8 File Offset: 0x000B61B8
		public SecP224R1FieldElement()
		{
			this.x = Nat224.Create();
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000B71D8 File Offset: 0x000B61D8
		protected internal SecP224R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060023AE RID: 9134 RVA: 0x000B71F4 File Offset: 0x000B61F4
		public override bool IsZero
		{
			get
			{
				return Nat224.IsZero(this.x);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x000B720C File Offset: 0x000B620C
		public override bool IsOne
		{
			get
			{
				return Nat224.IsOne(this.x);
			}
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000B7224 File Offset: 0x000B6224
		public override bool TestBitZero()
		{
			return Nat224.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000B7240 File Offset: 0x000B6240
		public override BigInteger ToBigInteger()
		{
			return Nat224.ToBigInteger(this.x);
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x000B7258 File Offset: 0x000B6258
		public override string FieldName
		{
			get
			{
				return "SecP224R1Field";
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x000B726C File Offset: 0x000B626C
		public override int FieldSize
		{
			get
			{
				return SecP224R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x000B7284 File Offset: 0x000B6284
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			SecP224R1Field.Add(this.x, ((SecP224R1FieldElement)b).x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x000B72B4 File Offset: 0x000B62B4
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat224.Create();
			SecP224R1Field.AddOne(this.x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x000B72DC File Offset: 0x000B62DC
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			SecP224R1Field.Subtract(this.x, ((SecP224R1FieldElement)b).x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x000B730C File Offset: 0x000B630C
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			SecP224R1Field.Multiply(this.x, ((SecP224R1FieldElement)b).x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000B733C File Offset: 0x000B633C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat224.Create();
			Mod.Invert(SecP224R1Field.P, ((SecP224R1FieldElement)b).x, array);
			SecP224R1Field.Multiply(array, this.x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x000B7378 File Offset: 0x000B6378
		public override ECFieldElement Negate()
		{
			uint[] array = Nat224.Create();
			SecP224R1Field.Negate(this.x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000B73A0 File Offset: 0x000B63A0
		public override ECFieldElement Square()
		{
			uint[] array = Nat224.Create();
			SecP224R1Field.Square(this.x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000B73C8 File Offset: 0x000B63C8
		public override ECFieldElement Invert()
		{
			uint[] array = Nat224.Create();
			Mod.Invert(SecP224R1Field.P, this.x, array);
			return new SecP224R1FieldElement(array);
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000B73F4 File Offset: 0x000B63F4
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat224.IsZero(array) || Nat224.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat224.Create();
			SecP224R1Field.Negate(array, array2);
			uint[] array3 = Mod.Random(SecP224R1Field.P);
			uint[] array4 = Nat224.Create();
			if (!SecP224R1FieldElement.IsSquare(array))
			{
				return null;
			}
			while (!SecP224R1FieldElement.TrySqrt(array2, array3, array4))
			{
				SecP224R1Field.AddOne(array3, array3);
			}
			SecP224R1Field.Square(array4, array3);
			if (!Nat224.Eq(array, array3))
			{
				return null;
			}
			return new SecP224R1FieldElement(array4);
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000B746C File Offset: 0x000B646C
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP224R1FieldElement);
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000B7488 File Offset: 0x000B6488
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP224R1FieldElement);
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000B74A4 File Offset: 0x000B64A4
		public virtual bool Equals(SecP224R1FieldElement other)
		{
			return this == other || (other != null && Nat224.Eq(this.x, other.x));
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000B74D0 File Offset: 0x000B64D0
		public override int GetHashCode()
		{
			return SecP224R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 7);
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000B74F8 File Offset: 0x000B64F8
		private static bool IsSquare(uint[] x)
		{
			uint[] array = Nat224.Create();
			uint[] array2 = Nat224.Create();
			Nat224.Copy(x, array);
			for (int i = 0; i < 7; i++)
			{
				Nat224.Copy(array, array2);
				SecP224R1Field.SquareN(array, 1 << i, array);
				SecP224R1Field.Multiply(array, array2, array);
			}
			SecP224R1Field.SquareN(array, 95, array);
			return Nat224.IsOne(array);
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000B7550 File Offset: 0x000B6550
		private static void RM(uint[] nc, uint[] d0, uint[] e0, uint[] d1, uint[] e1, uint[] f1, uint[] t)
		{
			SecP224R1Field.Multiply(e1, e0, t);
			SecP224R1Field.Multiply(t, nc, t);
			SecP224R1Field.Multiply(d1, d0, f1);
			SecP224R1Field.Add(f1, t, f1);
			SecP224R1Field.Multiply(d1, e0, t);
			Nat224.Copy(f1, d1);
			SecP224R1Field.Multiply(e1, d0, e1);
			SecP224R1Field.Add(e1, t, e1);
			SecP224R1Field.Square(e1, f1);
			SecP224R1Field.Multiply(f1, nc, f1);
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000B75C0 File Offset: 0x000B65C0
		private static void RP(uint[] nc, uint[] d1, uint[] e1, uint[] f1, uint[] t)
		{
			Nat224.Copy(nc, f1);
			uint[] array = Nat224.Create();
			uint[] array2 = Nat224.Create();
			for (int i = 0; i < 7; i++)
			{
				Nat224.Copy(d1, array);
				Nat224.Copy(e1, array2);
				int num = 1 << i;
				while (--num >= 0)
				{
					SecP224R1FieldElement.RS(d1, e1, f1, t);
				}
				SecP224R1FieldElement.RM(nc, array, array2, d1, e1, f1, t);
			}
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000B7624 File Offset: 0x000B6624
		private static void RS(uint[] d, uint[] e, uint[] f, uint[] t)
		{
			SecP224R1Field.Multiply(e, d, e);
			SecP224R1Field.Twice(e, e);
			SecP224R1Field.Square(d, t);
			SecP224R1Field.Add(f, t, d);
			SecP224R1Field.Multiply(f, t, f);
			uint num = Nat.ShiftUpBits(7, f, 2, 0U);
			SecP224R1Field.Reduce32(num, f);
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x000B7668 File Offset: 0x000B6668
		private static bool TrySqrt(uint[] nc, uint[] r, uint[] t)
		{
			uint[] array = Nat224.Create();
			Nat224.Copy(r, array);
			uint[] array2 = Nat224.Create();
			array2[0] = 1U;
			uint[] array3 = Nat224.Create();
			SecP224R1FieldElement.RP(nc, array, array2, array3, t);
			uint[] array4 = Nat224.Create();
			uint[] array5 = Nat224.Create();
			for (int i = 1; i < 96; i++)
			{
				Nat224.Copy(array, array4);
				Nat224.Copy(array2, array5);
				SecP224R1FieldElement.RS(array, array2, array3, t);
				if (Nat224.IsZero(array))
				{
					Mod.Invert(SecP224R1Field.P, array5, t);
					SecP224R1Field.Multiply(t, array4, t);
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001519 RID: 5401
		public static readonly BigInteger Q = SecP224R1Curve.q;

		// Token: 0x0400151A RID: 5402
		protected internal readonly uint[] x;
	}
}
