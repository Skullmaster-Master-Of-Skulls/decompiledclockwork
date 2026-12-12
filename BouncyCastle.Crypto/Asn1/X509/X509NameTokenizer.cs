using System;
using System.Text;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200018D RID: 397
	public class X509NameTokenizer
	{
		// Token: 0x06000A36 RID: 2614 RVA: 0x00029BC8 File Offset: 0x00028BC8
		public X509NameTokenizer(string oid)
			: this(oid, ',')
		{
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00029BE0 File Offset: 0x00028BE0
		public X509NameTokenizer(string oid, char separator)
		{
			this.value = oid;
			this.index = -1;
			this.separator = separator;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00029C14 File Offset: 0x00028C14
		public bool HasMoreTokens()
		{
			return this.index != this.value.Length;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00029C38 File Offset: 0x00028C38
		public string NextToken()
		{
			if (this.index == this.value.Length)
			{
				return null;
			}
			int num = this.index + 1;
			bool flag = false;
			bool flag2 = false;
			this.buffer.Remove(0, this.buffer.Length);
			while (num != this.value.Length)
			{
				char c = this.value[num];
				if (c == '"')
				{
					if (!flag2)
					{
						flag = !flag;
					}
					else
					{
						this.buffer.Append(c);
						flag2 = false;
					}
				}
				else if (flag2 || flag)
				{
					if (c == '#' && this.buffer[this.buffer.Length - 1] == '=')
					{
						this.buffer.Append('\\');
					}
					else if (c == '+' && this.separator != '+')
					{
						this.buffer.Append('\\');
					}
					this.buffer.Append(c);
					flag2 = false;
				}
				else if (c == '\\')
				{
					flag2 = true;
				}
				else
				{
					if (c == this.separator)
					{
						break;
					}
					this.buffer.Append(c);
				}
				num++;
			}
			this.index = num;
			return this.buffer.ToString().Trim();
		}

		// Token: 0x040006D5 RID: 1749
		private string value;

		// Token: 0x040006D6 RID: 1750
		private int index;

		// Token: 0x040006D7 RID: 1751
		private char separator;

		// Token: 0x040006D8 RID: 1752
		private StringBuilder buffer = new StringBuilder();
	}
}
