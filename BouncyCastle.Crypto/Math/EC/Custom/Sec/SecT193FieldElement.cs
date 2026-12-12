using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000511 RID: 1297
	internal class SecT193FieldElement : ECFieldElement
	{
		// Token: 0x06002626 RID: 9766 RVA: 0x000C2F5C File Offset: 0x000C1F5C
		public SecT193FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 193)
			{
				throw new ArgumentException("value invalid for SecT193FieldElement", "x");
			}
			this.x = SecT193Field.FromBigInteger(x);
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000C2FA4 File Offset: 0x000C1FA4
		public SecT193FieldElement()
		{
			this.x = Nat256.Create64();
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x000C2FC4 File Offset: 0x000C1FC4
		protected internal SecT193FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06002629 RID: 9769 RVA: 0x000C2FE0 File Offset: 0x000C1FE0
		public override bool IsOne
		{
			get
			{
				return Nat256.IsOne64(this.x);
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x000C2FF8 File Offset: 0x000C1FF8
		public override bool IsZero
		{
			get
			{
				return Nat256.IsZero64(this.x);
			}
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000C3010 File Offset: 0x000C2010
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000C3030 File Offset: 0x000C2030
		public override BigInteger ToBigInteger()
		{
			return Nat256.ToBigInteger64(this.x);
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x000C3048 File Offset: 0x000C2048
		public override string FieldName
		{
			get
			{
				return "SecT193Field";
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x000C305C File Offset: 0x000C205C
		public override int FieldSize
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000C3070 File Offset: 0x000C2070
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat256.Create64();
			SecT193Field.Add(this.x, ((SecT193FieldElement)b).x, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000C30A0 File Offset: 0x000C20A0
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat256.Create64();
			SecT193Field.AddOne(this.x, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000C30C8 File Offset: 0x000C20C8
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000C30DC File Offset: 0x000C20DC
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat256.Create64();
			SecT193Field.Multiply(this.x, ((SecT193FieldElement)b).x, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x000C310C File Offset: 0x000C210C
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x000C3124 File Offset: 0x000C2124
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT193FieldElement)b).x;
			ulong[] array3 = ((SecT193FieldElement)x).x;
			ulong[] array4 = ((SecT193FieldElement)y).x;
			ulong[] array5 = Nat256.CreateExt64();
			SecT193Field.MultiplyAddToExt(array, array2, array5);
			SecT193Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat256.Create64();
			SecT193Field.Reduce(array5, array6);
			return new SecT193FieldElement(array6);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x000C318C File Offset: 0x000C218C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x000C31A8 File Offset: 0x000C21A8
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x000C31B8 File Offset: 0x000C21B8
		public override ECFieldElement Square()
		{
			ulong[] array = Nat256.Create64();
			SecT193Field.Square(this.x, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000C31E0 File Offset: 0x000C21E0
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x000C31F8 File Offset: 0x000C21F8
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT193FieldElement)x).x;
			ulong[] array3 = ((SecT193FieldElement)y).x;
			ulong[] array4 = Nat256.CreateExt64();
			SecT193Field.SquareAddToExt(array, array4);
			SecT193Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat256.Create64();
			SecT193Field.Reduce(array4, array5);
			return new SecT193FieldElement(array5);
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x000C3250 File Offset: 0x000C2250
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat256.Create64();
			SecT193Field.SquareN(this.x, pow, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x000C327C File Offset: 0x000C227C
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat256.Create64();
			SecT193Field.Invert(this.x, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000C32A4 File Offset: 0x000C22A4
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat256.Create64();
			SecT193Field.Sqrt(this.x, array);
			return new SecT193FieldElement(array);
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x000C32CC File Offset: 0x000C22CC
		public virtual int Representation
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000C32DC File Offset: 0x000C22DC
		public virtual int M
		{
			get
			{
				return 193;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x0600263F RID: 9791 RVA: 0x000C32F0 File Offset: 0x000C22F0
		public virtual int K1
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x000C3300 File Offset: 0x000C2300
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002641 RID: 9793 RVA: 0x000C3310 File Offset: 0x000C2310
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x000C3320 File Offset: 0x000C2320
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT193FieldElement);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x000C333C File Offset: 0x000C233C
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT193FieldElement);
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x000C3358 File Offset: 0x000C2358
		public virtual bool Equals(SecT193FieldElement other)
		{
			return this == other || (other != null && Nat256.Eq64(this.x, other.x));
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000C3384 File Offset: 0x000C2384
		public override int GetHashCode()
		{
			return 1930015 ^ Arrays.GetHashCode(this.x, 0, 4);
		}

		// Token: 0x0400155C RID: 5468
		protected readonly ulong[] x;
	}
}
