using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x0200054D RID: 1357
	public class FpFieldElement : ECFieldElement
	{
		// Token: 0x060028E8 RID: 10472 RVA: 0x000CF73C File Offset: 0x000CE73C
		internal static BigInteger CalculateResidue(BigInteger p)
		{
			int bitLength = p.BitLength;
			if (bitLength >= 96)
			{
				BigInteger bigInteger = p.ShiftRight(bitLength - 64);
				if (bigInteger.LongValue == -1L)
				{
					return BigInteger.One.ShiftLeft(bitLength).Subtract(p);
				}
				if ((bitLength & 7) == 0)
				{
					return BigInteger.One.ShiftLeft(bitLength << 1).Divide(p).Negate();
				}
			}
			return null;
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x000CF79C File Offset: 0x000CE79C
		[Obsolete("Use ECCurve.FromBigInteger to construct field elements")]
		public FpFieldElement(BigInteger q, BigInteger x)
			: this(q, FpFieldElement.CalculateResidue(q), x)
		{
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x000CF7B8 File Offset: 0x000CE7B8
		internal FpFieldElement(BigInteger q, BigInteger r, BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(q) >= 0)
			{
				throw new ArgumentException("value invalid in Fp field element", "x");
			}
			this.q = q;
			this.r = r;
			this.x = x;
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x000CF808 File Offset: 0x000CE808
		public override BigInteger ToBigInteger()
		{
			return this.x;
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060028EC RID: 10476 RVA: 0x000CF81C File Offset: 0x000CE81C
		public override string FieldName
		{
			get
			{
				return "Fp";
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060028ED RID: 10477 RVA: 0x000CF830 File Offset: 0x000CE830
		public override int FieldSize
		{
			get
			{
				return this.q.BitLength;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060028EE RID: 10478 RVA: 0x000CF848 File Offset: 0x000CE848
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x000CF85C File Offset: 0x000CE85C
		public override ECFieldElement Add(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModAdd(this.x, b.ToBigInteger()));
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000CF88C File Offset: 0x000CE88C
		public override ECFieldElement AddOne()
		{
			BigInteger bigInteger = this.x.Add(BigInteger.One);
			if (bigInteger.CompareTo(this.q) == 0)
			{
				bigInteger = BigInteger.Zero;
			}
			return new FpFieldElement(this.q, this.r, bigInteger);
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000CF8D0 File Offset: 0x000CE8D0
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModSubtract(this.x, b.ToBigInteger()));
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000CF900 File Offset: 0x000CE900
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModMult(this.x, b.ToBigInteger()));
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000CF930 File Offset: 0x000CE930
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger bigInteger2 = b.ToBigInteger();
			BigInteger bigInteger3 = x.ToBigInteger();
			BigInteger bigInteger4 = y.ToBigInteger();
			BigInteger bigInteger5 = bigInteger.Multiply(bigInteger2);
			BigInteger bigInteger6 = bigInteger3.Multiply(bigInteger4);
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger5.Subtract(bigInteger6)));
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x000CF98C File Offset: 0x000CE98C
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger bigInteger2 = b.ToBigInteger();
			BigInteger bigInteger3 = x.ToBigInteger();
			BigInteger bigInteger4 = y.ToBigInteger();
			BigInteger bigInteger5 = bigInteger.Multiply(bigInteger2);
			BigInteger bigInteger6 = bigInteger3.Multiply(bigInteger4);
			BigInteger bigInteger7 = bigInteger5.Add(bigInteger6);
			if (this.r != null && this.r.SignValue < 0 && bigInteger7.BitLength > this.q.BitLength << 1)
			{
				bigInteger7 = bigInteger7.Subtract(this.q.ShiftLeft(this.q.BitLength));
			}
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger7));
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x000CFA38 File Offset: 0x000CEA38
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return new FpFieldElement(this.q, this.r, this.ModMult(this.x, this.ModInverse(b.ToBigInteger())));
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x000CFA70 File Offset: 0x000CEA70
		public override ECFieldElement Negate()
		{
			if (this.x.SignValue != 0)
			{
				return new FpFieldElement(this.q, this.r, this.q.Subtract(this.x));
			}
			return this;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x000CFAB0 File Offset: 0x000CEAB0
		public override ECFieldElement Square()
		{
			return new FpFieldElement(this.q, this.r, this.ModMult(this.x, this.x));
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000CFAE0 File Offset: 0x000CEAE0
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger bigInteger2 = x.ToBigInteger();
			BigInteger bigInteger3 = y.ToBigInteger();
			BigInteger bigInteger4 = bigInteger.Multiply(bigInteger);
			BigInteger bigInteger5 = bigInteger2.Multiply(bigInteger3);
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger4.Subtract(bigInteger5)));
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x000CFB34 File Offset: 0x000CEB34
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			BigInteger bigInteger = this.x;
			BigInteger bigInteger2 = x.ToBigInteger();
			BigInteger bigInteger3 = y.ToBigInteger();
			BigInteger bigInteger4 = bigInteger.Multiply(bigInteger);
			BigInteger bigInteger5 = bigInteger2.Multiply(bigInteger3);
			BigInteger bigInteger6 = bigInteger4.Add(bigInteger5);
			if (this.r != null && this.r.SignValue < 0 && bigInteger6.BitLength > this.q.BitLength << 1)
			{
				bigInteger6 = bigInteger6.Subtract(this.q.ShiftLeft(this.q.BitLength));
			}
			return new FpFieldElement(this.q, this.r, this.ModReduce(bigInteger6));
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x000CFBD8 File Offset: 0x000CEBD8
		public override ECFieldElement Invert()
		{
			return new FpFieldElement(this.q, this.r, this.ModInverse(this.x));
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x000CFC04 File Offset: 0x000CEC04
		public override ECFieldElement Sqrt()
		{
			if (this.IsZero || this.IsOne)
			{
				return this;
			}
			if (!this.q.TestBit(0))
			{
				throw Platform.CreateNotImplementedException("even value of q");
			}
			if (this.q.TestBit(1))
			{
				BigInteger bigInteger = this.q.ShiftRight(2).Add(BigInteger.One);
				return this.CheckSqrt(new FpFieldElement(this.q, this.r, this.x.ModPow(bigInteger, this.q)));
			}
			if (this.q.TestBit(2))
			{
				BigInteger bigInteger2 = this.x.ModPow(this.q.ShiftRight(3), this.q);
				BigInteger bigInteger3 = this.ModMult(bigInteger2, this.x);
				BigInteger bigInteger4 = this.ModMult(bigInteger3, bigInteger2);
				if (bigInteger4.Equals(BigInteger.One))
				{
					return this.CheckSqrt(new FpFieldElement(this.q, this.r, bigInteger3));
				}
				BigInteger bigInteger5 = BigInteger.Two.ModPow(this.q.ShiftRight(2), this.q);
				BigInteger bigInteger6 = this.ModMult(bigInteger3, bigInteger5);
				return this.CheckSqrt(new FpFieldElement(this.q, this.r, bigInteger6));
			}
			else
			{
				BigInteger bigInteger7 = this.q.ShiftRight(1);
				if (!this.x.ModPow(bigInteger7, this.q).Equals(BigInteger.One))
				{
					return null;
				}
				BigInteger bigInteger8 = this.x;
				BigInteger bigInteger9 = this.ModDouble(this.ModDouble(bigInteger8));
				BigInteger bigInteger10 = bigInteger7.Add(BigInteger.One);
				BigInteger bigInteger11 = this.q.Subtract(BigInteger.One);
				BigInteger bigInteger14;
				for (;;)
				{
					BigInteger bigInteger12 = BigInteger.Arbitrary(this.q.BitLength);
					if (bigInteger12.CompareTo(this.q) < 0 && this.ModReduce(bigInteger12.Multiply(bigInteger12).Subtract(bigInteger9)).ModPow(bigInteger7, this.q).Equals(bigInteger11))
					{
						BigInteger[] array = this.LucasSequence(bigInteger12, bigInteger8, bigInteger10);
						BigInteger bigInteger13 = array[0];
						bigInteger14 = array[1];
						if (this.ModMult(bigInteger14, bigInteger14).Equals(bigInteger9))
						{
							break;
						}
						if (!bigInteger13.Equals(BigInteger.One) && !bigInteger13.Equals(bigInteger11))
						{
							goto Block_11;
						}
					}
				}
				return new FpFieldElement(this.q, this.r, this.ModHalfAbs(bigInteger14));
				Block_11:
				return null;
			}
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x000CFE58 File Offset: 0x000CEE58
		private ECFieldElement CheckSqrt(ECFieldElement z)
		{
			if (!z.Square().Equals(this))
			{
				return null;
			}
			return z;
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x000CFE78 File Offset: 0x000CEE78
		private BigInteger[] LucasSequence(BigInteger P, BigInteger Q, BigInteger k)
		{
			int bitLength = k.BitLength;
			int lowestSetBit = k.GetLowestSetBit();
			BigInteger bigInteger = BigInteger.One;
			BigInteger bigInteger2 = BigInteger.Two;
			BigInteger bigInteger3 = P;
			BigInteger bigInteger4 = BigInteger.One;
			BigInteger bigInteger5 = BigInteger.One;
			for (int i = bitLength - 1; i >= lowestSetBit + 1; i--)
			{
				bigInteger4 = this.ModMult(bigInteger4, bigInteger5);
				if (k.TestBit(i))
				{
					bigInteger5 = this.ModMult(bigInteger4, Q);
					bigInteger = this.ModMult(bigInteger, bigInteger3);
					bigInteger2 = this.ModReduce(bigInteger3.Multiply(bigInteger2).Subtract(P.Multiply(bigInteger4)));
					bigInteger3 = this.ModReduce(bigInteger3.Multiply(bigInteger3).Subtract(bigInteger5.ShiftLeft(1)));
				}
				else
				{
					bigInteger5 = bigInteger4;
					bigInteger = this.ModReduce(bigInteger.Multiply(bigInteger2).Subtract(bigInteger4));
					bigInteger3 = this.ModReduce(bigInteger3.Multiply(bigInteger2).Subtract(P.Multiply(bigInteger4)));
					bigInteger2 = this.ModReduce(bigInteger2.Multiply(bigInteger2).Subtract(bigInteger4.ShiftLeft(1)));
				}
			}
			bigInteger4 = this.ModMult(bigInteger4, bigInteger5);
			bigInteger5 = this.ModMult(bigInteger4, Q);
			bigInteger = this.ModReduce(bigInteger.Multiply(bigInteger2).Subtract(bigInteger4));
			bigInteger2 = this.ModReduce(bigInteger3.Multiply(bigInteger2).Subtract(P.Multiply(bigInteger4)));
			bigInteger4 = this.ModMult(bigInteger4, bigInteger5);
			for (int j = 1; j <= lowestSetBit; j++)
			{
				bigInteger = this.ModMult(bigInteger, bigInteger2);
				bigInteger2 = this.ModReduce(bigInteger2.Multiply(bigInteger2).Subtract(bigInteger4.ShiftLeft(1)));
				bigInteger4 = this.ModMult(bigInteger4, bigInteger4);
			}
			return new BigInteger[] { bigInteger, bigInteger2 };
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x000D002C File Offset: 0x000CF02C
		protected virtual BigInteger ModAdd(BigInteger x1, BigInteger x2)
		{
			BigInteger bigInteger = x1.Add(x2);
			if (bigInteger.CompareTo(this.q) >= 0)
			{
				bigInteger = bigInteger.Subtract(this.q);
			}
			return bigInteger;
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x000D0060 File Offset: 0x000CF060
		protected virtual BigInteger ModDouble(BigInteger x)
		{
			BigInteger bigInteger = x.ShiftLeft(1);
			if (bigInteger.CompareTo(this.q) >= 0)
			{
				bigInteger = bigInteger.Subtract(this.q);
			}
			return bigInteger;
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x000D0094 File Offset: 0x000CF094
		protected virtual BigInteger ModHalf(BigInteger x)
		{
			if (x.TestBit(0))
			{
				x = this.q.Add(x);
			}
			return x.ShiftRight(1);
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x000D00C0 File Offset: 0x000CF0C0
		protected virtual BigInteger ModHalfAbs(BigInteger x)
		{
			if (x.TestBit(0))
			{
				x = this.q.Subtract(x);
			}
			return x.ShiftRight(1);
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x000D00EC File Offset: 0x000CF0EC
		protected virtual BigInteger ModInverse(BigInteger x)
		{
			int fieldSize = this.FieldSize;
			int num = fieldSize + 31 >> 5;
			uint[] array = Nat.FromBigInteger(fieldSize, this.q);
			uint[] array2 = Nat.FromBigInteger(fieldSize, x);
			uint[] array3 = Nat.Create(num);
			Mod.Invert(array, array2, array3);
			return Nat.ToBigInteger(num, array3);
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000D0138 File Offset: 0x000CF138
		protected virtual BigInteger ModMult(BigInteger x1, BigInteger x2)
		{
			return this.ModReduce(x1.Multiply(x2));
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000D0154 File Offset: 0x000CF154
		protected virtual BigInteger ModReduce(BigInteger x)
		{
			if (this.r == null)
			{
				x = x.Mod(this.q);
			}
			else
			{
				bool flag = x.SignValue < 0;
				if (flag)
				{
					x = x.Abs();
				}
				int bitLength = this.q.BitLength;
				if (this.r.SignValue > 0)
				{
					BigInteger bigInteger = BigInteger.One.ShiftLeft(bitLength);
					bool flag2 = this.r.Equals(BigInteger.One);
					while (x.BitLength > bitLength + 1)
					{
						BigInteger bigInteger2 = x.ShiftRight(bitLength);
						BigInteger bigInteger3 = x.Remainder(bigInteger);
						if (!flag2)
						{
							bigInteger2 = bigInteger2.Multiply(this.r);
						}
						x = bigInteger2.Add(bigInteger3);
					}
				}
				else
				{
					int num = ((bitLength - 1) & 31) + 1;
					BigInteger bigInteger4 = this.r.Negate();
					BigInteger bigInteger5 = bigInteger4.Multiply(x.ShiftRight(bitLength - num));
					BigInteger bigInteger6 = bigInteger5.ShiftRight(bitLength + num);
					BigInteger bigInteger7 = bigInteger6.Multiply(this.q);
					BigInteger bigInteger8 = BigInteger.One.ShiftLeft(bitLength + num);
					bigInteger7 = bigInteger7.Remainder(bigInteger8);
					x = x.Remainder(bigInteger8);
					x = x.Subtract(bigInteger7);
					if (x.SignValue < 0)
					{
						x = x.Add(bigInteger8);
					}
				}
				while (x.CompareTo(this.q) >= 0)
				{
					x = x.Subtract(this.q);
				}
				if (flag && x.SignValue != 0)
				{
					x = this.q.Subtract(x);
				}
			}
			return x;
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000D02CC File Offset: 0x000CF2CC
		protected virtual BigInteger ModSubtract(BigInteger x1, BigInteger x2)
		{
			BigInteger bigInteger = x1.Subtract(x2);
			if (bigInteger.SignValue < 0)
			{
				bigInteger = bigInteger.Add(this.q);
			}
			return bigInteger;
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000D02F8 File Offset: 0x000CF2F8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			FpFieldElement fpFieldElement = obj as FpFieldElement;
			return fpFieldElement != null && this.Equals(fpFieldElement);
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000D0320 File Offset: 0x000CF320
		public virtual bool Equals(FpFieldElement other)
		{
			return this.q.Equals(other.q) && base.Equals(other);
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000D034C File Offset: 0x000CF34C
		public override int GetHashCode()
		{
			return this.q.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x040015AB RID: 5547
		private readonly BigInteger q;

		// Token: 0x040015AC RID: 5548
		private readonly BigInteger r;

		// Token: 0x040015AD RID: 5549
		private readonly BigInteger x;
	}
}
