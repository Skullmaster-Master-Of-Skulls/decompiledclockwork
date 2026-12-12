using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E6 RID: 230
	public class BMMatcher
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x0001FC1C File Offset: 0x0001EC1C
		public BMMatcher(byte[] pattern)
		{
			this._pattern = new Pattern(pattern);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0001FC30 File Offset: 0x0001EC30
		public bool Match(byte[] data, ref int shift)
		{
			return this.Match(data, 0, data.Length, ref shift);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0001FC40 File Offset: 0x0001EC40
		public bool Match(byte[] data, int offset, int count, ref int shift)
		{
			if (count < this._pattern.P.Length)
			{
				return false;
			}
			byte[] p = this._pattern.P;
			int num = p.Length;
			int i = 0;
			int[] gamma = this._pattern.Gamma;
			int[] lambda = this._pattern.Lambda;
			while (i <= count - num)
			{
				int num2 = num;
				while (num2 > 0 && p[num2 - 1] == data[offset + i + num2 - 1])
				{
					num2--;
				}
				if (num2 == 0)
				{
					shift = offset + i;
					return true;
				}
				i += Math.Max(gamma[num2], num2 - lambda[(int)data[offset + i + num2 - 1]] - 1);
			}
			return false;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001FCE4 File Offset: 0x0001ECE4
		public bool InsufficientData(byte[] data, int offset, int count, ref int shift)
		{
			int num = offset + count - 1;
			int num2 = this._pattern.Lambda[(int)data[num]];
			if (num2 >= 0)
			{
				int num3 = Math.Max(offset, num - num2);
				byte[] p = this._pattern.P;
				for (int i = num3; i <= num; i++)
				{
					if (this.BruteForcePrefixMatch(data, i, num, p))
					{
						shift = i;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0001FD48 File Offset: 0x0001ED48
		private bool BruteForcePrefixMatch(byte[] buffer, int start, int end, byte[] pattern)
		{
			for (int i = end - start; i >= 1; i--)
			{
				if (buffer[start + i] != pattern[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040005C2 RID: 1474
		private Pattern _pattern;
	}
}
