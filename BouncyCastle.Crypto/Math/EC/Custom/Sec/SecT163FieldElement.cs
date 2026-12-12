using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000509 RID: 1289
	internal class SecT163FieldElement : ECFieldElement
	{
		// Token: 0x060025A9 RID: 9641 RVA: 0x000C0B28 File Offset: 0x000BFB28
		public SecT163FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 163)
			{
				throw new ArgumentException("value invalid for SecT163FieldElement", "x");
			}
			this.x = SecT163Field.FromBigInteger(x);
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x000C0B70 File Offset: 0x000BFB70
		public SecT163FieldElement()
		{
			this.x = Nat192.Create64();
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x000C0B90 File Offset: 0x000BFB90
		protected internal SecT163FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x000C0BAC File Offset: 0x000BFBAC
		public override bool IsOne
		{
			get
			{
				return Nat192.IsOne64(this.x);
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x000C0BC4 File Offset: 0x000BFBC4
		public override bool IsZero
		{
			get
			{
				return Nat192.IsZero64(this.x);
			}
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000C0BDC File Offset: 0x000BFBDC
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x000C0BFC File Offset: 0x000BFBFC
		public override BigInteger ToBigInteger()
		{
			return Nat192.ToBigInteger64(this.x);
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x000C0C14 File Offset: 0x000BFC14
		public override string FieldName
		{
			get
			{
				return "SecT163Field";
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x000C0C28 File Offset: 0x000BFC28
		public override int FieldSize
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000C0C3C File Offset: 0x000BFC3C
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat192.Create64();
			SecT163Field.Add(this.x, ((SecT163FieldElement)b).x, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x000C0C6C File Offset: 0x000BFC6C
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat192.Create64();
			SecT163Field.AddOne(this.x, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x000C0C94 File Offset: 0x000BFC94
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x000C0CA8 File Offset: 0x000BFCA8
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat192.Create64();
			SecT163Field.Multiply(this.x, ((SecT163FieldElement)b).x, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000C0CD8 File Offset: 0x000BFCD8
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x000C0CF0 File Offset: 0x000BFCF0
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT163FieldElement)b).x;
			ulong[] array3 = ((SecT163FieldElement)x).x;
			ulong[] array4 = ((SecT163FieldElement)y).x;
			ulong[] array5 = Nat192.CreateExt64();
			SecT163Field.MultiplyAddToExt(array, array2, array5);
			SecT163Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat192.Create64();
			SecT163Field.Reduce(array5, array6);
			return new SecT163FieldElement(array6);
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000C0D58 File Offset: 0x000BFD58
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x000C0D74 File Offset: 0x000BFD74
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x000C0D84 File Offset: 0x000BFD84
		public override ECFieldElement Square()
		{
			ulong[] array = Nat192.Create64();
			SecT163Field.Square(this.x, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x000C0DAC File Offset: 0x000BFDAC
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000C0DC4 File Offset: 0x000BFDC4
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT163FieldElement)x).x;
			ulong[] array3 = ((SecT163FieldElement)y).x;
			ulong[] array4 = Nat192.CreateExt64();
			SecT163Field.SquareAddToExt(array, array4);
			SecT163Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat192.Create64();
			SecT163Field.Reduce(array4, array5);
			return new SecT163FieldElement(array5);
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x000C0E1C File Offset: 0x000BFE1C
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat192.Create64();
			SecT163Field.SquareN(this.x, pow, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x000C0E48 File Offset: 0x000BFE48
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat192.Create64();
			SecT163Field.Invert(this.x, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000C0E70 File Offset: 0x000BFE70
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat192.Create64();
			SecT163Field.Sqrt(this.x, array);
			return new SecT163FieldElement(array);
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x000C0E98 File Offset: 0x000BFE98
		public virtual int Representation
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x000C0EA8 File Offset: 0x000BFEA8
		public virtual int M
		{
			get
			{
				return 163;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x000C0EBC File Offset: 0x000BFEBC
		public virtual int K1
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x000C0ECC File Offset: 0x000BFECC
		public virtual int K2
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x000C0EDC File Offset: 0x000BFEDC
		public virtual int K3
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000C0EEC File Offset: 0x000BFEEC
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT163FieldElement);
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000C0F08 File Offset: 0x000BFF08
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT163FieldElement);
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000C0F24 File Offset: 0x000BFF24
		public virtual bool Equals(SecT163FieldElement other)
		{
			return this == other || (other != null && Nat192.Eq64(this.x, other.x));
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000C0F50 File Offset: 0x000BFF50
		public override int GetHashCode()
		{
			return 163763 ^ Arrays.GetHashCode(this.x, 0, 3);
		}

		// Token: 0x04001553 RID: 5459
		protected readonly ulong[] x;
	}
}
