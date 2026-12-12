using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004C6 RID: 1222
	public abstract class ECFieldElement
	{
		// Token: 0x0600219F RID: 8607
		public abstract BigInteger ToBigInteger();

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060021A0 RID: 8608
		public abstract string FieldName { get; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060021A1 RID: 8609
		public abstract int FieldSize { get; }

		// Token: 0x060021A2 RID: 8610
		public abstract ECFieldElement Add(ECFieldElement b);

		// Token: 0x060021A3 RID: 8611
		public abstract ECFieldElement AddOne();

		// Token: 0x060021A4 RID: 8612
		public abstract ECFieldElement Subtract(ECFieldElement b);

		// Token: 0x060021A5 RID: 8613
		public abstract ECFieldElement Multiply(ECFieldElement b);

		// Token: 0x060021A6 RID: 8614
		public abstract ECFieldElement Divide(ECFieldElement b);

		// Token: 0x060021A7 RID: 8615
		public abstract ECFieldElement Negate();

		// Token: 0x060021A8 RID: 8616
		public abstract ECFieldElement Square();

		// Token: 0x060021A9 RID: 8617
		public abstract ECFieldElement Invert();

		// Token: 0x060021AA RID: 8618
		public abstract ECFieldElement Sqrt();

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x000AE6A8 File Offset: 0x000AD6A8
		public virtual int BitLength
		{
			get
			{
				return this.ToBigInteger().BitLength;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x000AE6C0 File Offset: 0x000AD6C0
		public virtual bool IsOne
		{
			get
			{
				return this.BitLength == 1;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060021AD RID: 8621 RVA: 0x000AE6D8 File Offset: 0x000AD6D8
		public virtual bool IsZero
		{
			get
			{
				return 0 == this.ToBigInteger().SignValue;
			}
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000AE6F4 File Offset: 0x000AD6F4
		public virtual ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.Multiply(b).Subtract(x.Multiply(y));
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000AE714 File Offset: 0x000AD714
		public virtual ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.Multiply(b).Add(x.Multiply(y));
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x000AE734 File Offset: 0x000AD734
		public virtual ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.Square().Subtract(x.Multiply(y));
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x000AE754 File Offset: 0x000AD754
		public virtual ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.Square().Add(x.Multiply(y));
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000AE774 File Offset: 0x000AD774
		public virtual ECFieldElement SquarePow(int pow)
		{
			ECFieldElement ecfieldElement = this;
			for (int i = 0; i < pow; i++)
			{
				ecfieldElement = ecfieldElement.Square();
			}
			return ecfieldElement;
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000AE798 File Offset: 0x000AD798
		public virtual bool TestBitZero()
		{
			return this.ToBigInteger().TestBit(0);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x000AE7B4 File Offset: 0x000AD7B4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ECFieldElement);
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x000AE7D0 File Offset: 0x000AD7D0
		public virtual bool Equals(ECFieldElement other)
		{
			return this == other || (other != null && this.ToBigInteger().Equals(other.ToBigInteger()));
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x000AE7FC File Offset: 0x000AD7FC
		public override int GetHashCode()
		{
			return this.ToBigInteger().GetHashCode();
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000AE814 File Offset: 0x000AD814
		public override string ToString()
		{
			return this.ToBigInteger().ToString(16);
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000AE830 File Offset: 0x000AD830
		public virtual byte[] GetEncoded()
		{
			return BigIntegers.AsUnsignedByteArray((this.FieldSize + 7) / 8, this.ToBigInteger());
		}
	}
}
