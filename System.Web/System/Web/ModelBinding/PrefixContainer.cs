using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000628 RID: 1576
	internal sealed class PrefixContainer
	{
		// Token: 0x06004ECB RID: 20171 RVA: 0x00112080 File Offset: 0x00110280
		internal PrefixContainer(IEnumerable<string> values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			this._sortedValues = values.Where<string>((string val) => val != null).ToArray<string>();
			Array.Sort<string>(this._sortedValues, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06004ECC RID: 20172 RVA: 0x001120E1 File Offset: 0x001102E1
		internal bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (prefix.Length == 0)
			{
				return this._sortedValues.Length != 0;
			}
			return Array.BinarySearch<string>(this._sortedValues, prefix, new PrefixContainer.PrefixComparer(prefix)) > -1;
		}

		// Token: 0x06004ECD RID: 20173 RVA: 0x0011211C File Offset: 0x0011031C
		internal static bool IsPrefixMatch(string prefix, string testString)
		{
			if (testString == null)
			{
				return false;
			}
			if (prefix.Length == 0)
			{
				return true;
			}
			if (prefix.Length > testString.Length)
			{
				return false;
			}
			if (!testString.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (testString.Length == prefix.Length)
			{
				return true;
			}
			char c = testString[prefix.Length];
			return c == '.' || c == '[';
		}

		// Token: 0x04002A4D RID: 10829
		private readonly string[] _sortedValues;

		// Token: 0x02000A13 RID: 2579
		private sealed class PrefixComparer : IComparer<string>
		{
			// Token: 0x06006DDC RID: 28124 RVA: 0x0018895B File Offset: 0x00186B5B
			public PrefixComparer(string prefix)
			{
				this._prefix = prefix;
			}

			// Token: 0x06006DDD RID: 28125 RVA: 0x0018896C File Offset: 0x00186B6C
			public int Compare(string x, string y)
			{
				string text = ((x == this._prefix) ? y : x);
				if (PrefixContainer.IsPrefixMatch(this._prefix, text))
				{
					return 0;
				}
				return StringComparer.OrdinalIgnoreCase.Compare(x, y);
			}

			// Token: 0x04003A8C RID: 14988
			private string _prefix;
		}
	}
}
