using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x0200054E RID: 1358
	public class F2mFieldElement : ECFieldElement
	{
		// Token: 0x06002909 RID: 10505 RVA: 0x000D036C File Offset: 0x000CF36C
		public F2mFieldElement(int m, int k1, int k2, int k3, BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > m)
			{
				throw new ArgumentException("value invalid in F2m field element", "x");
			}
			if (k2 == 0 && k3 == 0)
			{
				this.representation = 2;
				this.ks = new int[] { k1 };
			}
			else
			{
				if (k2 >= k3)
				{
					throw new ArgumentException("k2 must be smaller than k3");
				}
				if (k2 <= 0)
				{
					throw new ArgumentException("k2 must be larger than 0");
				}
				this.representation = 3;
				this.ks = new int[] { k1, k2, k3 };
			}
			this.m = m;
			this.x = new LongArray(x);
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x000D0420 File Offset: 0x000CF420
		public F2mFieldElement(int m, int k, BigInteger x)
			: this(m, k, 0, 0, x)
		{
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x000D0438 File Offset: 0x000CF438
		private F2mFieldElement(int m, int[] ks, LongArray x)
		{
			this.m = m;
			this.representation = ((ks.Length == 1) ? 2 : 3);
			this.ks = ks;
			this.x = x;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600290C RID: 10508 RVA: 0x000D0470 File Offset: 0x000CF470
		public override int BitLength
		{
			get
			{
				return this.x.Degree();
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600290D RID: 10509 RVA: 0x000D0488 File Offset: 0x000CF488
		public override bool IsOne
		{
			get
			{
				return this.x.IsOne();
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600290E RID: 10510 RVA: 0x000D04A0 File Offset: 0x000CF4A0
		public override bool IsZero
		{
			get
			{
				return this.x.IsZero();
			}
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x000D04B8 File Offset: 0x000CF4B8
		public override bool TestBitZero()
		{
			return this.x.TestBitZero();
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000D04D0 File Offset: 0x000CF4D0
		public override BigInteger ToBigInteger()
		{
			return this.x.ToBigInteger();
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002911 RID: 10513 RVA: 0x000D04E8 File Offset: 0x000CF4E8
		public override string FieldName
		{
			get
			{
				return "F2m";
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x000D04FC File Offset: 0x000CF4FC
		public override int FieldSize
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000D0510 File Offset: 0x000CF510
		public static void CheckFieldElements(ECFieldElement a, ECFieldElement b)
		{
			if (!(a is F2mFieldElement) || !(b is F2mFieldElement))
			{
				throw new ArgumentException("Field elements are not both instances of F2mFieldElement");
			}
			F2mFieldElement f2mFieldElement = (F2mFieldElement)a;
			F2mFieldElement f2mFieldElement2 = (F2mFieldElement)b;
			if (f2mFieldElement.representation != f2mFieldElement2.representation)
			{
				throw new ArgumentException("One of the F2m field elements has incorrect representation");
			}
			if (f2mFieldElement.m != f2mFieldElement2.m || !Arrays.AreEqual(f2mFieldElement.ks, f2mFieldElement2.ks))
			{
				throw new ArgumentException("Field elements are not elements of the same field F2m");
			}
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x000D058C File Offset: 0x000CF58C
		public override ECFieldElement Add(ECFieldElement b)
		{
			LongArray longArray = this.x.Copy();
			F2mFieldElement f2mFieldElement = (F2mFieldElement)b;
			longArray.AddShiftedByWords(f2mFieldElement.x, 0);
			return new F2mFieldElement(this.m, this.ks, longArray);
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x000D05CC File Offset: 0x000CF5CC
		public override ECFieldElement AddOne()
		{
			return new F2mFieldElement(this.m, this.ks, this.x.AddOne());
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000D05F8 File Offset: 0x000CF5F8
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000D060C File Offset: 0x000CF60C
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			return new F2mFieldElement(this.m, this.ks, this.x.ModMultiply(((F2mFieldElement)b).x, this.m, this.ks));
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000D064C File Offset: 0x000CF64C
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x000D0664 File Offset: 0x000CF664
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			LongArray longArray = this.x;
			LongArray longArray2 = ((F2mFieldElement)b).x;
			LongArray longArray3 = ((F2mFieldElement)x).x;
			LongArray longArray4 = ((F2mFieldElement)y).x;
			LongArray longArray5 = longArray.Multiply(longArray2, this.m, this.ks);
			LongArray longArray6 = longArray3.Multiply(longArray4, this.m, this.ks);
			if (longArray5 == longArray || longArray5 == longArray2)
			{
				longArray5 = longArray5.Copy();
			}
			longArray5.AddShiftedByWords(longArray6, 0);
			longArray5.Reduce(this.m, this.ks);
			return new F2mFieldElement(this.m, this.ks, longArray5);
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x000D070C File Offset: 0x000CF70C
		public override ECFieldElement Divide(ECFieldElement b)
		{
			ECFieldElement ecfieldElement = b.Invert();
			return this.Multiply(ecfieldElement);
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000D0728 File Offset: 0x000CF728
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000D0738 File Offset: 0x000CF738
		public override ECFieldElement Square()
		{
			return new F2mFieldElement(this.m, this.ks, this.x.ModSquare(this.m, this.ks));
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000D0770 File Offset: 0x000CF770
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000D0788 File Offset: 0x000CF788
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			LongArray longArray = this.x;
			LongArray longArray2 = ((F2mFieldElement)x).x;
			LongArray longArray3 = ((F2mFieldElement)y).x;
			LongArray longArray4 = longArray.Square(this.m, this.ks);
			LongArray longArray5 = longArray2.Multiply(longArray3, this.m, this.ks);
			if (longArray4 == longArray)
			{
				longArray4 = longArray4.Copy();
			}
			longArray4.AddShiftedByWords(longArray5, 0);
			longArray4.Reduce(this.m, this.ks);
			return new F2mFieldElement(this.m, this.ks, longArray4);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000D0814 File Offset: 0x000CF814
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow >= 1)
			{
				return new F2mFieldElement(this.m, this.ks, this.x.ModSquareN(pow, this.m, this.ks));
			}
			return this;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000D0850 File Offset: 0x000CF850
		public override ECFieldElement Invert()
		{
			return new F2mFieldElement(this.m, this.ks, this.x.ModInverse(this.m, this.ks));
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000D0888 File Offset: 0x000CF888
		public override ECFieldElement Sqrt()
		{
			if (!this.x.IsZero() && !this.x.IsOne())
			{
				return this.SquarePow(this.m - 1);
			}
			return this;
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06002922 RID: 10530 RVA: 0x000D08C0 File Offset: 0x000CF8C0
		public int Representation
		{
			get
			{
				return this.representation;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002923 RID: 10531 RVA: 0x000D08D4 File Offset: 0x000CF8D4
		public int M
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x000D08E8 File Offset: 0x000CF8E8
		public int K1
		{
			get
			{
				return this.ks[0];
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06002925 RID: 10533 RVA: 0x000D0900 File Offset: 0x000CF900
		public int K2
		{
			get
			{
				if (this.ks.Length < 2)
				{
					return 0;
				}
				return this.ks[1];
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06002926 RID: 10534 RVA: 0x000D0924 File Offset: 0x000CF924
		public int K3
		{
			get
			{
				if (this.ks.Length < 3)
				{
					return 0;
				}
				return this.ks[2];
			}
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x000D0948 File Offset: 0x000CF948
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			F2mFieldElement f2mFieldElement = obj as F2mFieldElement;
			return f2mFieldElement != null && this.Equals(f2mFieldElement);
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x000D0970 File Offset: 0x000CF970
		public virtual bool Equals(F2mFieldElement other)
		{
			return this.m == other.m && this.representation == other.representation && Arrays.AreEqual(this.ks, other.ks) && this.x.Equals(other.x);
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x000D09C0 File Offset: 0x000CF9C0
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ this.m ^ Arrays.GetHashCode(this.ks);
		}

		// Token: 0x040015AE RID: 5550
		public const int Gnb = 1;

		// Token: 0x040015AF RID: 5551
		public const int Tpb = 2;

		// Token: 0x040015B0 RID: 5552
		public const int Ppb = 3;

		// Token: 0x040015B1 RID: 5553
		private int representation;

		// Token: 0x040015B2 RID: 5554
		private int m;

		// Token: 0x040015B3 RID: 5555
		private int[] ks;

		// Token: 0x040015B4 RID: 5556
		private LongArray x;
	}
}
