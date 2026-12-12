using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000517 RID: 1303
	internal class SecT233FieldElement : ECFieldElement
	{
		// Token: 0x0600268A RID: 9866 RVA: 0x000C4D08 File Offset: 0x000C3D08
		public SecT233FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 233)
			{
				throw new ArgumentException("value invalid for SecT233FieldElement", "x");
			}
			this.x = SecT233Field.FromBigInteger(x);
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x000C4D50 File Offset: 0x000C3D50
		public SecT233FieldElement()
		{
			this.x = Nat256.Create64();
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x000C4D70 File Offset: 0x000C3D70
		protected internal SecT233FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600268D RID: 9869 RVA: 0x000C4D8C File Offset: 0x000C3D8C
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne64(this.x);
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x000C4DA4 File Offset: 0x000C3DA4
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero64(this.x);
			}
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000C4DBC File Offset: 0x000C3DBC
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x000C4DDC File Offset: 0x000C3DDC
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger64(this.x);
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x000C4DF4 File Offset: 0x000C3DF4
		public override string FieldName
		{
			get
			{
				return "SecT233Field";
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002692 RID: 9874 RVA: 0x000C4E08 File Offset: 0x000C3E08
		public override int FieldSize
		{
			get
			{
				return 233;
			}
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000C4E1C File Offset: 0x000C3E1C
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat256.Create64();
			SecT233Field.Add(this.x, ((SecT233FieldElement)b).x, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x000C4E4C File Offset: 0x000C3E4C
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat256.Create64();
			SecT233Field.AddOne(this.x, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000C4E74 File Offset: 0x000C3E74
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000C4E88 File Offset: 0x000C3E88
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat256.Create64();
			SecT233Field.Multiply(this.x, ((SecT233FieldElement)b).x, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000C4EB8 File Offset: 0x000C3EB8
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000C4ED0 File Offset: 0x000C3ED0
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT233FieldElement)b).x;
			ulong[] array3 = ((SecT233FieldElement)x).x;
			ulong[] array4 = ((SecT233FieldElement)y).x;
			ulong[] array5 = Nat256.CreateExt64();
			SecT233Field.MultiplyAddToExt(array, array2, array5);
			SecT233Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat256.Create64();
			SecT233Field.Reduce(array5, array6);
			return new SecT233FieldElement(array6);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000C4F38 File Offset: 0x000C3F38
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000C4F54 File Offset: 0x000C3F54
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000C4F64 File Offset: 0x000C3F64
		public override ECFieldElement Square()
		{
			ulong[] array = Nat256.Create64();
			SecT233Field.Square(this.x, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000C4F8C File Offset: 0x000C3F8C
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000C4FA4 File Offset: 0x000C3FA4
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT233FieldElement)x).x;
			ulong[] array3 = ((SecT233FieldElement)y).x;
			ulong[] array4 = Nat256.CreateExt64();
			SecT233Field.SquareAddToExt(array, array4);
			SecT233Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat256.Create64();
			SecT233Field.Reduce(array4, array5);
			return new SecT233FieldElement(array5);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000C4FFC File Offset: 0x000C3FFC
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat256.Create64();
			SecT233Field.SquareN(this.x, pow, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000C5028 File Offset: 0x000C4028
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat256.Create64();
			SecT233Field.Invert(this.x, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x000C5050 File Offset: 0x000C4050
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat256.Create64();
			SecT233Field.Sqrt(this.x, array);
			return new SecT233FieldElement(array);
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060026A1 RID: 9889 RVA: 0x000C5078 File Offset: 0x000C4078
		public virtual int Representation
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x000C5088 File Offset: 0x000C4088
		public virtual int M
		{
			get
			{
				return 233;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x000C509C File Offset: 0x000C409C
		public virtual int K1
		{
			get
			{
				return 74;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x000C50AC File Offset: 0x000C40AC
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060026A5 RID: 9893 RVA: 0x000C50BC File Offset: 0x000C40BC
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000C50CC File Offset: 0x000C40CC
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT233FieldElement);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000C50E8 File Offset: 0x000C40E8
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT233FieldElement);
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000C5104 File Offset: 0x000C4104
		public virtual bool Equals(SecT233FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq64(this.x, other.x));
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000C5130 File Offset: 0x000C4130
		public override int GetHashCode()
		{
			return 2330074 ^ Arrays.GetHashCode(this.x, 0, 4);
		}

		// Token: 0x04001563 RID: 5475
		protected readonly ulong[] x;
	}
}
