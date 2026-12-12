using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000527 RID: 1319
	internal class SecT409FieldElement : ECFieldElement
	{
		// Token: 0x060027A2 RID: 10146 RVA: 0x000C9E58 File Offset: 0x000C8E58
		public SecT409FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 409)
			{
				throw new ArgumentException("value invalid for SecT409FieldElement", "x");
			}
			this.x = SecT409Field.FromBigInteger(x);
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x000C9EA0 File Offset: 0x000C8EA0
		public SecT409FieldElement()
		{
			this.x = Nat448.Create64();
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x000C9EC0 File Offset: 0x000C8EC0
		protected internal SecT409FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x000C9EDC File Offset: 0x000C8EDC
		public override bool IsOne
		{
			get
			{
				return Nat448.IsOne64(this.x);
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060027A6 RID: 10150 RVA: 0x000C9EF4 File Offset: 0x000C8EF4
		public override bool IsZero
		{
			get
			{
				return Nat448.IsZero64(this.x);
			}
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x000C9F0C File Offset: 0x000C8F0C
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x000C9F2C File Offset: 0x000C8F2C
		public override BigInteger ToBigInteger()
		{
			return Nat448.ToBigInteger64(this.x);
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x000C9F44 File Offset: 0x000C8F44
		public override string FieldName
		{
			get
			{
				return "SecT409Field";
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x000C9F58 File Offset: 0x000C8F58
		public override int FieldSize
		{
			get
			{
				return 409;
			}
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000C9F6C File Offset: 0x000C8F6C
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat448.Create64();
			SecT409Field.Add(this.x, ((SecT409FieldElement)b).x, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x000C9F9C File Offset: 0x000C8F9C
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat448.Create64();
			SecT409Field.AddOne(this.x, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x000C9FC4 File Offset: 0x000C8FC4
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x000C9FD8 File Offset: 0x000C8FD8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat448.Create64();
			SecT409Field.Multiply(this.x, ((SecT409FieldElement)b).x, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x000CA008 File Offset: 0x000C9008
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x000CA020 File Offset: 0x000C9020
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT409FieldElement)b).x;
			ulong[] array3 = ((SecT409FieldElement)x).x;
			ulong[] array4 = ((SecT409FieldElement)y).x;
			ulong[] array5 = Nat.Create64(13);
			SecT409Field.MultiplyAddToExt(array, array2, array5);
			SecT409Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat448.Create64();
			SecT409Field.Reduce(array5, array6);
			return new SecT409FieldElement(array6);
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x000CA08C File Offset: 0x000C908C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x000CA0A8 File Offset: 0x000C90A8
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x000CA0B8 File Offset: 0x000C90B8
		public override ECFieldElement Square()
		{
			ulong[] array = Nat448.Create64();
			SecT409Field.Square(this.x, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x000CA0E0 File Offset: 0x000C90E0
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x000CA0F8 File Offset: 0x000C90F8
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT409FieldElement)x).x;
			ulong[] array3 = ((SecT409FieldElement)y).x;
			ulong[] array4 = Nat.Create64(13);
			SecT409Field.SquareAddToExt(array, array4);
			SecT409Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat448.Create64();
			SecT409Field.Reduce(array4, array5);
			return new SecT409FieldElement(array5);
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x000CA154 File Offset: 0x000C9154
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat448.Create64();
			SecT409Field.SquareN(this.x, pow, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x000CA180 File Offset: 0x000C9180
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat448.Create64();
			SecT409Field.Invert(this.x, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x000CA1A8 File Offset: 0x000C91A8
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat448.Create64();
			SecT409Field.Sqrt(this.x, array);
			return new SecT409FieldElement(array);
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x000CA1D0 File Offset: 0x000C91D0
		public virtual int Representation
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x000CA1E0 File Offset: 0x000C91E0
		public virtual int M
		{
			get
			{
				return 409;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x000CA1F4 File Offset: 0x000C91F4
		public virtual int K1
		{
			get
			{
				return 87;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060027BC RID: 10172 RVA: 0x000CA204 File Offset: 0x000C9204
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x000CA214 File Offset: 0x000C9214
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x000CA224 File Offset: 0x000C9224
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT409FieldElement);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x000CA240 File Offset: 0x000C9240
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT409FieldElement);
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x000CA25C File Offset: 0x000C925C
		public virtual bool Equals(SecT409FieldElement other)
		{
			return this == other || (other != null && Nat448.Eq64(this.x, other.x));
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x000CA288 File Offset: 0x000C9288
		public override int GetHashCode()
		{
			return 4090087 ^ Arrays.GetHashCode(this.x, 0, 7);
		}

		// Token: 0x04001577 RID: 5495
		protected ulong[] x;
	}
}
