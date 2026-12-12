using System;
using System.Collections;
using System.Collections.Generic;

namespace NLog.Internal
{
	/// <summary>
	/// Provides untyped IDictionary interface on top of generic IDictionary.
	/// </summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x0200007A RID: 122
	internal class DictionaryAdapter<TKey, TValue> : IDictionary, ICollection, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the DictionaryAdapter class.
		/// </summary>
		/// <param name="implementation">The implementation.</param>
		// Token: 0x0600040D RID: 1037 RVA: 0x000091A4 File Offset: 0x000073A4
		public DictionaryAdapter(IDictionary<TKey, TValue> implementation)
		{
			this.implementation = implementation;
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// An <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.IDictionary" /> object.
		/// </returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000091B3 File Offset: 0x000073B3
		public ICollection Values
		{
			get
			{
				return new List<TValue>(this.implementation.Values);
			}
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// The number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000091C5 File Offset: 0x000073C5
		public int Count
		{
			get
			{
				return this.implementation.Count;
			}
		}

		/// <summary>
		/// Gets a value indicating whether access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe).
		/// </summary>
		/// <value></value>
		/// <returns>true if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, false.
		/// </returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x000091D2 File Offset: 0x000073D2
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000091D5 File Offset: 0x000073D5
		public object SyncRoot
		{
			get
			{
				return this.implementation;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> object has a fixed size.
		/// </summary>
		/// <value></value>
		/// <returns>true if the <see cref="T:System.Collections.IDictionary" /> object has a fixed size; otherwise, false.
		/// </returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000091DD File Offset: 0x000073DD
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> object is read-only.
		/// </summary>
		/// <value></value>
		/// <returns>true if the <see cref="T:System.Collections.IDictionary" /> object is read-only; otherwise, false.
		/// </returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x000091E0 File Offset: 0x000073E0
		public bool IsReadOnly
		{
			get
			{
				return this.implementation.IsReadOnly;
			}
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> object containing the keys of the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// An <see cref="T:System.Collections.ICollection" /> object containing the keys of the <see cref="T:System.Collections.IDictionary" /> object.
		/// </returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000091ED File Offset: 0x000073ED
		public ICollection Keys
		{
			get
			{
				return new List<TKey>(this.implementation.Keys);
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:System.Object" /> with the specified key.
		/// </summary>
		/// <param name="key">Dictionary key.</param>
		/// <returns>Value corresponding to key or null if not found</returns>
		// Token: 0x1700007A RID: 122
		public object this[object key]
		{
			get
			{
				TValue tvalue;
				if (this.implementation.TryGetValue((TKey)((object)key), out tvalue))
				{
					return tvalue;
				}
				return null;
			}
			set
			{
				this.implementation[(TKey)((object)key)] = (TValue)((object)value);
			}
		}

		/// <summary>
		/// Adds an element with the provided key and value to the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		// Token: 0x06000417 RID: 1047 RVA: 0x00009243 File Offset: 0x00007443
		public void Add(object key, object value)
		{
			this.implementation.Add((TKey)((object)key), (TValue)((object)value));
		}

		/// <summary>
		/// Removes all elements from the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		// Token: 0x06000418 RID: 1048 RVA: 0x0000925C File Offset: 0x0000745C
		public void Clear()
		{
			this.implementation.Clear();
		}

		/// <summary>
		/// Determines whether the <see cref="T:System.Collections.IDictionary" /> object contains an element with the specified key.
		/// </summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" /> object.</param>
		/// <returns>
		/// True if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, false.
		/// </returns>
		// Token: 0x06000419 RID: 1049 RVA: 0x00009269 File Offset: 0x00007469
		public bool Contains(object key)
		{
			return this.implementation.ContainsKey((TKey)((object)key));
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.IDictionary" /> object.
		/// </returns>
		// Token: 0x0600041A RID: 1050 RVA: 0x0000927C File Offset: 0x0000747C
		public IDictionaryEnumerator GetEnumerator()
		{
			return new DictionaryAdapter<TKey, TValue>.MyEnumerator(this.implementation.GetEnumerator());
		}

		/// <summary>
		/// Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x0600041B RID: 1051 RVA: 0x0000928E File Offset: 0x0000748E
		public void Remove(object key)
		{
			this.implementation.Remove((TKey)((object)key));
		}

		/// <summary>
		/// Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x0600041C RID: 1052 RVA: 0x000092A2 File Offset: 0x000074A2
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		// Token: 0x0600041D RID: 1053 RVA: 0x000092A9 File Offset: 0x000074A9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040000D2 RID: 210
		private readonly IDictionary<TKey, TValue> implementation;

		/// <summary>
		/// Wrapper IDictionaryEnumerator.
		/// </summary>
		// Token: 0x0200007B RID: 123
		private class MyEnumerator : IDictionaryEnumerator, IEnumerator
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.Internal.DictionaryAdapter`2.MyEnumerator" /> class.
			/// </summary>
			/// <param name="wrapped">The wrapped.</param>
			// Token: 0x0600041E RID: 1054 RVA: 0x000092B1 File Offset: 0x000074B1
			public MyEnumerator(IEnumerator<KeyValuePair<TKey, TValue>> wrapped)
			{
				this.wrapped = wrapped;
			}

			/// <summary>
			/// Gets both the key and the value of the current dictionary entry.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// A <see cref="T:System.Collections.DictionaryEntry" /> containing both the key and the value of the current dictionary entry.
			/// </returns>
			// Token: 0x1700007B RID: 123
			// (get) Token: 0x0600041F RID: 1055 RVA: 0x000092C0 File Offset: 0x000074C0
			public DictionaryEntry Entry
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.wrapped.Current;
					object obj = keyValuePair.Key;
					KeyValuePair<TKey, TValue> keyValuePair2 = this.wrapped.Current;
					return new DictionaryEntry(obj, keyValuePair2.Value);
				}
			}

			/// <summary>
			/// Gets the key of the current dictionary entry.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// The key of the current element of the enumeration.
			/// </returns>
			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000420 RID: 1056 RVA: 0x00009304 File Offset: 0x00007504
			public object Key
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.wrapped.Current;
					return keyValuePair.Key;
				}
			}

			/// <summary>
			/// Gets the value of the current dictionary entry.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// The value of the current element of the enumeration.
			/// </returns>
			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000932C File Offset: 0x0000752C
			public object Value
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.wrapped.Current;
					return keyValuePair.Value;
				}
			}

			/// <summary>
			/// Gets the current element in the collection.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// The current element in the collection.
			/// </returns>
			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000422 RID: 1058 RVA: 0x00009351 File Offset: 0x00007551
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			/// <summary>
			/// Advances the enumerator to the next element of the collection.
			/// </summary>
			/// <returns>
			/// True if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.
			/// </returns>
			// Token: 0x06000423 RID: 1059 RVA: 0x0000935E File Offset: 0x0000755E
			public bool MoveNext()
			{
				return this.wrapped.MoveNext();
			}

			/// <summary>
			/// Sets the enumerator to its initial position, which is before the first element in the collection.
			/// </summary>
			// Token: 0x06000424 RID: 1060 RVA: 0x0000936B File Offset: 0x0000756B
			public void Reset()
			{
				this.wrapped.Reset();
			}

			// Token: 0x040000D3 RID: 211
			private IEnumerator<KeyValuePair<TKey, TValue>> wrapped;
		}
	}
}
