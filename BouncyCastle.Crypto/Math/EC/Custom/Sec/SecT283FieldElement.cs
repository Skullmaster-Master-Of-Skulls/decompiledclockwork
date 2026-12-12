using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000521 RID: 1313
	internal class SecT283FieldElement : ECFieldElement
	{
		// Token: 0x0600273D RID: 10045 RVA: 0x000C8168 File Offset: 0x000C7168
		public SecT283FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 283)
			{
				throw new ArgumentException("value invalid for SecT283FieldElement", "x");
			}
			this.x = SecT283Field.FromBigInteger(x);
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x000C81B0 File Offset: 0x000C71B0
		public SecT283FieldElement()
		{
			this.x = Nat320.Create64();
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x000C81D0 File Offset: 0x000C71D0
		protected internal SecT283FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x000C81EC File Offset: 0x000C71EC
		public override bool IsOne
		{
			get
			{
				return Nat320.IsOne64(this.x);
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x000C8204 File Offset: 0x000C7204
		public override bool IsZero
		{
			get
			{
				return Nat320.IsZero64(this.x);
			}
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x000C821C File Offset: 0x000C721C
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x000C823C File Offset: 0x000C723C
		public override BigInteger ToBigInteger()
		{
			return Nat320.ToBigInteger64(this.x);
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x000C8254 File Offset: 0x000C7254
		public override string FieldName
		{
			get
			{
				return "SecT283Field";
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x000C8268 File Offset: 0x000C7268
		public override int FieldSize
		{
			get
			{
				return 283;
			}
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x000C827C File Offset: 0x000C727C
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat320.Create64();
			SecT283Field.Add(this.x, ((SecT283FieldElement)b).x, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x000C82AC File Offset: 0x000C72AC
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat320.Create64();
			SecT283Field.AddOne(this.x, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x000C82D4 File Offset: 0x000C72D4
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x000C82E8 File Offset: 0x000C72E8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat320.Create64();
			SecT283Field.Multiply(this.x, ((SecT283FieldElement)b).x, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x000C8318 File Offset: 0x000C7318
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x000C8330 File Offset: 0x000C7330
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT283FieldElement)b).x;
			ulong[] array3 = ((SecT283FieldElement)x).x;
			ulong[] array4 = ((SecT283FieldElement)y).x;
			ulong[] array5 = Nat.Create64(9);
			SecT283Field.MultiplyAddToExt(array, array2, array5);
			SecT283Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat320.Create64();
			SecT283Field.Reduce(array5, array6);
			return new SecT283FieldElement(array6);
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x000C839C File Offset: 0x000C739C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x000C83B8 File Offset: 0x000C73B8
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x000C83C8 File Offset: 0x000C73C8
		public override ECFieldElement Square()
		{
			ulong[] array = Nat320.Create64();
			SecT283Field.Square(this.x, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x000C83F0 File Offset: 0x000C73F0
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x000C8408 File Offset: 0x000C7408
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT283FieldElement)x).x;
			ulong[] array3 = ((SecT283FieldElement)y).x;
			ulong[] array4 = Nat.Create64(9);
			SecT283Field.SquareAddToExt(array, array4);
			SecT283Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat320.Create64();
			SecT283Field.Reduce(array4, array5);
			return new SecT283FieldElement(array5);
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x000C8464 File Offset: 0x000C7464
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat320.Create64();
			SecT283Field.SquareN(this.x, pow, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x000C8490 File Offset: 0x000C7490
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat320.Create64();
			SecT283Field.Invert(this.x, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x000C84B8 File Offset: 0x000C74B8
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat320.Create64();
			SecT283Field.Sqrt(this.x, array);
			return new SecT283FieldElement(array);
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x000C84E0 File Offset: 0x000C74E0
		public virtual int Representation
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002755 RID: 10069 RVA: 0x000C84F0 File Offset: 0x000C74F0
		public virtual int M
		{
			get
			{
				return 283;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x000C8504 File Offset: 0x000C7504
		public virtual int K1
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x000C8514 File Offset: 0x000C7514
		public virtual int K2
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x000C8524 File Offset: 0x000C7524
		public virtual int K3
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x000C8534 File Offset: 0x000C7534
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT283FieldElement);
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x000C8550 File Offset: 0x000C7550
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT283FieldElement);
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000C856C File Offset: 0x000C756C
		public virtual bool Equals(SecT283FieldElement other)
		{
			return this == other || (other != null && Nat320.Eq64(this.x, other.x));
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x000C8598 File Offset: 0x000C7598
		public override int GetHashCode()
		{
			return 2831275 ^ Arrays.GetHashCode(this.x, 0, 5);
		}

		// Token: 0x04001570 RID: 5488
		protected readonly ulong[] x;
	}
}
