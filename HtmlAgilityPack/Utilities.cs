using System;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	// Token: 0x02000022 RID: 34
	internal static class Utilities
	{
		// Token: 0x06000217 RID: 535 RVA: 0x00010320 File Offset: 0x0000E520
		public static TValue GetDictionaryValueOrNull<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey key) where TKey : class
		{
			if (!dict.ContainsKey(key))
			{
				return default(TValue);
			}
			return dict[key];
		}
	}
}
