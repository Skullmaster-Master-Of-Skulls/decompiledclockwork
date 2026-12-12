using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// A couple of useful extension methods on IDictionary
	/// </summary>
	// Token: 0x02000017 RID: 23
	public static class DictionaryExtensions
	{
		/// <summary>
		/// Get the value from a dictionary, or null if there is no value.
		/// </summary>
		/// <typeparam name="TKey">Key type of dictionary.</typeparam>
		/// <typeparam name="TValue">Value type of dictionary.</typeparam>
		/// <param name="dictionary">Dictionary to search.</param>
		/// <param name="key">Key to look up.</param>
		/// <returns>The value at the key or null if not in the dictionary.</returns>
		// Token: 0x060000B9 RID: 185 RVA: 0x00004454 File Offset: 0x00002654
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static TValue GetOrNull<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
		{
			Guard.ArgumentNotNull(dictionary, "dictionary");
			TValue tvalue;
			if (dictionary.TryGetValue(key, out tvalue))
			{
				return tvalue;
			}
			return default(TValue);
		}
	}
}
