using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064B RID: 1611
	internal static class DictionaryHelpers
	{
		// Token: 0x06004F87 RID: 20359 RVA: 0x001142C1 File Offset: 0x001124C1
		public static IEnumerable<KeyValuePair<string, TValue>> FindKeysWithPrefix<TValue>(IDictionary<string, TValue> dictionary, string prefix)
		{
			TValue tvalue;
			if (dictionary.TryGetValue(prefix, out tvalue))
			{
				yield return new KeyValuePair<string, TValue>(prefix, tvalue);
			}
			foreach (KeyValuePair<string, TValue> keyValuePair in dictionary)
			{
				string key = keyValuePair.Key;
				if (key.Length > prefix.Length && key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
				{
					char c = key[prefix.Length];
					if (c == '.' || c == '[')
					{
						yield return keyValuePair;
					}
				}
			}
			IEnumerator<KeyValuePair<string, TValue>> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06004F88 RID: 20360 RVA: 0x001142D8 File Offset: 0x001124D8
		public static bool DoesAnyKeyHavePrefix<TValue>(IDictionary<string, TValue> dictionary, string prefix)
		{
			return DictionaryHelpers.FindKeysWithPrefix<TValue>(dictionary, prefix).Any<KeyValuePair<string, TValue>>();
		}
	}
}
