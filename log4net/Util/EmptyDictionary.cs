using System;
using System.Collections;

namespace log4net.Util
{
	/// <summary>
	/// An always empty <see cref="T:System.Collections.IDictionary" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A singleton implementation of the <see cref="T:System.Collections.IDictionary" />
	/// interface that always represents an empty collection.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000F8 RID: 248
	[Serializable]
	public sealed class EmptyDictionary : IDictionary, ICollection, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.EmptyDictionary" /> class. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses a private access modifier to enforce the singleton pattern.
		/// </para>
		/// </remarks>
		// Token: 0x060006F7 RID: 1783 RVA: 0x00016211 File Offset: 0x00014411
		private EmptyDictionary()
		{
		}

		/// <summary>
		/// Gets the singleton instance of the <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </summary>
		/// <returns>The singleton instance of the <see cref="T:log4net.Util.EmptyDictionary" />.</returns>
		/// <remarks>
		/// <para>
		/// Gets the singleton instance of the <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </para>
		/// </remarks>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00016219 File Offset: 0x00014419
		public static EmptyDictionary Instance
		{
			get
			{
				return EmptyDictionary.s_instance;
			}
		}

		/// <summary>
		/// Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an 
		/// <see cref="T:System.Array" />, starting at a particular Array index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> 
		/// that is the destination of the elements copied from 
		/// <see cref="T:System.Collections.ICollection" />. The Array must have zero-based 
		/// indexing.</param>
		/// <param name="index">The zero-based index in array at which 
		/// copying begins.</param>
		/// <remarks>
		/// <para>
		/// As the collection is empty no values are copied into the array.
		/// </para>
		/// </remarks>
		// Token: 0x060006F9 RID: 1785 RVA: 0x00016220 File Offset: 0x00014420
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>
		/// Gets a value indicating if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe).
		/// </summary>
		/// <value>
		/// <b>true</b> if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread-safe); otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>
		/// For the <see cref="T:log4net.Util.EmptyCollection" /> this property is always <b>true</b>.
		/// </para>
		/// </remarks>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x00016222 File Offset: 0x00014422
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:System.Collections.ICollection" />
		/// </summary>
		/// <value>
		/// The number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// As the collection is empty the <see cref="P:log4net.Util.EmptyDictionary.Count" /> is always <c>0</c>.
		/// </para>
		/// </remarks>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00016225 File Offset: 0x00014425
		public int Count
		{
			get
			{
				return 0;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value>
		/// An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// As the collection is empty and thread safe and synchronized this instance is also
		/// the <see cref="P:log4net.Util.EmptyDictionary.SyncRoot" /> object.
		/// </para>
		/// </remarks>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x00016228 File Offset: 0x00014428
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Returns an enumerator that can iterate through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> that can be used to 
		/// iterate through the collection.
		/// </returns>
		/// <remarks>
		/// <para>
		/// As the collection is empty a <see cref="T:log4net.Util.NullEnumerator" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x060006FD RID: 1789 RVA: 0x0001622B File Offset: 0x0001442B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		/// <summary>
		/// Adds an element with the provided key and value to the 
		/// <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		/// <remarks>
		/// <para>
		/// As the collection is empty no new values can be added. A <see cref="T:System.InvalidOperationException" />
		/// is thrown if this method is called.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">This dictionary is always empty and cannot be modified.</exception>
		// Token: 0x060006FE RID: 1790 RVA: 0x00016232 File Offset: 0x00014432
		public void Add(object key, object value)
		{
			throw new InvalidOperationException();
		}

		/// <summary>
		/// Removes all elements from the <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </summary>
		/// <remarks>
		/// <para>
		/// As the collection is empty no values can be removed. A <see cref="T:System.InvalidOperationException" />
		/// is thrown if this method is called.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">This dictionary is always empty and cannot be modified.</exception>
		// Token: 0x060006FF RID: 1791 RVA: 0x00016239 File Offset: 0x00014439
		public void Clear()
		{
			throw new InvalidOperationException();
		}

		/// <summary>
		/// Determines whether the <see cref="T:log4net.Util.EmptyDictionary" /> contains an element 
		/// with the specified key.
		/// </summary>
		/// <param name="key">The key to locate in the <see cref="T:log4net.Util.EmptyDictionary" />.</param>
		/// <returns><c>false</c></returns>
		/// <remarks>
		/// <para>
		/// As the collection is empty the <see cref="M:log4net.Util.EmptyDictionary.Contains(System.Object)" /> method always returns <c>false</c>.
		/// </para>
		/// </remarks>
		// Token: 0x06000700 RID: 1792 RVA: 0x00016240 File Offset: 0x00014440
		public bool Contains(object key)
		{
			return false;
		}

		/// <summary>
		/// Returns an enumerator that can iterate through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> that can be used to 
		/// iterate through the collection.
		/// </returns>
		/// <remarks>
		/// <para>
		/// As the collection is empty a <see cref="T:log4net.Util.NullEnumerator" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x06000701 RID: 1793 RVA: 0x00016243 File Offset: 0x00014443
		public IDictionaryEnumerator GetEnumerator()
		{
			return NullDictionaryEnumerator.Instance;
		}

		/// <summary>
		/// Removes the element with the specified key from the <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <remarks>
		/// <para>
		/// As the collection is empty no values can be removed. A <see cref="T:System.InvalidOperationException" />
		/// is thrown if this method is called.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">This dictionary is always empty and cannot be modified.</exception>
		// Token: 0x06000702 RID: 1794 RVA: 0x0001624A File Offset: 0x0001444A
		public void Remove(object key)
		{
			throw new InvalidOperationException();
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:log4net.Util.EmptyDictionary" /> has a fixed size.
		/// </summary>
		/// <value><c>true</c></value>
		/// <remarks>
		/// <para>
		/// As the collection is empty <see cref="P:log4net.Util.EmptyDictionary.IsFixedSize" /> always returns <c>true</c>.
		/// </para>
		/// </remarks>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00016251 File Offset: 0x00014451
		public bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:log4net.Util.EmptyDictionary" /> is read-only.
		/// </summary>
		/// <value><c>true</c></value>
		/// <remarks>
		/// <para>
		/// As the collection is empty <see cref="P:log4net.Util.EmptyDictionary.IsReadOnly" /> always returns <c>true</c>.
		/// </para>
		/// </remarks>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00016254 File Offset: 0x00014454
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </summary>
		/// <value>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:log4net.Util.EmptyDictionary" />.</value>
		/// <remarks>
		/// <para>
		/// As the collection is empty a <see cref="T:log4net.Util.EmptyCollection" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00016257 File Offset: 0x00014457
		public ICollection Keys
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> containing the values of the <see cref="T:log4net.Util.EmptyDictionary" />.
		/// </summary>
		/// <value>An <see cref="T:System.Collections.ICollection" /> containing the values of the <see cref="T:log4net.Util.EmptyDictionary" />.</value>
		/// <remarks>
		/// <para>
		/// As the collection is empty a <see cref="T:log4net.Util.EmptyCollection" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x0001625E File Offset: 0x0001445E
		public ICollection Values
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		/// <summary>
		/// Gets or sets the element with the specified key.
		/// </summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <value><c>null</c></value>
		/// <remarks>
		/// <para>
		/// As the collection is empty no values can be looked up or stored. 
		/// If the index getter is called then <c>null</c> is returned.
		/// A <see cref="T:System.InvalidOperationException" /> is thrown if the setter is called.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.InvalidOperationException">This dictionary is always empty and cannot be modified.</exception>
		// Token: 0x17000179 RID: 377
		public object this[object key]
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		/// <summary>
		/// The singleton instance of the empty dictionary.
		/// </summary>
		// Token: 0x040002AC RID: 684
		private static readonly EmptyDictionary s_instance = new EmptyDictionary();
	}
}
