using System;
using System.Text;

namespace Org.BouncyCastle.Math.EC.Abc
{
	// Token: 0x020004BE RID: 1214
	internal class SimpleBigDecimal
	{
		// Token: 0x06002123 RID: 8483 RVA: 0x000AC598 File Offset: 0x000AB598
		public static SimpleBigDecimal GetInstance(BigInteger val, int scale)
		{
			return new SimpleBigDecimal(val.ShiftLeft(scale), scale);
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000AC5B4 File Offset: 0x000AB5B4
		public SimpleBigDecimal(BigInteger bigInt, int scale)
		{
			if (scale < 0)
			{
				throw new ArgumentException("scale may not be negative");
			}
			this.bigInt = bigInt;
			this.scale = scale;
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000AC5E4 File Offset: 0x000AB5E4
		private SimpleBigDecimal(SimpleBigDecimal limBigDec)
		{
			this.bigInt = limBigDec.bigInt;
			this.scale = limBigDec.scale;
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000AC610 File Offset: 0x000AB610
		private void CheckScale(SimpleBigDecimal b)
		{
			if (this.scale != b.scale)
			{
				throw new ArgumentException("Only SimpleBigDecimal of same scale allowed in arithmetic operations");
			}
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000AC638 File Offset: 0x000AB638
		public SimpleBigDecimal AdjustScale(int newScale)
		{
			if (newScale < 0)
			{
				throw new ArgumentException("scale may not be negative");
			}
			if (newScale == this.scale)
			{
				return this;
			}
			return new SimpleBigDecimal(this.bigInt.ShiftLeft(newScale - this.scale), newScale);
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000AC678 File Offset: 0x000AB678
		public SimpleBigDecimal Add(SimpleBigDecimal b)
		{
			this.CheckScale(b);
			return new SimpleBigDecimal(this.bigInt.Add(b.bigInt), this.scale);
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000AC6A8 File Offset: 0x000AB6A8
		public SimpleBigDecimal Add(BigInteger b)
		{
			return new SimpleBigDecimal(this.bigInt.Add(b.ShiftLeft(this.scale)), this.scale);
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000AC6D8 File Offset: 0x000AB6D8
		public SimpleBigDecimal Negate()
		{
			return new SimpleBigDecimal(this.bigInt.Negate(), this.scale);
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000AC6FC File Offset: 0x000AB6FC
		public SimpleBigDecimal Subtract(SimpleBigDecimal b)
		{
			return this.Add(b.Negate());
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000AC718 File Offset: 0x000AB718
		public SimpleBigDecimal Subtract(BigInteger b)
		{
			return new SimpleBigDecimal(this.bigInt.Subtract(b.ShiftLeft(this.scale)), this.scale);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000AC748 File Offset: 0x000AB748
		public SimpleBigDecimal Multiply(SimpleBigDecimal b)
		{
			this.CheckScale(b);
			return new SimpleBigDecimal(this.bigInt.Multiply(b.bigInt), this.scale + this.scale);
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000AC780 File Offset: 0x000AB780
		public SimpleBigDecimal Multiply(BigInteger b)
		{
			return new SimpleBigDecimal(this.bigInt.Multiply(b), this.scale);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000AC7A4 File Offset: 0x000AB7A4
		public SimpleBigDecimal Divide(SimpleBigDecimal b)
		{
			this.CheckScale(b);
			BigInteger bigInteger = this.bigInt.ShiftLeft(this.scale);
			return new SimpleBigDecimal(bigInteger.Divide(b.bigInt), this.scale);
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000AC7E4 File Offset: 0x000AB7E4
		public SimpleBigDecimal Divide(BigInteger b)
		{
			return new SimpleBigDecimal(this.bigInt.Divide(b), this.scale);
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x000AC808 File Offset: 0x000AB808
		public SimpleBigDecimal ShiftLeft(int n)
		{
			return new SimpleBigDecimal(this.bigInt.ShiftLeft(n), this.scale);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x000AC82C File Offset: 0x000AB82C
		public int CompareTo(SimpleBigDecimal val)
		{
			this.CheckScale(val);
			return this.bigInt.CompareTo(val.bigInt);
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x000AC854 File Offset: 0x000AB854
		public int CompareTo(BigInteger val)
		{
			return this.bigInt.CompareTo(val.ShiftLeft(this.scale));
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x000AC878 File Offset: 0x000AB878
		public BigInteger Floor()
		{
			return this.bigInt.ShiftRight(this.scale);
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000AC898 File Offset: 0x000AB898
		public BigInteger Round()
		{
			SimpleBigDecimal simpleBigDecimal = new SimpleBigDecimal(BigInteger.One, 1);
			return this.Add(simpleBigDecimal.AdjustScale(this.scale)).Floor();
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x000AC8C8 File Offset: 0x000AB8C8
		public int IntValue
		{
			get
			{
				return this.Floor().IntValue;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06002137 RID: 8503 RVA: 0x000AC8E0 File Offset: 0x000AB8E0
		public long LongValue
		{
			get
			{
				return this.Floor().LongValue;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x000AC8F8 File Offset: 0x000AB8F8
		public int Scale
		{
			get
			{
				return this.scale;
			}
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000AC90C File Offset: 0x000AB90C
		public override string ToString()
		{
			if (this.scale == 0)
			{
				return this.bigInt.ToString();
			}
			BigInteger bigInteger = this.Floor();
			BigInteger bigInteger2 = this.bigInt.Subtract(bigInteger.ShiftLeft(this.scale));
			if (this.bigInt.SignValue < 0)
			{
				bigInteger2 = BigInteger.One.ShiftLeft(this.scale).Subtract(bigInteger2);
			}
			if (bigInteger.SignValue == -1 && !bigInteger2.Equals(BigInteger.Zero))
			{
				bigInteger = bigInteger.Add(BigInteger.One);
			}
			string text = bigInteger.ToString();
			char[] array = new char[this.scale];
			string text2 = bigInteger2.ToString(2);
			int length = text2.Length;
			int num = this.scale - length;
			for (int i = 0; i < num; i++)
			{
				array[i] = '0';
			}
			for (int j = 0; j < length; j++)
			{
				array[num + j] = text2[j];
			}
			string text3 = new string(array);
			StringBuilder stringBuilder = new StringBuilder(text);
			stringBuilder.Append(".");
			stringBuilder.Append(text3);
			return stringBuilder.ToString();
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x000ACA2C File Offset: 0x000ABA2C
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			SimpleBigDecimal simpleBigDecimal = obj as SimpleBigDecimal;
			return simpleBigDecimal != null && this.bigInt.Equals(simpleBigDecimal.bigInt) && this.scale == simpleBigDecimal.scale;
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000ACA70 File Offset: 0x000ABA70
		public override int GetHashCode()
		{
			return this.bigInt.GetHashCode() ^ this.scale;
		}

		// Token: 0x0400149A RID: 5274
		private readonly BigInteger bigInt;

		// Token: 0x0400149B RID: 5275
		private readonly int scale;
	}
}
