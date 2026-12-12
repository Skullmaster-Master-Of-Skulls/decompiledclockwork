using System;

namespace System.Collections.Generic
{
	// Token: 0x02000027 RID: 39
	internal static class DictionaryExtensions
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000B0E8 File Offset: 0x000092E8
		internal static T Get<T>(this IDictionary<string, object> dictionary, string key, T fallback = default(T))
		{
			object obj;
			if (!dictionary.TryGetValue(key, out obj))
			{
				return fallback;
			}
			return (T)((object)obj);
		}
	}
}
