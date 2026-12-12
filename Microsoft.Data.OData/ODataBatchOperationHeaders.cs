using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// A dictionary implementation with special key-matching semantics; it accepts case-insensitive matches
	/// but prefers a case-sensitive one (if present).
	/// </summary>
	/// <remarks>As an implementation choice we did not use a second dictionary to maintain a cache of case-insensitive
	/// keys since we don't want to pay the price of an extra dictionary for cases where the looked up keys
	/// match case sensitively (as per spec, should be the default case).</remarks>
	// Token: 0x020001B5 RID: 437
	internal sealed class ODataBatchOperationHeaders : IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		// Token: 0x06000D8A RID: 3466 RVA: 0x0002F510 File Offset: 0x0002D710
		public ODataBatchOperationHeaders()
		{
			this.caseSensitiveDictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Gets or sets the element with the specified key.
		/// </summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <returns>The element with the specified key.</returns>
		// Token: 0x170002EE RID: 750
		public string this[string key]
		{
			get
			{
				string text;
				if (this.TryGetValue(key, out text))
				{
					return text;
				}
				throw new KeyNotFoundException(Strings.ODataBatchOperationHeaderDictionary_KeyNotFound(key));
			}
			set
			{
				this.caseSensitiveDictionary[key] = value;
			}
		}

		/// <summary>
		/// Adds an element with the provided key and value to the dictionary.
		/// </summary>
		/// <param name="key">The object to use as the key of the element to add.</param>
		/// <param name="value">The object to use as the value of the element to add.</param>
		// Token: 0x06000D8D RID: 3469 RVA: 0x0002F55C File Offset: 0x0002D75C
		public void Add(string key, string value)
		{
			this.caseSensitiveDictionary.Add(key, value);
		}

		/// <summary>
		/// Determines whether the dictionary contains an element with the specified key using case-sensitive comparison.
		/// </summary>
		/// <param name="key">The key to locate in the dictionary.</param>
		/// <returns>true if the dictionary contains an element with the <paramref name="key" />; otherwise, false.</returns>
		/// <remarks>This method will only try to match the key using case-sensitive comparison.</remarks>
		// Token: 0x06000D8E RID: 3470 RVA: 0x0002F56B File Offset: 0x0002D76B
		public bool ContainsKeyOrdinal(string key)
		{
			return this.caseSensitiveDictionary.ContainsKey(key);
		}

		/// <summary>
		/// Removes the entry with the specified <paramref name="key" /> from the headers.
		/// </summary>
		/// <param name="key">The key of the item to remove.</param>
		/// <returns>true if the item with the specified <paramref name="key" /> was removed; otherwise false.</returns>
		// Token: 0x06000D8F RID: 3471 RVA: 0x0002F579 File Offset: 0x0002D779
		public bool Remove(string key)
		{
			if (this.caseSensitiveDictionary.Remove(key))
			{
				return true;
			}
			key = this.FindKeyIgnoreCase(key);
			return key != null && this.caseSensitiveDictionary.Remove(key);
		}

		/// <summary>
		/// Gets the value associated with the specified key.
		/// </summary>
		/// <param name="key">The key whose value to get.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; 
		/// otherwise, the default value for the type of the value parameter. This parameter is passed uninitialized.</param>
		/// <returns>true if the dictionary contains an element with the specified key; otherwise, false.</returns>
		// Token: 0x06000D90 RID: 3472 RVA: 0x0002F5A5 File Offset: 0x0002D7A5
		public bool TryGetValue(string key, out string value)
		{
			if (this.caseSensitiveDictionary.TryGetValue(key, out value))
			{
				return true;
			}
			key = this.FindKeyIgnoreCase(key);
			if (key == null)
			{
				value = null;
				return false;
			}
			return this.caseSensitiveDictionary.TryGetValue(key, out value);
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000D91 RID: 3473 RVA: 0x0002F5D6 File Offset: 0x0002D7D6
		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return this.caseSensitiveDictionary.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000D92 RID: 3474 RVA: 0x0002F5E8 File Offset: 0x0002D7E8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.caseSensitiveDictionary.GetEnumerator();
		}

		/// <summary>
		/// Finds <paramref name="key" /> in the case sensitive dictionary ignoring the case for comparison.
		/// </summary>
		/// <param name="key">The key to find.</param>
		/// <returns>The key from the case sensitive dictionary that matched the <paramref name="key" /> or null if no match was found.</returns>
		/// <remarks>This method throws if multiple case insensitive matches for the specified <paramref name="key" /> exist.</remarks>
		// Token: 0x06000D93 RID: 3475 RVA: 0x0002F5FC File Offset: 0x0002D7FC
		private string FindKeyIgnoreCase(string key)
		{
			string text = null;
			foreach (string text2 in this.caseSensitiveDictionary.Keys)
			{
				if (string.Compare(text2, key, StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (text != null)
					{
						throw new ODataException(Strings.ODataBatchOperationHeaderDictionary_DuplicateCaseInsensitiveKeys(key));
					}
					text = text2;
				}
			}
			return text;
		}

		/// <summary>The backing dictionary using case-sensitive key comparison.</summary>
		// Token: 0x0400048E RID: 1166
		private readonly Dictionary<string, string> caseSensitiveDictionary;
	}
}
