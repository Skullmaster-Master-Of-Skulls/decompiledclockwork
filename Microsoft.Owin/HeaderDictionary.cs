using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin
{
	/// <summary>
	/// Represents a wrapper for owin.RequestHeaders and owin.ResponseHeaders.
	/// </summary>
	// Token: 0x02000009 RID: 9
	public class HeaderDictionary : IHeaderDictionary, IReadableStringCollection, IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.HeaderDictionary" /> class.
		/// </summary>
		/// <param name="store">The underlying data store.</param>
		// Token: 0x0600001C RID: 28 RVA: 0x00002303 File Offset: 0x00000503
		public HeaderDictionary(IDictionary<string, string[]> store)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			this.Store = store;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002328 File Offset: 0x00000528
		private IDictionary<string, string[]> Store { get; set; }

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> that contains the keys in the <see cref="T:Microsoft.Owin.HeaderDictionary" />;.
		/// </summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that contains the keys in the <see cref="T:Microsoft.Owin.HeaderDictionary" />.</returns>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002331 File Offset: 0x00000531
		public ICollection<string> Keys
		{
			get
			{
				return this.Store.Keys;
			}
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000233E File Offset: 0x0000053E
		public ICollection<string[]> Values
		{
			get
			{
				return this.Store.Values;
			}
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:Microsoft.Owin.HeaderDictionary" />;.
		/// </summary>
		/// <returns>The number of elements contained in the <see cref="T:Microsoft.Owin.HeaderDictionary" />.</returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000234B File Offset: 0x0000054B
		public int Count
		{
			get
			{
				return this.Store.Count;
			}
		}

		/// <summary>
		/// Gets a value that indicates whether the <see cref="T:Microsoft.Owin.HeaderDictionary" /> is in read-only mode.
		/// </summary>
		/// <returns>true if the <see cref="T:Microsoft.Owin.HeaderDictionary" /> is in read-only mode; otherwise, false.</returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002358 File Offset: 0x00000558
		public bool IsReadOnly
		{
			get
			{
				return this.Store.IsReadOnly;
			}
		}

		/// <summary>
		/// Get or sets the associated value from the collection as a single string.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>the associated value from the collection as a single string or null if the key is not present.</returns>
		// Token: 0x1700000A RID: 10
		public string this[string key]
		{
			get
			{
				return this.Get(key);
			}
			set
			{
				this.Set(key, value);
			}
		}

		// Token: 0x1700000B RID: 11
		string[] IDictionary<string, string[]>.this[string key]
		{
			get
			{
				return this.Store[key];
			}
			set
			{
				this.Store[key] = value;
			}
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x06000027 RID: 39 RVA: 0x00002395 File Offset: 0x00000595
		public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
		{
			return this.Store.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x06000028 RID: 40 RVA: 0x000023A2 File Offset: 0x000005A2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Get the associated value from the collection as a single string.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>the associated value from the collection as a single string or null if the key is not present.</returns>
		// Token: 0x06000029 RID: 41 RVA: 0x000023AA File Offset: 0x000005AA
		public string Get(string key)
		{
			return OwinHelpers.GetHeader(this.Store, key);
		}

		/// <summary>
		/// Get the associated values from the collection without modification.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>the associated value from the collection without modification, or null if the key is not present.</returns>
		// Token: 0x0600002A RID: 42 RVA: 0x000023B8 File Offset: 0x000005B8
		public IList<string> GetValues(string key)
		{
			return OwinHelpers.GetHeaderUnmodified(this.Store, key);
		}

		/// <summary>
		/// Get the associated values from the collection separated into individual values.
		/// Quoted values will not be split, and the quotes will be removed.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>the associated values from the collection separated into individual values, or null if the key is not present.</returns>
		// Token: 0x0600002B RID: 43 RVA: 0x000023C8 File Offset: 0x000005C8
		public IList<string> GetCommaSeparatedValues(string key)
		{
			IEnumerable<string> headerSplit = OwinHelpers.GetHeaderSplit(this.Store, key);
			if (headerSplit != null)
			{
				return headerSplit.ToList<string>();
			}
			return null;
		}

		/// <summary>
		/// Add a new value. Appends to the header if already present
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="value">The header value.</param>
		// Token: 0x0600002C RID: 44 RVA: 0x000023ED File Offset: 0x000005ED
		public void Append(string key, string value)
		{
			OwinHelpers.AppendHeader(this.Store, key, value);
		}

		/// <summary>
		/// Add new values. Each item remains a separate array entry.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x0600002D RID: 45 RVA: 0x000023FC File Offset: 0x000005FC
		public void AppendValues(string key, params string[] values)
		{
			OwinHelpers.AppendHeaderUnmodified(this.Store, key, values);
		}

		/// <summary>
		/// Quotes any values containing comas, and then coma joins all of the values with any existing values.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x0600002E RID: 46 RVA: 0x0000240B File Offset: 0x0000060B
		public void AppendCommaSeparatedValues(string key, params string[] values)
		{
			OwinHelpers.AppendHeaderJoined(this.Store, key, values);
		}

		/// <summary>
		/// Sets a specific header value.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="value">The header value.</param>
		// Token: 0x0600002F RID: 47 RVA: 0x0000241A File Offset: 0x0000061A
		public void Set(string key, string value)
		{
			OwinHelpers.SetHeader(this.Store, key, value);
		}

		/// <summary>
		/// Sets the specified header values without modification.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x06000030 RID: 48 RVA: 0x00002429 File Offset: 0x00000629
		public void SetValues(string key, params string[] values)
		{
			OwinHelpers.SetHeaderUnmodified(this.Store, key, values);
		}

		/// <summary>
		/// Quotes any values containing comas, and then coma joins all of the values.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x06000031 RID: 49 RVA: 0x00002438 File Offset: 0x00000638
		public void SetCommaSeparatedValues(string key, params string[] values)
		{
			OwinHelpers.SetHeaderJoined(this.Store, key, values);
		}

		/// <summary>
		/// Adds the given header and values to the collection.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="value">The header values.</param>
		// Token: 0x06000032 RID: 50 RVA: 0x00002447 File Offset: 0x00000647
		public void Add(string key, string[] value)
		{
			this.Store.Add(key, value);
		}

		/// <summary>
		/// Determines whether the <see cref="T:Microsoft.Owin.HeaderDictionary" /> contains a specific key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns>true if the <see cref="T:Microsoft.Owin.HeaderDictionary" /> contains a specific key; otherwise, false.</returns>
		// Token: 0x06000033 RID: 51 RVA: 0x00002456 File Offset: 0x00000656
		public bool ContainsKey(string key)
		{
			return this.Store.ContainsKey(key);
		}

		/// <summary>
		/// Removes the given header from the collection.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>true if the specified object was removed from the collection; otherwise, false.</returns>
		// Token: 0x06000034 RID: 52 RVA: 0x00002464 File Offset: 0x00000664
		public bool Remove(string key)
		{
			return this.Store.Remove(key);
		}

		/// <summary>
		/// Retrieves a value from the dictionary.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="value">The value.</param>
		/// <returns>true if the <see cref="T:Microsoft.Owin.HeaderDictionary" /> contains the key; otherwise, false.</returns>
		// Token: 0x06000035 RID: 53 RVA: 0x00002472 File Offset: 0x00000672
		public bool TryGetValue(string key, out string[] value)
		{
			return this.Store.TryGetValue(key, out value);
		}

		/// <summary>
		/// Adds a new list of items to the collection.
		/// </summary>
		/// <param name="item">The item to add.</param>
		// Token: 0x06000036 RID: 54 RVA: 0x00002481 File Offset: 0x00000681
		public void Add(KeyValuePair<string, string[]> item)
		{
			this.Store.Add(item);
		}

		/// <summary>
		/// Clears the entire list of objects.
		/// </summary>
		// Token: 0x06000037 RID: 55 RVA: 0x0000248F File Offset: 0x0000068F
		public void Clear()
		{
			this.Store.Clear();
		}

		/// <summary>
		/// Returns a value indicating whether the specified object occurs within this collection.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns>true if the specified object occurs within this collection; otherwise, false.</returns>
		// Token: 0x06000038 RID: 56 RVA: 0x0000249C File Offset: 0x0000069C
		public bool Contains(KeyValuePair<string, string[]> item)
		{
			return this.Store.Contains(item);
		}

		/// <summary>
		/// Copies the <see cref="T:Microsoft.Owin.HeaderDictionary" /> elements to a one-dimensional Array instance at the specified index.
		/// </summary>
		/// <param name="array">The one-dimensional Array that is the destination of the specified objects copied from the <see cref="T:Microsoft.Owin.HeaderDictionary" />.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000039 RID: 57 RVA: 0x000024AA File Offset: 0x000006AA
		public void CopyTo(KeyValuePair<string, string[]>[] array, int arrayIndex)
		{
			this.Store.CopyTo(array, arrayIndex);
		}

		/// <summary>
		/// Removes the given item from the the collection.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns>true if the specified object was removed from the collection; otherwise, false.</returns>
		// Token: 0x0600003A RID: 58 RVA: 0x000024B9 File Offset: 0x000006B9
		public bool Remove(KeyValuePair<string, string[]> item)
		{
			return this.Store.Remove(item);
		}
	}
}
