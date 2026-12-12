using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.WebPages.Scope
{
	/// <summary>Represents a collection of keys and values that are used to store data at different scope levels (local, global, and so on).</summary>
	// Token: 0x02000073 RID: 115
	public class ScopeStorageDictionary : IDictionary<object, object>, ICollection<KeyValuePair<object, object>>, IEnumerable<KeyValuePair<object, object>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> class.</summary>
		// Token: 0x0600036A RID: 874 RVA: 0x0000C009 File Offset: 0x0000A209
		public ScopeStorageDictionary()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> class using the specified base scope.</summary>
		/// <param name="baseScope">The base scope.</param>
		// Token: 0x0600036B RID: 875 RVA: 0x0000C012 File Offset: 0x0000A212
		public ScopeStorageDictionary(IDictionary<object, object> baseScope)
			: this(baseScope, new Dictionary<object, object>(ScopeStorageComparer.Instance))
		{
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000C025 File Offset: 0x0000A225
		internal ScopeStorageDictionary(IDictionary<object, object> baseScope, IDictionary<object, object> backingStore)
		{
			this._baseScope = baseScope;
			this._backingStore = backingStore;
		}

		/// <summary>Gets the dictionary that stores the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object data.</summary>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000C03B File Offset: 0x0000A23B
		protected IDictionary<object, object> BackingStore
		{
			get
			{
				return this._backingStore;
			}
		}

		/// <summary>Gets the base scope for the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object.</summary>
		/// <returns>The base scope for the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000C043 File Offset: 0x0000A243
		protected IDictionary<object, object> BaseScope
		{
			get
			{
				return this._baseScope;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Generic.List`1" /> object that contains the keys from the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>An object that contains that contains the keys.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000C054 File Offset: 0x0000A254
		public virtual ICollection<object> Keys
		{
			get
			{
				return (from item in this.GetItems()
					select item.Key).ToList<object>();
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Generic.List`1" /> object that contains the values from the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>The object that contains the values.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000C08C File Offset: 0x0000A28C
		public virtual ICollection<object> Values
		{
			get
			{
				return (from item in this.GetItems()
					select item.Value).ToList<object>();
			}
		}

		/// <summary>Gets the number of key/value pairs that are in the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>The number of key/value pairs.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000C0BB File Offset: 0x0000A2BB
		public virtual int Count
		{
			get
			{
				return this.GetItems().Count<KeyValuePair<object, object>>();
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object is read-only.</summary>
		/// <returns>true if the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object is read-only; otherwise, false.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the element that is associated with the specified key.</summary>
		/// <returns>The element that has the specified key.</returns>
		// Token: 0x170000B0 RID: 176
		public object this[object key]
		{
			get
			{
				object obj;
				this.TryGetValue(key, out obj);
				return obj;
			}
			set
			{
				this.SetValue(key, value);
			}
		}

		/// <summary>Sets a value using the specified key in the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		// Token: 0x06000375 RID: 885 RVA: 0x0000C0EE File Offset: 0x0000A2EE
		public virtual void SetValue(object key, object value)
		{
			this._backingStore[key] = value;
		}

		/// <summary>Gets the value that is associated with the specified key from the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>true if the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects contain an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key.</param>
		/// <param name="value">When this method returns, if the key is found, contains the value that is associated with the specified key; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		// Token: 0x06000376 RID: 886 RVA: 0x0000C0FD File Offset: 0x0000A2FD
		public virtual bool TryGetValue(object key, out object value)
		{
			return this._backingStore.TryGetValue(key, out value) || (this._baseScope != null && this._baseScope.TryGetValue(key, out value));
		}

		/// <summary>Removes the value that has the specified key from the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>true if the key/value pair is removed, or false if <paramref name="key" /> is not found in the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</returns>
		/// <param name="key">The key.</param>
		// Token: 0x06000377 RID: 887 RVA: 0x0000C127 File Offset: 0x0000A327
		public virtual bool Remove(object key)
		{
			return this._backingStore.Remove(key);
		}

		/// <summary>Returns an enumerator that can be used to iterate through concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerator" /> object.</returns>
		// Token: 0x06000378 RID: 888 RVA: 0x0000C135 File Offset: 0x0000A335
		public virtual IEnumerator<KeyValuePair<object, object>> GetEnumerator()
		{
			return this.GetItems().GetEnumerator();
		}

		/// <summary>Returns an enumerator for the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>The enumerator.</returns>
		// Token: 0x06000379 RID: 889 RVA: 0x0000C142 File Offset: 0x0000A342
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Adds the specified key and specified value to the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object.</summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		// Token: 0x0600037A RID: 890 RVA: 0x0000C14A File Offset: 0x0000A34A
		public virtual void Add(object key, object value)
		{
			this.SetValue(key, value);
		}

		/// <summary>Returns a value that indicates whether the specified key exists in the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object or in the <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> object.</summary>
		/// <returns>true if the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object or the <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> object contains an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key.</param>
		// Token: 0x0600037B RID: 891 RVA: 0x0000C154 File Offset: 0x0000A354
		public virtual bool ContainsKey(object key)
		{
			return this._backingStore.ContainsKey(key) || (this._baseScope != null && this._baseScope.ContainsKey(key));
		}

		/// <summary>Adds a key/value pair to the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object using the specified generic collection.</summary>
		/// <param name="item">The key/value pair.</param>
		// Token: 0x0600037C RID: 892 RVA: 0x0000C17C File Offset: 0x0000A37C
		public virtual void Add(KeyValuePair<object, object> item)
		{
			this.SetValue(item.Key, item.Value);
		}

		/// <summary>Removes all keys and values from the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		// Token: 0x0600037D RID: 893 RVA: 0x0000C192 File Offset: 0x0000A392
		public virtual void Clear()
		{
			this._backingStore.Clear();
		}

		/// <summary>Returns a value that indicates whether the specified key/value pair exists in either the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object or in the <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> object.</summary>
		/// <returns>true if the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object or the <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> object contains an element that has the specified key/value pair; otherwise, false.</returns>
		/// <param name="item">The key/value pair.</param>
		// Token: 0x0600037E RID: 894 RVA: 0x0000C19F File Offset: 0x0000A39F
		public virtual bool Contains(KeyValuePair<object, object> item)
		{
			return this._backingStore.Contains(item) || (this._baseScope != null && this._baseScope.Contains(item));
		}

		/// <summary>Copies all of the elements in the <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> object and the <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> object to an <see cref="T:System.Array" /> object, starting at the specified index.</summary>
		/// <param name="array">The array.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" />.</param>
		// Token: 0x0600037F RID: 895 RVA: 0x0000C1C7 File Offset: 0x0000A3C7
		public virtual void CopyTo(KeyValuePair<object, object>[] array, int arrayIndex)
		{
			this.GetItems().ToList<KeyValuePair<object, object>>().CopyTo(array, arrayIndex);
		}

		/// <summary>Removes the specified key/value pair from the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>true if the key/value pair is removed, or false if <paramref name="item" /> is not found in the concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</returns>
		/// <param name="item">The key/value pair.</param>
		// Token: 0x06000380 RID: 896 RVA: 0x0000C1DB File Offset: 0x0000A3DB
		public virtual bool Remove(KeyValuePair<object, object> item)
		{
			return this._backingStore.Remove(item);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the distinct elements of concatenated <see cref="T:System.Web.WebPages.Scope.ScopeStorageDictionary" /> and <see cref="P:System.Web.WebPages.Scope.ScopeStorageDictionary.BaseScope" /> objects.</summary>
		/// <returns>An enumerator that contains distinct elements from the concatenated dictionary objects.</returns>
		// Token: 0x06000381 RID: 897 RVA: 0x0000C1EE File Offset: 0x0000A3EE
		protected virtual IEnumerable<KeyValuePair<object, object>> GetItems()
		{
			if (this._baseScope == null)
			{
				return this._backingStore;
			}
			return this._backingStore.Concat<KeyValuePair<object, object>>(this._baseScope).Distinct<KeyValuePair<object, object>>(ScopeStorageDictionary._keyValueComparer);
		}

		// Token: 0x04000102 RID: 258
		private static readonly ScopeStorageDictionary.StateStorageKeyValueComparer _keyValueComparer = new ScopeStorageDictionary.StateStorageKeyValueComparer();

		// Token: 0x04000103 RID: 259
		private readonly IDictionary<object, object> _baseScope;

		// Token: 0x04000104 RID: 260
		private readonly IDictionary<object, object> _backingStore;

		// Token: 0x02000074 RID: 116
		private class StateStorageKeyValueComparer : IEqualityComparer<KeyValuePair<object, object>>
		{
			// Token: 0x06000385 RID: 901 RVA: 0x0000C226 File Offset: 0x0000A426
			public bool Equals(KeyValuePair<object, object> x, KeyValuePair<object, object> y)
			{
				return this._stateStorageComparer.Equals(x.Key, y.Key);
			}

			// Token: 0x06000386 RID: 902 RVA: 0x0000C241 File Offset: 0x0000A441
			public int GetHashCode(KeyValuePair<object, object> obj)
			{
				return this._stateStorageComparer.GetHashCode(obj.Key);
			}

			// Token: 0x04000107 RID: 263
			private IEqualityComparer<object> _stateStorageComparer = ScopeStorageComparer.Instance;
		}
	}
}
