using System;
using System.Collections.Generic;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Useful extension methods for IDictionary
	/// </summary>
	// Token: 0x02000058 RID: 88
	internal static class DictionaryExtensions
	{
		/// <summary>
		/// If the key exists in the dictionary, returns it. Otherwise creates a new value, adds it to the dictionary, and returns it.
		/// </summary>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		/// <param name="dictionary">The dictionary to look in.</param>
		/// <param name="key">The key to find/add.</param>
		/// <param name="createValue">A callback to create a new value if one is not found.</param>
		/// <returns>The new or found value.</returns>
		// Token: 0x060002EB RID: 747 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
		internal static TValue FindOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, Func<TValue> createValue)
		{
			TValue tvalue;
			if (!dictionary.TryGetValue(key, out tvalue))
			{
				tvalue = (dictionary[key] = createValue());
			}
			return tvalue;
		}

		/// <summary>
		/// Sets a range of values in the dictionary. A set operation is performed on each value in <paramref name="valuesToCopy" />
		/// </summary>
		/// <typeparam name="TKey">The type of the key.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		/// <param name="dictionary">The dictionary to set the values in.</param>
		/// <param name="valuesToCopy">Enumerable of key-value pairs to set in <paramref name="dictionary" />.</param>
		// Token: 0x060002EC RID: 748 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		internal static void SetRange<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, IEnumerable<KeyValuePair<TKey, TValue>> valuesToCopy)
		{
			foreach (KeyValuePair<TKey, TValue> keyValuePair in valuesToCopy)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value;
			}
		}
	}
}
