using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Collections.Generic
{
	/// <summary>Represents a collection of key/value pairs that are sorted by key based on the associated <see cref="T:System.Collections.Generic.IComparer`1" /> implementation.</summary>
	/// <typeparam name="TKey">The type of keys in the collection.</typeparam>
	/// <typeparam name="TValue">The type of values in the collection.</typeparam>
	// Token: 0x020003C4 RID: 964
	[DebuggerTypeProxy(typeof(System_DictionaryDebugView<, >))]
	[DebuggerDisplay("Count = {Count}")]
	[ComVisible(false)]
	[global::__DynamicallyInvokable]
	[Serializable]
	public class SortedList<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that is empty, has the default initial capacity, and uses the default <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		// Token: 0x0600244E RID: 9294 RVA: 0x000A9FF0 File Offset: 0x000A81F0
		[global::__DynamicallyInvokable]
		public SortedList()
		{
			this.keys = SortedList<TKey, TValue>.emptyKeys;
			this.values = SortedList<TKey, TValue>.emptyValues;
			this._size = 0;
			this.comparer = Comparer<TKey>.Default;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that is empty, has the specified initial capacity, and uses the default <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Generic.SortedList`2" /> can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x0600244F RID: 9295 RVA: 0x000AA020 File Offset: 0x000A8220
		[global::__DynamicallyInvokable]
		public SortedList(int capacity)
		{
			if (capacity < 0)
			{
				global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.capacity, global::System.ExceptionResource.ArgumentOutOfRange_NeedNonNegNumRequired);
			}
			this.keys = new TKey[capacity];
			this.values = new TValue[capacity];
			this.comparer = Comparer<TKey>.Default;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that is empty, has the default initial capacity, and uses the specified <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing keys.  
		///  -or-  
		///  <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.Comparer`1" /> for the type of the key.</param>
		// Token: 0x06002450 RID: 9296 RVA: 0x000AA057 File Offset: 0x000A8257
		[global::__DynamicallyInvokable]
		public SortedList(IComparer<TKey> comparer)
			: this()
		{
			if (comparer != null)
			{
				this.comparer = comparer;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that is empty, has the specified initial capacity, and uses the specified <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Generic.SortedList`2" /> can contain.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing keys.  
		///  -or-  
		///  <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.Comparer`1" /> for the type of the key.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06002451 RID: 9297 RVA: 0x000AA069 File Offset: 0x000A8269
		[global::__DynamicallyInvokable]
		public SortedList(int capacity, IComparer<TKey> comparer)
			: this(comparer)
		{
			this.Capacity = capacity;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that contains elements copied from the specified <see cref="T:System.Collections.Generic.IDictionary`2" />, has sufficient capacity to accommodate the number of elements copied, and uses the default <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		/// <param name="dictionary">The <see cref="T:System.Collections.Generic.IDictionary`2" /> whose elements are copied to the new <see cref="T:System.Collections.Generic.SortedList`2" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dictionary" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dictionary" /> contains one or more duplicate keys.</exception>
		// Token: 0x06002452 RID: 9298 RVA: 0x000AA079 File Offset: 0x000A8279
		[global::__DynamicallyInvokable]
		public SortedList(IDictionary<TKey, TValue> dictionary)
			: this(dictionary, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that contains elements copied from the specified <see cref="T:System.Collections.Generic.IDictionary`2" />, has sufficient capacity to accommodate the number of elements copied, and uses the specified <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		/// <param name="dictionary">The <see cref="T:System.Collections.Generic.IDictionary`2" /> whose elements are copied to the new <see cref="T:System.Collections.Generic.SortedList`2" />.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing keys.  
		///  -or-  
		///  <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.Comparer`1" /> for the type of the key.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dictionary" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dictionary" /> contains one or more duplicate keys.</exception>
		// Token: 0x06002453 RID: 9299 RVA: 0x000AA084 File Offset: 0x000A8284
		[global::__DynamicallyInvokable]
		public SortedList(IDictionary<TKey, TValue> dictionary, IComparer<TKey> comparer)
			: this((dictionary != null) ? dictionary.Count : 0, comparer)
		{
			if (dictionary == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.dictionary);
			}
			dictionary.Keys.CopyTo(this.keys, 0);
			dictionary.Values.CopyTo(this.values, 0);
			Array.Sort<TKey, TValue>(this.keys, this.values, comparer);
			this._size = dictionary.Count;
		}

		/// <summary>Adds an element with the specified key and value into the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.Generic.SortedList`2" />.</exception>
		// Token: 0x06002454 RID: 9300 RVA: 0x000AA0F0 File Offset: 0x000A82F0
		[global::__DynamicallyInvokable]
		public void Add(TKey key, TValue value)
		{
			if (key == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
			}
			int num = Array.BinarySearch<TKey>(this.keys, 0, this._size, key, this.comparer);
			if (num >= 0)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Argument_AddingDuplicate);
			}
			this.Insert(~num, key, value);
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x000AA139 File Offset: 0x000A8339
		[global::__DynamicallyInvokable]
		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
		{
			this.Add(keyValuePair.Key, keyValuePair.Value);
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x000AA150 File Offset: 0x000A8350
		[global::__DynamicallyInvokable]
		bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
		{
			int num = this.IndexOfKey(keyValuePair.Key);
			return num >= 0 && EqualityComparer<TValue>.Default.Equals(this.values[num], keyValuePair.Value);
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x000AA194 File Offset: 0x000A8394
		[global::__DynamicallyInvokable]
		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
		{
			int num = this.IndexOfKey(keyValuePair.Key);
			if (num >= 0 && EqualityComparer<TValue>.Default.Equals(this.values[num], keyValuePair.Value))
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		/// <summary>Gets or sets the number of elements that the <see cref="T:System.Collections.Generic.SortedList`2" /> can contain.</summary>
		/// <returns>The number of elements that the <see cref="T:System.Collections.Generic.SortedList`2" /> can contain.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <see cref="P:System.Collections.Generic.SortedList`2.Capacity" /> is set to a value that is less than <see cref="P:System.Collections.Generic.SortedList`2.Count" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available on the system.</exception>
		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x000AA1DC File Offset: 0x000A83DC
		// (set) Token: 0x06002459 RID: 9305 RVA: 0x000AA1E8 File Offset: 0x000A83E8
		[global::__DynamicallyInvokable]
		public int Capacity
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.keys.Length;
			}
			[global::__DynamicallyInvokable]
			set
			{
				if (value != this.keys.Length)
				{
					if (value < this._size)
					{
						global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.value, global::System.ExceptionResource.ArgumentOutOfRange_SmallCapacity);
					}
					if (value > 0)
					{
						TKey[] array = new TKey[value];
						TValue[] array2 = new TValue[value];
						if (this._size > 0)
						{
							Array.Copy(this.keys, 0, array, 0, this._size);
							Array.Copy(this.values, 0, array2, 0, this._size);
						}
						this.keys = array;
						this.values = array2;
						return;
					}
					this.keys = SortedList<TKey, TValue>.emptyKeys;
					this.values = SortedList<TKey, TValue>.emptyValues;
				}
			}
		}

		/// <summary>Gets the <see cref="T:System.Collections.Generic.IComparer`1" /> for the sorted list.</summary>
		/// <returns>The <see cref="T:System.IComparable`1" /> for the current <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x0600245A RID: 9306 RVA: 0x000AA27A File Offset: 0x000A847A
		[global::__DynamicallyInvokable]
		public IComparer<TKey> Comparer
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.comparer;
			}
		}

		/// <summary>Adds an element with the provided key and value to the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.IDictionary" />.  
		/// -or-  
		/// <paramref name="value" /> is of a type that is not assignable to the value type <paramref name="TValue" /> of the <see cref="T:System.Collections.IDictionary" />.  
		/// -or-  
		/// An element with the same key already exists in the <see cref="T:System.Collections.IDictionary" />.</exception>
		// Token: 0x0600245B RID: 9307 RVA: 0x000AA284 File Offset: 0x000A8484
		[global::__DynamicallyInvokable]
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
			}
			global::System.ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TValue>(value, global::System.ExceptionArgument.value);
			try
			{
				TKey tkey = (TKey)((object)key);
				try
				{
					this.Add(tkey, (TValue)((object)value));
				}
				catch (InvalidCastException)
				{
					global::System.ThrowHelper.ThrowWrongValueTypeArgumentException(value, typeof(TValue));
				}
			}
			catch (InvalidCastException)
			{
				global::System.ThrowHelper.ThrowWrongKeyTypeArgumentException(key, typeof(TKey));
			}
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x0600245C RID: 9308 RVA: 0x000AA2FC File Offset: 0x000A84FC
		[global::__DynamicallyInvokable]
		public int Count
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this._size;
			}
		}

		/// <summary>Gets a collection containing the keys in the <see cref="T:System.Collections.Generic.SortedList`2" />, in sorted order.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.IList`1" /> containing the keys in the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x000AA304 File Offset: 0x000A8504
		[global::__DynamicallyInvokable]
		public IList<TKey> Keys
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x000AA30C File Offset: 0x000A850C
		[global::__DynamicallyInvokable]
		ICollection<TKey> IDictionary<TKey, TValue>.Keys
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x000AA314 File Offset: 0x000A8514
		[global::__DynamicallyInvokable]
		ICollection IDictionary.Keys
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x000AA31C File Offset: 0x000A851C
		[global::__DynamicallyInvokable]
		IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		/// <summary>Gets a collection containing the values in the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.IList`1" /> containing the values in the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x000AA324 File Offset: 0x000A8524
		[global::__DynamicallyInvokable]
		public IList<TValue> Values
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x000AA32C File Offset: 0x000A852C
		[global::__DynamicallyInvokable]
		ICollection<TValue> IDictionary<TKey, TValue>.Values
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x000AA334 File Offset: 0x000A8534
		[global::__DynamicallyInvokable]
		ICollection IDictionary.Values
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x000AA33C File Offset: 0x000A853C
		[global::__DynamicallyInvokable]
		IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000AA344 File Offset: 0x000A8544
		private SortedList<TKey, TValue>.KeyList GetKeyListHelper()
		{
			if (this.keyList == null)
			{
				this.keyList = new SortedList<TKey, TValue>.KeyList(this);
			}
			return this.keyList;
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000AA360 File Offset: 0x000A8560
		private SortedList<TKey, TValue>.ValueList GetValueListHelper()
		{
			if (this.valueList == null)
			{
				this.valueList = new SortedList<TKey, TValue>.ValueList(this);
			}
			return this.valueList;
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x000AA37C File Offset: 0x000A857C
		[global::__DynamicallyInvokable]
		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
		{
			[global::__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> is read-only; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.SortedList`2" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x000AA37F File Offset: 0x000A857F
		[global::__DynamicallyInvokable]
		bool IDictionary.IsReadOnly
		{
			[global::__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> has a fixed size; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.SortedList`2" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x000AA382 File Offset: 0x000A8582
		[global::__DynamicallyInvokable]
		bool IDictionary.IsFixedSize
		{
			[global::__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe).</summary>
		/// <returns>
		///   <see langword="true" /> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.SortedList`2" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x000AA385 File Offset: 0x000A8585
		[global::__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[global::__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.SortedList`2" />, this property always returns the current instance.</returns>
		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x000AA388 File Offset: 0x000A8588
		[global::__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[global::__DynamicallyInvokable]
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		// Token: 0x0600246C RID: 9324 RVA: 0x000AA3AA File Offset: 0x000A85AA
		[global::__DynamicallyInvokable]
		public void Clear()
		{
			this.version++;
			Array.Clear(this.keys, 0, this._size);
			Array.Clear(this.values, 0, this._size);
			this._size = 0;
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IDictionary" /> contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x0600246D RID: 9325 RVA: 0x000AA3E5 File Offset: 0x000A85E5
		[global::__DynamicallyInvokable]
		bool IDictionary.Contains(object key)
		{
			return SortedList<TKey, TValue>.IsCompatibleKey(key) && this.ContainsKey((TKey)((object)key));
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Generic.SortedList`2" /> contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedList`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x0600246E RID: 9326 RVA: 0x000AA3FD File Offset: 0x000A85FD
		[global::__DynamicallyInvokable]
		public bool ContainsKey(TKey key)
		{
			return this.IndexOfKey(key) >= 0;
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Generic.SortedList`2" /> contains a specific value.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedList`2" /> contains an element with the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600246F RID: 9327 RVA: 0x000AA40C File Offset: 0x000A860C
		[global::__DynamicallyInvokable]
		public bool ContainsValue(TValue value)
		{
			return this.IndexOfValue(value) >= 0;
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000AA41C File Offset: 0x000A861C
		[global::__DynamicallyInvokable]
		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			if (array == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.array);
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.arrayIndex, global::System.ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - arrayIndex < this.Count)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			for (int i = 0; i < this.Count; i++)
			{
				KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(this.keys[i], this.values[i]);
				array[arrayIndex + i] = keyValuePair;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002471 RID: 9329 RVA: 0x000AA494 File Offset: 0x000A8694
		[global::__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.array);
			}
			if (array.Rank != 1)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Arg_RankMultiDimNotSupported);
			}
			if (array.GetLowerBound(0) != 0)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Arg_NonZeroLowerBound);
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.arrayIndex, global::System.ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - arrayIndex < this.Count)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			KeyValuePair<TKey, TValue>[] array2 = array as KeyValuePair<TKey, TValue>[];
			if (array2 != null)
			{
				for (int i = 0; i < this.Count; i++)
				{
					array2[i + arrayIndex] = new KeyValuePair<TKey, TValue>(this.keys[i], this.values[i]);
				}
				return;
			}
			object[] array3 = array as object[];
			if (array3 == null)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Argument_InvalidArrayType);
			}
			try
			{
				for (int j = 0; j < this.Count; j++)
				{
					array3[j + arrayIndex] = new KeyValuePair<TKey, TValue>(this.keys[j], this.values[j]);
				}
			}
			catch (ArrayTypeMismatchException)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Argument_InvalidArrayType);
			}
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000AA59C File Offset: 0x000A879C
		private void EnsureCapacity(int min)
		{
			int num = ((this.keys.Length == 0) ? 4 : (this.keys.Length * 2));
			if (num > 2146435071)
			{
				num = 2146435071;
			}
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000AA5DB File Offset: 0x000A87DB
		private TValue GetByIndex(int index)
		{
			if (index < 0 || index >= this._size)
			{
				global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.index, global::System.ExceptionResource.ArgumentOutOfRange_Index);
			}
			return this.values[index];
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerator`1" /> of type <see cref="T:System.Collections.Generic.KeyValuePair`2" /> for the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x06002474 RID: 9332 RVA: 0x000AA5FF File Offset: 0x000A87FF
		[global::__DynamicallyInvokable]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000AA60D File Offset: 0x000A880D
		[global::__DynamicallyInvokable]
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 1);
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x06002476 RID: 9334 RVA: 0x000AA61B File Offset: 0x000A881B
		[global::__DynamicallyInvokable]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 2);
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06002477 RID: 9335 RVA: 0x000AA629 File Offset: 0x000A8829
		[global::__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x000AA637 File Offset: 0x000A8837
		private TKey GetKey(int index)
		{
			if (index < 0 || index >= this._size)
			{
				global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.index, global::System.ExceptionResource.ArgumentOutOfRange_Index);
			}
			return this.keys[index];
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, a get operation throws a <see cref="T:System.Collections.Generic.KeyNotFoundException" /> and a set operation creates a new element using the specified key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is retrieved and <paramref name="key" /> does not exist in the collection.</exception>
		// Token: 0x17000936 RID: 2358
		[global::__DynamicallyInvokable]
		public TValue this[TKey key]
		{
			[global::__DynamicallyInvokable]
			get
			{
				int num = this.IndexOfKey(key);
				if (num >= 0)
				{
					return this.values[num];
				}
				global::System.ThrowHelper.ThrowKeyNotFoundException();
				return default(TValue);
			}
			[global::__DynamicallyInvokable]
			set
			{
				if (key == null)
				{
					global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
				}
				int num = Array.BinarySearch<TKey>(this.keys, 0, this._size, key, this.comparer);
				if (num >= 0)
				{
					this.values[num] = value;
					this.version++;
					return;
				}
				this.Insert(~num, key, value);
			}
		}

		/// <summary>Gets or sets the element with the specified key.</summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <returns>The element with the specified key, or <see langword="null" /> if <paramref name="key" /> is not in the dictionary or <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A value is being assigned, and <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.SortedList`2" />.  
		///  -or-  
		///  A value is being assigned, and <paramref name="value" /> is of a type that is not assignable to the value type <paramref name="TValue" /> of the <see cref="T:System.Collections.Generic.SortedList`2" />.</exception>
		// Token: 0x17000937 RID: 2359
		[global::__DynamicallyInvokable]
		object IDictionary.this[object key]
		{
			[global::__DynamicallyInvokable]
			get
			{
				if (SortedList<TKey, TValue>.IsCompatibleKey(key))
				{
					int num = this.IndexOfKey((TKey)((object)key));
					if (num >= 0)
					{
						return this.values[num];
					}
				}
				return null;
			}
			[global::__DynamicallyInvokable]
			set
			{
				if (!SortedList<TKey, TValue>.IsCompatibleKey(key))
				{
					global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
				}
				global::System.ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TValue>(value, global::System.ExceptionArgument.value);
				try
				{
					TKey tkey = (TKey)((object)key);
					try
					{
						this[tkey] = (TValue)((object)value);
					}
					catch (InvalidCastException)
					{
						global::System.ThrowHelper.ThrowWrongValueTypeArgumentException(value, typeof(TValue));
					}
				}
				catch (InvalidCastException)
				{
					global::System.ThrowHelper.ThrowWrongKeyTypeArgumentException(key, typeof(TKey));
				}
			}
		}

		/// <summary>Searches for the specified key and returns the zero-based index within the entire <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />.</param>
		/// <returns>The zero-based index of <paramref name="key" /> within the entire <see cref="T:System.Collections.Generic.SortedList`2" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x0600247D RID: 9341 RVA: 0x000AA7AC File Offset: 0x000A89AC
		[global::__DynamicallyInvokable]
		public int IndexOfKey(TKey key)
		{
			if (key == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
			}
			int num = Array.BinarySearch<TKey>(this.keys, 0, this._size, key, this.comparer);
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		/// <summary>Searches for the specified value and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />.  The value can be <see langword="null" /> for reference types.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Collections.Generic.SortedList`2" />, if found; otherwise, -1.</returns>
		// Token: 0x0600247E RID: 9342 RVA: 0x000AA7E8 File Offset: 0x000A89E8
		[global::__DynamicallyInvokable]
		public int IndexOfValue(TValue value)
		{
			return Array.IndexOf<TValue>(this.values, value, 0, this._size);
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x000AA800 File Offset: 0x000A8A00
		private void Insert(int index, TKey key, TValue value)
		{
			if (this._size == this.keys.Length)
			{
				this.EnsureCapacity(this._size + 1);
			}
			if (index < this._size)
			{
				Array.Copy(this.keys, index, this.keys, index + 1, this._size - index);
				Array.Copy(this.values, index, this.values, index + 1, this._size - index);
			}
			this.keys[index] = key;
			this.values[index] = value;
			this._size++;
			this.version++;
		}

		/// <summary>Gets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedList`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002480 RID: 9344 RVA: 0x000AA8A4 File Offset: 0x000A8AA4
		[global::__DynamicallyInvokable]
		public bool TryGetValue(TKey key, out TValue value)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				value = this.values[num];
				return true;
			}
			value = default(TValue);
			return false;
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Generic.SortedList`2.Count" />.</exception>
		// Token: 0x06002481 RID: 9345 RVA: 0x000AA8DC File Offset: 0x000A8ADC
		[global::__DynamicallyInvokable]
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this._size)
			{
				global::System.ThrowHelper.ThrowArgumentOutOfRangeException(global::System.ExceptionArgument.index, global::System.ExceptionResource.ArgumentOutOfRange_Index);
			}
			this._size--;
			if (index < this._size)
			{
				Array.Copy(this.keys, index + 1, this.keys, index, this._size - index);
				Array.Copy(this.values, index + 1, this.values, index, this._size - index);
			}
			this.keys[this._size] = default(TKey);
			this.values[this._size] = default(TValue);
			this.version++;
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>
		///   <see langword="true" /> if the element is successfully removed; otherwise, <see langword="false" />.  This method also returns <see langword="false" /> if <paramref name="key" /> was not found in the original <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002482 RID: 9346 RVA: 0x000AA994 File Offset: 0x000A8B94
		[global::__DynamicallyInvokable]
		public bool Remove(TKey key)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
			return num >= 0;
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002483 RID: 9347 RVA: 0x000AA9BB File Offset: 0x000A8BBB
		[global::__DynamicallyInvokable]
		void IDictionary.Remove(object key)
		{
			if (SortedList<TKey, TValue>.IsCompatibleKey(key))
			{
				this.Remove((TKey)((object)key));
			}
		}

		/// <summary>Sets the capacity to the actual number of elements in the <see cref="T:System.Collections.Generic.SortedList`2" />, if that number is less than 90 percent of current capacity.</summary>
		// Token: 0x06002484 RID: 9348 RVA: 0x000AA9D4 File Offset: 0x000A8BD4
		[global::__DynamicallyInvokable]
		public void TrimExcess()
		{
			int num = (int)((double)this.keys.Length * 0.9);
			if (this._size < num)
			{
				this.Capacity = this._size;
			}
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000AAA0B File Offset: 0x000A8C0B
		private static bool IsCompatibleKey(object key)
		{
			if (key == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
			}
			return key is TKey;
		}

		// Token: 0x04002000 RID: 8192
		private TKey[] keys;

		// Token: 0x04002001 RID: 8193
		private TValue[] values;

		// Token: 0x04002002 RID: 8194
		private int _size;

		// Token: 0x04002003 RID: 8195
		private int version;

		// Token: 0x04002004 RID: 8196
		private IComparer<TKey> comparer;

		// Token: 0x04002005 RID: 8197
		private SortedList<TKey, TValue>.KeyList keyList;

		// Token: 0x04002006 RID: 8198
		private SortedList<TKey, TValue>.ValueList valueList;

		// Token: 0x04002007 RID: 8199
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002008 RID: 8200
		private static TKey[] emptyKeys = new TKey[0];

		// Token: 0x04002009 RID: 8201
		private static TValue[] emptyValues = new TValue[0];

		// Token: 0x0400200A RID: 8202
		private const int _defaultCapacity = 4;

		// Token: 0x0400200B RID: 8203
		private const int MaxArrayLength = 2146435071;

		// Token: 0x020007F2 RID: 2034
		[Serializable]
		private struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
		{
			// Token: 0x0600440A RID: 17418 RVA: 0x0011DB4E File Offset: 0x0011BD4E
			internal Enumerator(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType)
			{
				this._sortedList = sortedList;
				this.index = 0;
				this.version = this._sortedList.version;
				this.getEnumeratorRetType = getEnumeratorRetType;
				this.key = default(TKey);
				this.value = default(TValue);
			}

			// Token: 0x0600440B RID: 17419 RVA: 0x0011DB8E File Offset: 0x0011BD8E
			public void Dispose()
			{
				this.index = 0;
				this.key = default(TKey);
				this.value = default(TValue);
			}

			// Token: 0x17000F6F RID: 3951
			// (get) Token: 0x0600440C RID: 17420 RVA: 0x0011DBAF File Offset: 0x0011BDAF
			object IDictionaryEnumerator.Key
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.key;
				}
			}

			// Token: 0x0600440D RID: 17421 RVA: 0x0011DBE0 File Offset: 0x0011BDE0
			public bool MoveNext()
			{
				if (this.version != this._sortedList.version)
				{
					global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.index < this._sortedList.Count)
				{
					this.key = this._sortedList.keys[this.index];
					this.value = this._sortedList.values[this.index];
					this.index++;
					return true;
				}
				this.index = this._sortedList.Count + 1;
				this.key = default(TKey);
				this.value = default(TValue);
				return false;
			}

			// Token: 0x17000F70 RID: 3952
			// (get) Token: 0x0600440E RID: 17422 RVA: 0x0011DC90 File Offset: 0x0011BE90
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return new DictionaryEntry(this.key, this.value);
				}
			}

			// Token: 0x17000F71 RID: 3953
			// (get) Token: 0x0600440F RID: 17423 RVA: 0x0011DCDC File Offset: 0x0011BEDC
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return new KeyValuePair<TKey, TValue>(this.key, this.value);
				}
			}

			// Token: 0x17000F72 RID: 3954
			// (get) Token: 0x06004410 RID: 17424 RVA: 0x0011DCF0 File Offset: 0x0011BEF0
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					if (this.getEnumeratorRetType == 2)
					{
						return new DictionaryEntry(this.key, this.value);
					}
					return new KeyValuePair<TKey, TValue>(this.key, this.value);
				}
			}

			// Token: 0x17000F73 RID: 3955
			// (get) Token: 0x06004411 RID: 17425 RVA: 0x0011DD61 File Offset: 0x0011BF61
			object IDictionaryEnumerator.Value
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.value;
				}
			}

			// Token: 0x06004412 RID: 17426 RVA: 0x0011DD92 File Offset: 0x0011BF92
			void IEnumerator.Reset()
			{
				if (this.version != this._sortedList.version)
				{
					global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.index = 0;
				this.key = default(TKey);
				this.value = default(TValue);
			}

			// Token: 0x040034FC RID: 13564
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x040034FD RID: 13565
			private TKey key;

			// Token: 0x040034FE RID: 13566
			private TValue value;

			// Token: 0x040034FF RID: 13567
			private int index;

			// Token: 0x04003500 RID: 13568
			private int version;

			// Token: 0x04003501 RID: 13569
			private int getEnumeratorRetType;

			// Token: 0x04003502 RID: 13570
			internal const int KeyValuePair = 1;

			// Token: 0x04003503 RID: 13571
			internal const int DictEntry = 2;
		}

		// Token: 0x020007F3 RID: 2035
		[Serializable]
		private sealed class SortedListKeyEnumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			// Token: 0x06004413 RID: 17427 RVA: 0x0011DDCD File Offset: 0x0011BFCD
			internal SortedListKeyEnumerator(SortedList<TKey, TValue> sortedList)
			{
				this._sortedList = sortedList;
				this.version = sortedList.version;
			}

			// Token: 0x06004414 RID: 17428 RVA: 0x0011DDE8 File Offset: 0x0011BFE8
			public void Dispose()
			{
				this.index = 0;
				this.currentKey = default(TKey);
			}

			// Token: 0x06004415 RID: 17429 RVA: 0x0011DE00 File Offset: 0x0011C000
			public bool MoveNext()
			{
				if (this.version != this._sortedList.version)
				{
					global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.index < this._sortedList.Count)
				{
					this.currentKey = this._sortedList.keys[this.index];
					this.index++;
					return true;
				}
				this.index = this._sortedList.Count + 1;
				this.currentKey = default(TKey);
				return false;
			}

			// Token: 0x17000F74 RID: 3956
			// (get) Token: 0x06004416 RID: 17430 RVA: 0x0011DE86 File Offset: 0x0011C086
			public TKey Current
			{
				get
				{
					return this.currentKey;
				}
			}

			// Token: 0x17000F75 RID: 3957
			// (get) Token: 0x06004417 RID: 17431 RVA: 0x0011DE8E File Offset: 0x0011C08E
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.currentKey;
				}
			}

			// Token: 0x06004418 RID: 17432 RVA: 0x0011DEBF File Offset: 0x0011C0BF
			void IEnumerator.Reset()
			{
				if (this.version != this._sortedList.version)
				{
					global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.index = 0;
				this.currentKey = default(TKey);
			}

			// Token: 0x04003504 RID: 13572
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x04003505 RID: 13573
			private int index;

			// Token: 0x04003506 RID: 13574
			private int version;

			// Token: 0x04003507 RID: 13575
			private TKey currentKey;
		}

		// Token: 0x020007F4 RID: 2036
		[Serializable]
		private sealed class SortedListValueEnumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			// Token: 0x06004419 RID: 17433 RVA: 0x0011DEEE File Offset: 0x0011C0EE
			internal SortedListValueEnumerator(SortedList<TKey, TValue> sortedList)
			{
				this._sortedList = sortedList;
				this.version = sortedList.version;
			}

			// Token: 0x0600441A RID: 17434 RVA: 0x0011DF09 File Offset: 0x0011C109
			public void Dispose()
			{
				this.index = 0;
				this.currentValue = default(TValue);
			}

			// Token: 0x0600441B RID: 17435 RVA: 0x0011DF20 File Offset: 0x0011C120
			public bool MoveNext()
			{
				if (this.version != this._sortedList.version)
				{
					global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.index < this._sortedList.Count)
				{
					this.currentValue = this._sortedList.values[this.index];
					this.index++;
					return true;
				}
				this.index = this._sortedList.Count + 1;
				this.currentValue = default(TValue);
				return false;
			}

			// Token: 0x17000F76 RID: 3958
			// (get) Token: 0x0600441C RID: 17436 RVA: 0x0011DFA6 File Offset: 0x0011C1A6
			public TValue Current
			{
				get
				{
					return this.currentValue;
				}
			}

			// Token: 0x17000F77 RID: 3959
			// (get) Token: 0x0600441D RID: 17437 RVA: 0x0011DFAE File Offset: 0x0011C1AE
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.currentValue;
				}
			}

			// Token: 0x0600441E RID: 17438 RVA: 0x0011DFDF File Offset: 0x0011C1DF
			void IEnumerator.Reset()
			{
				if (this.version != this._sortedList.version)
				{
					global::System.ThrowHelper.ThrowInvalidOperationException(global::System.ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.index = 0;
				this.currentValue = default(TValue);
			}

			// Token: 0x04003508 RID: 13576
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x04003509 RID: 13577
			private int index;

			// Token: 0x0400350A RID: 13578
			private int version;

			// Token: 0x0400350B RID: 13579
			private TValue currentValue;
		}

		// Token: 0x020007F5 RID: 2037
		[DebuggerTypeProxy(typeof(System_DictionaryKeyCollectionDebugView<, >))]
		[DebuggerDisplay("Count = {Count}")]
		[Serializable]
		private sealed class KeyList : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection
		{
			// Token: 0x0600441F RID: 17439 RVA: 0x0011E00E File Offset: 0x0011C20E
			internal KeyList(SortedList<TKey, TValue> dictionary)
			{
				this._dict = dictionary;
			}

			// Token: 0x17000F78 RID: 3960
			// (get) Token: 0x06004420 RID: 17440 RVA: 0x0011E01D File Offset: 0x0011C21D
			public int Count
			{
				get
				{
					return this._dict._size;
				}
			}

			// Token: 0x17000F79 RID: 3961
			// (get) Token: 0x06004421 RID: 17441 RVA: 0x0011E02A File Offset: 0x0011C22A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000F7A RID: 3962
			// (get) Token: 0x06004422 RID: 17442 RVA: 0x0011E02D File Offset: 0x0011C22D
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000F7B RID: 3963
			// (get) Token: 0x06004423 RID: 17443 RVA: 0x0011E030 File Offset: 0x0011C230
			object ICollection.SyncRoot
			{
				get
				{
					return ((ICollection)this._dict).SyncRoot;
				}
			}

			// Token: 0x06004424 RID: 17444 RVA: 0x0011E03D File Offset: 0x0011C23D
			public void Add(TKey key)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004425 RID: 17445 RVA: 0x0011E046 File Offset: 0x0011C246
			public void Clear()
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004426 RID: 17446 RVA: 0x0011E04F File Offset: 0x0011C24F
			public bool Contains(TKey key)
			{
				return this._dict.ContainsKey(key);
			}

			// Token: 0x06004427 RID: 17447 RVA: 0x0011E05D File Offset: 0x0011C25D
			public void CopyTo(TKey[] array, int arrayIndex)
			{
				Array.Copy(this._dict.keys, 0, array, arrayIndex, this._dict.Count);
			}

			// Token: 0x06004428 RID: 17448 RVA: 0x0011E080 File Offset: 0x0011C280
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
				if (array != null && array.Rank != 1)
				{
					global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Arg_RankMultiDimNotSupported);
				}
				try
				{
					Array.Copy(this._dict.keys, 0, array, arrayIndex, this._dict.Count);
				}
				catch (ArrayTypeMismatchException)
				{
					global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Argument_InvalidArrayType);
				}
			}

			// Token: 0x06004429 RID: 17449 RVA: 0x0011E0DC File Offset: 0x0011C2DC
			public void Insert(int index, TKey value)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x17000F7C RID: 3964
			public TKey this[int index]
			{
				get
				{
					return this._dict.GetKey(index);
				}
				set
				{
					global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_KeyCollectionSet);
				}
			}

			// Token: 0x0600442C RID: 17452 RVA: 0x0011E0FC File Offset: 0x0011C2FC
			public IEnumerator<TKey> GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListKeyEnumerator(this._dict);
			}

			// Token: 0x0600442D RID: 17453 RVA: 0x0011E109 File Offset: 0x0011C309
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListKeyEnumerator(this._dict);
			}

			// Token: 0x0600442E RID: 17454 RVA: 0x0011E118 File Offset: 0x0011C318
			public int IndexOf(TKey key)
			{
				if (key == null)
				{
					global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.key);
				}
				int num = Array.BinarySearch<TKey>(this._dict.keys, 0, this._dict.Count, key, this._dict.comparer);
				if (num >= 0)
				{
					return num;
				}
				return -1;
			}

			// Token: 0x0600442F RID: 17455 RVA: 0x0011E163 File Offset: 0x0011C363
			public bool Remove(TKey key)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
				return false;
			}

			// Token: 0x06004430 RID: 17456 RVA: 0x0011E16D File Offset: 0x0011C36D
			public void RemoveAt(int index)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x0400350C RID: 13580
			private SortedList<TKey, TValue> _dict;
		}

		// Token: 0x020007F6 RID: 2038
		[DebuggerTypeProxy(typeof(System_DictionaryValueCollectionDebugView<, >))]
		[DebuggerDisplay("Count = {Count}")]
		[Serializable]
		private sealed class ValueList : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection
		{
			// Token: 0x06004431 RID: 17457 RVA: 0x0011E176 File Offset: 0x0011C376
			internal ValueList(SortedList<TKey, TValue> dictionary)
			{
				this._dict = dictionary;
			}

			// Token: 0x17000F7D RID: 3965
			// (get) Token: 0x06004432 RID: 17458 RVA: 0x0011E185 File Offset: 0x0011C385
			public int Count
			{
				get
				{
					return this._dict._size;
				}
			}

			// Token: 0x17000F7E RID: 3966
			// (get) Token: 0x06004433 RID: 17459 RVA: 0x0011E192 File Offset: 0x0011C392
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000F7F RID: 3967
			// (get) Token: 0x06004434 RID: 17460 RVA: 0x0011E195 File Offset: 0x0011C395
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000F80 RID: 3968
			// (get) Token: 0x06004435 RID: 17461 RVA: 0x0011E198 File Offset: 0x0011C398
			object ICollection.SyncRoot
			{
				get
				{
					return ((ICollection)this._dict).SyncRoot;
				}
			}

			// Token: 0x06004436 RID: 17462 RVA: 0x0011E1A5 File Offset: 0x0011C3A5
			public void Add(TValue key)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004437 RID: 17463 RVA: 0x0011E1AE File Offset: 0x0011C3AE
			public void Clear()
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004438 RID: 17464 RVA: 0x0011E1B7 File Offset: 0x0011C3B7
			public bool Contains(TValue value)
			{
				return this._dict.ContainsValue(value);
			}

			// Token: 0x06004439 RID: 17465 RVA: 0x0011E1C5 File Offset: 0x0011C3C5
			public void CopyTo(TValue[] array, int arrayIndex)
			{
				Array.Copy(this._dict.values, 0, array, arrayIndex, this._dict.Count);
			}

			// Token: 0x0600443A RID: 17466 RVA: 0x0011E1E8 File Offset: 0x0011C3E8
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
				if (array != null && array.Rank != 1)
				{
					global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Arg_RankMultiDimNotSupported);
				}
				try
				{
					Array.Copy(this._dict.values, 0, array, arrayIndex, this._dict.Count);
				}
				catch (ArrayTypeMismatchException)
				{
					global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Argument_InvalidArrayType);
				}
			}

			// Token: 0x0600443B RID: 17467 RVA: 0x0011E244 File Offset: 0x0011C444
			public void Insert(int index, TValue value)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x17000F81 RID: 3969
			public TValue this[int index]
			{
				get
				{
					return this._dict.GetByIndex(index);
				}
				set
				{
					global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
				}
			}

			// Token: 0x0600443E RID: 17470 RVA: 0x0011E264 File Offset: 0x0011C464
			public IEnumerator<TValue> GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListValueEnumerator(this._dict);
			}

			// Token: 0x0600443F RID: 17471 RVA: 0x0011E271 File Offset: 0x0011C471
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListValueEnumerator(this._dict);
			}

			// Token: 0x06004440 RID: 17472 RVA: 0x0011E27E File Offset: 0x0011C47E
			public int IndexOf(TValue value)
			{
				return Array.IndexOf<TValue>(this._dict.values, value, 0, this._dict.Count);
			}

			// Token: 0x06004441 RID: 17473 RVA: 0x0011E29D File Offset: 0x0011C49D
			public bool Remove(TValue value)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
				return false;
			}

			// Token: 0x06004442 RID: 17474 RVA: 0x0011E2A7 File Offset: 0x0011C4A7
			public void RemoveAt(int index)
			{
				global::System.ThrowHelper.ThrowNotSupportedException(global::System.ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x0400350D RID: 13581
			private SortedList<TKey, TValue> _dict;
		}
	}
}
