using System;
using System.Text;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000680 RID: 1664
	internal class Indentation
	{
		// Token: 0x06003D56 RID: 15702 RVA: 0x000FB673 File Offset: 0x000F9873
		internal Indentation(IndentedTextWriter writer, int indent)
		{
			this.writer = writer;
			this.indent = indent;
			this.s = null;
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06003D57 RID: 15703 RVA: 0x000FB690 File Offset: 0x000F9890
		internal string IndentationString
		{
			get
			{
				if (this.s == null)
				{
					string tabString = this.writer.TabString;
					StringBuilder stringBuilder = new StringBuilder(this.indent * tabString.Length);
					for (int i = 0; i < this.indent; i++)
					{
						stringBuilder.Append(tabString);
					}
					this.s = stringBuilder.ToString();
				}
				return this.s;
			}
		}

		// Token: 0x04002C9F RID: 11423
		private IndentedTextWriter writer;

		// Token: 0x04002CA0 RID: 11424
		private int indent;

		// Token: 0x04002CA1 RID: 11425
		private string s;
	}
}
