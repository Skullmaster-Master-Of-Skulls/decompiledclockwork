using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Represents a case-insensitive collection of key/value pairs that you use in various places in the routing framework, such as when you define the default values for a route or when you generate a URL that is based on a route.</summary>
	// Token: 0x0200014F RID: 335
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RouteValueDictionary : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteValueDictionary" /> class that is empty. </summary>
		// Token: 0x0600136D RID: 4973 RVA: 0x0003881B File Offset: 0x00036A1B
		public RouteValueDictionary()
		{
			this._dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteValueDictionary" /> class and adds values that are based on properties from the specified object. </summary>
		/// <param name="values">An object that contains properties that will be added as elements to the new collection.</param>
		// Token: 0x0600136E RID: 4974 RVA: 0x00038833 File Offset: 0x00036A33
		public RouteValueDictionary(object values)
		{
			this._dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			this.AddValues(values);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteValueDictionary" /> class and adds elements from the specified collection. </summary>
		/// <param name="dictionary">A collection whose elements are copied to the new collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="dictionary" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="dictionary" /> contains one or more duplicate keys.</exception>
		// Token: 0x0600136F RID: 4975 RVA: 0x00038852 File Offset: 0x00036A52
		public RouteValueDictionary(IDictionary<string, object> dictionary)
		{
			this._dictionary = new Dictionary<string, object>(dictionary, StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Gets the number of key/value pairs that are in the collection.</summary>
		/// <returns>The number of key/value pairs that are in the collection.</returns>
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001370 RID: 4976 RVA: 0x0003886B File Offset: 0x00036A6B
		public int Count
		{
			get
			{
				return this._dictionary.Count;
			}
		}

		/// <summary>Gets a collection that contains the keys in the dictionary.</summary>
		/// <returns>A collection that contains the keys in the dictionary.</returns>
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001371 RID: 4977 RVA: 0x00038878 File Offset: 0x00036A78
		public Dictionary<string, object>.KeyCollection Keys
		{
			get
			{
				return this._dictionary.Keys;
			}
		}

		/// <summary>Gets a collection that contains the values in the dictionary.</summary>
		/// <returns>A collection that contains the values in the dictionary.</returns>
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x00038885 File Offset: 0x00036A85
		public Dictionary<string, object>.ValueCollection Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		/// <summary>Gets or sets the value that is associated with the specified key.</summary>
		/// <param name="key">The key of the value to get or set.</param>
		/// <returns>The value that is associated with the specified key, or <see langword="null" /> if the key does not exist in the collection.</returns>
		// Token: 0x170005E4 RID: 1508
		public object this[string key]
		{
			get
			{
				object obj;
				this.TryGetValue(key, out obj);
				return obj;
			}
			set
			{
				this._dictionary[key] = value;
			}
		}

		/// <summary>Adds the specified value to the dictionary by using the specified key.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add.</param>
		// Token: 0x06001375 RID: 4981 RVA: 0x000388BB File Offset: 0x00036ABB
		public void Add(string key, object value)
		{
			this._dictionary.Add(key, value);
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x000388CC File Offset: 0x00036ACC
		private void AddValues(object values)
		{
			if (values != null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(values);
				foreach (object obj in properties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					object value = propertyDescriptor.GetValue(values);
					this.Add(propertyDescriptor.Name, value);
				}
			}
		}

		/// <summary>Removes all keys and values from the dictionary.</summary>
		// Token: 0x06001377 RID: 4983 RVA: 0x0003893C File Offset: 0x00036B3C
		public void Clear()
		{
			this._dictionary.Clear();
		}

		/// <summary>Determines whether the dictionary contains the specified key.</summary>
		/// <param name="key">The key to locate in the dictionary.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains an element that has the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001378 RID: 4984 RVA: 0x00038949 File Offset: 0x00036B49
		public bool ContainsKey(string key)
		{
			return this._dictionary.ContainsKey(key);
		}

		/// <summary>Determines whether the dictionary contains a specific value.</summary>
		/// <param name="value">The value to locate in the dictionary.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains an element that has the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001379 RID: 4985 RVA: 0x00038957 File Offset: 0x00036B57
		public bool ContainsValue(object value)
		{
			return this._dictionary.ContainsValue(value);
		}

		/// <summary>Returns an enumerator that you can use to iterate through the dictionary.</summary>
		/// <returns>A structure for reading data in the dictionary.</returns>
		// Token: 0x0600137A RID: 4986 RVA: 0x00038965 File Offset: 0x00036B65
		public Dictionary<string, object>.Enumerator GetEnumerator()
		{
			return this._dictionary.GetEnumerator();
		}

		/// <summary>Removes the value that has the specified key from the dictionary.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>
		///     <see langword="true" /> if the element is found and removed; otherwise, <see langword="false" />. This method returns <see langword="false" /> if <paramref name="key" /> is not found in the dictionary.</returns>
		// Token: 0x0600137B RID: 4987 RVA: 0x00038972 File Offset: 0x00036B72
		public bool Remove(string key)
		{
			return this._dictionary.Remove(key);
		}

		/// <summary>Gets a value that indicates whether a value is associated with the specified key.</summary>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, contains the value that is associated with the specified key, if the key is found; otherwise, contains the appropriate default value for the type of the <paramref name="value" /> parameter that you provided as an <see langword="out" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains an element that has the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600137C RID: 4988 RVA: 0x00038980 File Offset: 0x00036B80
		public bool TryGetValue(string key, out object value)
		{
			return this._dictionary.TryGetValue(key, out value);
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x00038878 File Offset: 0x00036A78
		ICollection<string> IDictionary<string, object>.Keys
		{
			get
			{
				return this._dictionary.Keys;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x00038885 File Offset: 0x00036A85
		ICollection<object> IDictionary<string, object>.Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0003898F File Offset: 0x00036B8F
		void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
		{
			((ICollection<KeyValuePair<string, object>>)this._dictionary).Add(item);
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0003899D File Offset: 0x00036B9D
		bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)this._dictionary).Contains(item);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x000389AB File Offset: 0x00036BAB
		void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, object>>)this._dictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x000389BA File Offset: 0x00036BBA
		bool ICollection<KeyValuePair<string, object>>.IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, object>>)this._dictionary).IsReadOnly;
			}
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x000389C7 File Offset: 0x00036BC7
		bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)this._dictionary).Remove(item);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000389D5 File Offset: 0x00036BD5
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		/// <returns>A structure for reading data in the dictionary.</returns>
		// Token: 0x06001385 RID: 4997 RVA: 0x000389D5 File Offset: 0x00036BD5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040014DF RID: 5343
		private Dictionary<string, object> _dictionary;
	}
}
