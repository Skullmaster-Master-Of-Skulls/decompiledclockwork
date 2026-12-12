using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200051D RID: 1309
	internal class SecT239FieldElement : ECFieldElement
	{
		// Token: 0x060026EF RID: 9967 RVA: 0x000C6A94 File Offset: 0x000C5A94
		public SecT239FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 239)
			{
				throw new ArgumentException("value invalid for SecT239FieldElement", "x");
			}
			this.x = SecT239Field.FromBigInteger(x);
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000C6ADC File Offset: 0x000C5ADC
		public SecT239FieldElement()
		{
			this.x = Nat256.Create64();
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000C6AFC File Offset: 0x000C5AFC
		protected internal SecT239FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060026F2 RID: 9970 RVA: 0x000C6B18 File Offset: 0x000C5B18
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne64(this.x);
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x000C6B30 File Offset: 0x000C5B30
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero64(this.x);
			}
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000C6B48 File Offset: 0x000C5B48
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000C6B68 File Offset: 0x000C5B68
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger64(this.x);
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x000C6B80 File Offset: 0x000C5B80
		public override string FieldName
		{
			get
			{
				return "SecT239Field";
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060026F7 RID: 9975 RVA: 0x000C6B94 File Offset: 0x000C5B94
		public override int FieldSize
		{
			get
			{
				return 239;
			}
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x000C6BA8 File Offset: 0x000C5BA8
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat256.Create64();
			SecT239Field.Add(this.x, ((SecT239FieldElement)b).x, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000C6BD8 File Offset: 0x000C5BD8
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat256.Create64();
			SecT239Field.AddOne(this.x, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000C6C00 File Offset: 0x000C5C00
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000C6C14 File Offset: 0x000C5C14
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat256.Create64();
			SecT239Field.Multiply(this.x, ((SecT239FieldElement)b).x, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000C6C44 File Offset: 0x000C5C44
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000C6C5C File Offset: 0x000C5C5C
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT239FieldElement)b).x;
			ulong[] array3 = ((SecT239FieldElement)x).x;
			ulong[] array4 = ((SecT239FieldElement)y).x;
			ulong[] array5 = Nat256.CreateExt64();
			SecT239Field.MultiplyAddToExt(array, array2, array5);
			SecT239Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat256.Create64();
			SecT239Field.Reduce(array5, array6);
			return new SecT239FieldElement(array6);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000C6CC4 File Offset: 0x000C5CC4
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x000C6CE0 File Offset: 0x000C5CE0
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000C6CF0 File Offset: 0x000C5CF0
		public override ECFieldElement Square()
		{
			ulong[] array = Nat256.Create64();
			SecT239Field.Square(this.x, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x000C6D18 File Offset: 0x000C5D18
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x000C6D30 File Offset: 0x000C5D30
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT239FieldElement)x).x;
			ulong[] array3 = ((SecT239FieldElement)y).x;
			ulong[] array4 = Nat256.CreateExt64();
			SecT239Field.SquareAddToExt(array, array4);
			SecT239Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat256.Create64();
			SecT239Field.Reduce(array4, array5);
			return new SecT239FieldElement(array5);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x000C6D88 File Offset: 0x000C5D88
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat256.Create64();
			SecT239Field.SquareN(this.x, pow, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000C6DB4 File Offset: 0x000C5DB4
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat256.Create64();
			SecT239Field.Invert(this.x, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000C6DDC File Offset: 0x000C5DDC
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat256.Create64();
			SecT239Field.Sqrt(this.x, array);
			return new SecT239FieldElement(array);
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x000C6E04 File Offset: 0x000C5E04
		public virtual int Representation
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x000C6E14 File Offset: 0x000C5E14
		public virtual int M
		{
			get
			{
				return 239;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002708 RID: 9992 RVA: 0x000C6E28 File Offset: 0x000C5E28
		public virtual int K1
		{
			get
			{
				return 158;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002709 RID: 9993 RVA: 0x000C6E3C File Offset: 0x000C5E3C
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600270A RID: 9994 RVA: 0x000C6E4C File Offset: 0x000C5E4C
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000C6E5C File Offset: 0x000C5E5C
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT239FieldElement);
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000C6E78 File Offset: 0x000C5E78
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT239FieldElement);
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000C6E94 File Offset: 0x000C5E94
		public virtual bool Equals(SecT239FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq64(this.x, other.x));
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x000C6EC0 File Offset: 0x000C5EC0
		public override int GetHashCode()
		{
			return 23900158 ^ Arrays.GetHashCode(this.x, 0, 4);
		}

		// Token: 0x0400156A RID: 5482
		protected ulong[] x;
	}
}
