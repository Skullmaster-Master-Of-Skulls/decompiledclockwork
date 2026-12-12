using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004F2 RID: 1266
	internal class OrdinalCaseInsensitiveComparer : IComparer
	{
		// Token: 0x06003009 RID: 12297 RVA: 0x000D9234 File Offset: 0x000D7434
		public int Compare(object a, object b)
		{
			string text = a as string;
			string text2 = b as string;
			if (text != null && text2 != null)
			{
				return string.Compare(text, text2, StringComparison.OrdinalIgnoreCase);
			}
			return Comparer.Default.Compare(a, b);
		}

		// Token: 0x04002865 RID: 10341
		internal static readonly OrdinalCaseInsensitiveComparer Default = new OrdinalCaseInsensitiveComparer();
	}
}
