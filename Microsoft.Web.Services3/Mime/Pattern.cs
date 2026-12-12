using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000F0 RID: 240
	internal class Pattern
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00020D5F File Offset: 0x0001FD5F
		internal byte[] P
		{
			get
			{
				return this._pattern;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00020D67 File Offset: 0x0001FD67
		internal int[] Gamma
		{
			get
			{
				return this._goodSuffixFunction;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00020D6F File Offset: 0x0001FD6F
		internal int[] Lambda
		{
			get
			{
				return this._lastOccuranceFunction;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00020D77 File Offset: 0x0001FD77
		internal int[] Pi
		{
			get
			{
				return this._prefixFunction;
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00020D80 File Offset: 0x0001FD80
		internal Pattern(byte[] pattern)
		{
			if (pattern == null)
			{
				throw new ArgumentNullException("pattern");
			}
			if (pattern.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE1623"), "pattern");
			}
			this._pattern = pattern;
			this._prefixFunction = this.ComputePrefixFunction(pattern);
			this.ComputeLastOccuranceFunction();
			this.ComputeGoodSuffixFunction();
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00020DDC File Offset: 0x0001FDDC
		private int[] ComputePrefixFunction(byte[] pattern)
		{
			int num = pattern.Length;
			int[] array = new int[num];
			array[0] = 0;
			int num2 = 0;
			for (int i = 2; i <= num; i++)
			{
				while (num2 > 0 && pattern[num2] != pattern[i - 1])
				{
					num2 = array[num2 - 1];
				}
				if (pattern[num2] == pattern[i - 1])
				{
					num2++;
				}
				array[i - 1] = num2;
			}
			return array;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00020E30 File Offset: 0x0001FE30
		private void ComputeLastOccuranceFunction()
		{
			this._lastOccuranceFunction = new int[256];
			for (int i = 0; i < this._lastOccuranceFunction.Length; i++)
			{
				this._lastOccuranceFunction[i] = -1;
			}
			for (int j = 0; j < this._pattern.Length; j++)
			{
				this._lastOccuranceFunction[(int)this._pattern[j]] = j;
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00020E8C File Offset: 0x0001FE8C
		private void ComputeGoodSuffixFunction()
		{
			int num = this._pattern.Length;
			this._goodSuffixFunction = new int[num + 1];
			byte[] array = this.Reverse(this._pattern);
			int[] array2 = this.ComputePrefixFunction(array);
			int num2 = num - this._prefixFunction[num - 1];
			for (int i = 0; i <= num; i++)
			{
				this._goodSuffixFunction[i] = num2;
			}
			for (int j = 1; j <= num; j++)
			{
				int i = num - array2[j - 1];
				int num3 = j - array2[j - 1];
				if (this._goodSuffixFunction[i] > num3)
				{
					this._goodSuffixFunction[i] = num3;
				}
			}
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00020F24 File Offset: 0x0001FF24
		private byte[] Reverse(byte[] p)
		{
			byte[] array = new byte[p.Length];
			Buffer.BlockCopy(p, 0, array, 0, p.Length);
			Array.Reverse(array);
			return array;
		}

		// Token: 0x040005EE RID: 1518
		private byte[] _pattern;

		// Token: 0x040005EF RID: 1519
		private int[] _prefixFunction;

		// Token: 0x040005F0 RID: 1520
		private int[] _lastOccuranceFunction;

		// Token: 0x040005F1 RID: 1521
		private int[] _goodSuffixFunction;
	}
}
