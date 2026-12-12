using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000503 RID: 1283
	internal class SecT131FieldElement : ECFieldElement
	{
		// Token: 0x06002545 RID: 9541 RVA: 0x000BED88 File Offset: 0x000BDD88
		public SecT131FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 131)
			{
				throw new ArgumentException("value invalid for SecT131FieldElement", "x");
			}
			this.x = SecT131Field.FromBigInteger(x);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000BEDD0 File Offset: 0x000BDDD0
		public SecT131FieldElement()
		{
			this.x = Nat192.Create64();
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x000BEDF0 File Offset: 0x000BDDF0
		protected internal SecT131FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x000BEE0C File Offset: 0x000BDE0C
		public override bool IsOne
		{
			get
			{
				return Nat192.IsOne64(this.x);
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000BEE24 File Offset: 0x000BDE24
		public override bool IsZero
		{
			get
			{
				return Nat192.IsZero64(this.x);
			}
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x000BEE3C File Offset: 0x000BDE3C
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x000BEE5C File Offset: 0x000BDE5C
		public override BigInteger ToBigInteger()
		{
			return Nat192.ToBigInteger64(this.x);
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x000BEE74 File Offset: 0x000BDE74
		public override string FieldName
		{
			get
			{
				return "SecT131Field";
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x000BEE88 File Offset: 0x000BDE88
		public override int FieldSize
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000BEE9C File Offset: 0x000BDE9C
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat192.Create64();
			SecT131Field.Add(this.x, ((SecT131FieldElement)b).x, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x000BEECC File Offset: 0x000BDECC
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat192.Create64();
			SecT131Field.AddOne(this.x, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x000BEEF4 File Offset: 0x000BDEF4
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x000BEF08 File Offset: 0x000BDF08
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat192.Create64();
			SecT131Field.Multiply(this.x, ((SecT131FieldElement)b).x, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x000BEF38 File Offset: 0x000BDF38
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x000BEF50 File Offset: 0x000BDF50
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT131FieldElement)b).x;
			ulong[] array3 = ((SecT131FieldElement)x).x;
			ulong[] array4 = ((SecT131FieldElement)y).x;
			ulong[] array5 = Nat.Create64(5);
			SecT131Field.MultiplyAddToExt(array, array2, array5);
			SecT131Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat192.Create64();
			SecT131Field.Reduce(array5, array6);
			return new SecT131FieldElement(array6);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x000BEFBC File Offset: 0x000BDFBC
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x000BEFD8 File Offset: 0x000BDFD8
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x000BEFE8 File Offset: 0x000BDFE8
		public override ECFieldElement Square()
		{
			ulong[] array = Nat192.Create64();
			SecT131Field.Square(this.x, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000BF010 File Offset: 0x000BE010
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x000BF028 File Offset: 0x000BE028
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT131FieldElement)x).x;
			ulong[] array3 = ((SecT131FieldElement)y).x;
			ulong[] array4 = Nat.Create64(5);
			SecT131Field.SquareAddToExt(array, array4);
			SecT131Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat192.Create64();
			SecT131Field.Reduce(array4, array5);
			return new SecT131FieldElement(array5);
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000BF080 File Offset: 0x000BE080
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat192.Create64();
			SecT131Field.SquareN(this.x, pow, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000BF0AC File Offset: 0x000BE0AC
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat192.Create64();
			SecT131Field.Invert(this.x, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x000BF0D4 File Offset: 0x000BE0D4
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat192.Create64();
			SecT131Field.Sqrt(this.x, array);
			return new SecT131FieldElement(array);
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x000BF0FC File Offset: 0x000BE0FC
		public virtual int Representation
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600255D RID: 9565 RVA: 0x000BF10C File Offset: 0x000BE10C
		public virtual int M
		{
			get
			{
				return 131;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x000BF120 File Offset: 0x000BE120
		public virtual int K1
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600255F RID: 9567 RVA: 0x000BF130 File Offset: 0x000BE130
		public virtual int K2
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x000BF140 File Offset: 0x000BE140
		public virtual int K3
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000BF150 File Offset: 0x000BE150
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT131FieldElement);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000BF16C File Offset: 0x000BE16C
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT131FieldElement);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000BF188 File Offset: 0x000BE188
		public virtual bool Equals(SecT131FieldElement other)
		{
			return this == other || (other != null && Nat192.Eq64(this.x, other.x));
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000BF1B4 File Offset: 0x000BE1B4
		public override int GetHashCode()
		{
			return 131832 ^ Arrays.GetHashCode(this.x, 0, 3);
		}

		// Token: 0x0400154B RID: 5451
		protected readonly ulong[] x;
	}
}
