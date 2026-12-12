using System;
using System.Collections;
using System.Runtime.Serialization;

namespace log4net.Util
{
	/// <summary>
	/// String keyed object map.
	/// </summary>
	/// <remarks>
	/// <para>
	/// While this collection is serializable only member 
	/// objects that are serializable will
	/// be serialized along with this collection.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000111 RID: 273
	[Serializable]
	public sealed class PropertiesDictionary : ReadOnlyPropertiesDictionary, ISerializable, IDictionary, ICollection, IEnumerable
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.PropertiesDictionary" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x060007F3 RID: 2035 RVA: 0x00018DD1 File Offset: 0x00016FD1
		public PropertiesDictionary()
		{
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="propertiesDictionary">properties to copy</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.PropertiesDictionary" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x060007F4 RID: 2036 RVA: 0x00018DD9 File Offset: 0x00016FD9
		public PropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary)
			: base(propertiesDictionary)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.PropertiesDictionary" /> class 
		/// with serialized data.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <remarks>
		/// <para>
		/// Because this class is sealed the serialization constructor is private.
		/// </para>
		/// </remarks>
		// Token: 0x060007F5 RID: 2037 RVA: 0x00018DE2 File Offset: 0x00016FE2
		private PropertiesDictionary(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets or sets the value of the  property with the specified key.
		/// </summary>
		/// <value>
		/// The value of the property with the specified key.
		/// </value>
		/// <param name="key">The key of the property to get or set.</param>
		/// <remarks>
		/// <para>
		/// The property value will only be serialized if it is serializable.
		/// If it cannot be serialized it will be silently ignored if
		/// a serialization operation is performed.
		/// </para>
		/// </remarks>
		// Token: 0x170001AD RID: 429
		public override object this[string key]
		{
			get
			{
				return base.InnerHashtable[key];
			}
			set
			{
				base.InnerHashtable[key] = value;
			}
		}

		/// <summary>
		/// Remove the entry with the specified key from this dictionary
		/// </summary>
		/// <param name="key">the key for the entry to remove</param>
		/// <remarks>
		/// <para>
		/// Remove the entry with the specified key from this dictionary
		/// </para>
		/// </remarks>
		// Token: 0x060007F8 RID: 2040 RVA: 0x00018E09 File Offset: 0x00017009
		public void Remove(string key)
		{
			base.InnerHashtable.Remove(key);
		}

		/// <summary>
		/// See <see cref="M:System.Collections.IDictionary.GetEnumerator" />
		/// </summary>
		/// <returns>an enumerator</returns>
		/// <remarks>
		/// <para>
		/// Returns a <see cref="T:System.Collections.IDictionaryEnumerator" /> over the contest of this collection.
		/// </para>
		/// </remarks>
		// Token: 0x060007F9 RID: 2041 RVA: 0x00018E17 File Offset: 0x00017017
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return base.InnerHashtable.GetEnumerator();
		}

		/// <summary>
		/// See <see cref="M:System.Collections.IDictionary.Remove(System.Object)" />
		/// </summary>
		/// <param name="key">the key to remove</param>
		/// <remarks>
		/// <para>
		/// Remove the entry with the specified key from this dictionary
		/// </para>
		/// </remarks>
		// Token: 0x060007FA RID: 2042 RVA: 0x00018E24 File Offset: 0x00017024
		void IDictionary.Remove(object key)
		{
			base.InnerHashtable.Remove(key);
		}

		/// <summary>
		/// See <see cref="M:System.Collections.IDictionary.Contains(System.Object)" />
		/// </summary>
		/// <param name="key">the key to lookup in the collection</param>
		/// <returns><c>true</c> if the collection contains the specified key</returns>
		/// <remarks>
		/// <para>
		/// Test if this collection contains a specified key.
		/// </para>
		/// </remarks>
		// Token: 0x060007FB RID: 2043 RVA: 0x00018E32 File Offset: 0x00017032
		bool IDictionary.Contains(object key)
		{
			return base.InnerHashtable.Contains(key);
		}

		/// <summary>
		/// Remove all properties from the properties collection
		/// </summary>
		/// <remarks>
		/// <para>
		/// Remove all properties from the properties collection
		/// </para>
		/// </remarks>
		// Token: 0x060007FC RID: 2044 RVA: 0x00018E40 File Offset: 0x00017040
		public override void Clear()
		{
			base.InnerHashtable.Clear();
		}

		/// <summary>
		/// See <see cref="M:System.Collections.IDictionary.Add(System.Object,System.Object)" />
		/// </summary>
		/// <param name="key">the key</param>
		/// <param name="value">the value to store for the key</param>
		/// <remarks>
		/// <para>
		/// Store a value for the specified <see cref="T:System.String" /> <paramref name="key" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentException">Thrown if the <paramref name="key" /> is not a string</exception>
		// Token: 0x060007FD RID: 2045 RVA: 0x00018E4D File Offset: 0x0001704D
		void IDictionary.Add(object key, object value)
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string", "key");
			}
			base.InnerHashtable.Add(key, value);
		}

		/// <summary>
		/// See <see cref="P:System.Collections.IDictionary.IsReadOnly" />
		/// </summary>
		/// <value>
		/// <c>false</c>
		/// </value>
		/// <remarks>
		/// <para>
		/// This collection is modifiable. This property always
		/// returns <c>false</c>.
		/// </para>
		/// </remarks>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00018E74 File Offset: 0x00017074
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// See <see cref="P:System.Collections.IDictionary.Item(System.Object)" />
		/// </summary>
		/// <value>
		/// The value for the key specified.
		/// </value>
		/// <remarks>
		/// <para>
		/// Get or set a value for the specified <see cref="T:System.String" /> <paramref name="key" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentException">Thrown if the <paramref name="key" /> is not a string</exception>
		// Token: 0x170001AF RID: 431
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				return base.InnerHashtable[key];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				base.InnerHashtable[key] = value;
			}
		}

		/// <summary>
		/// See <see cref="P:System.Collections.IDictionary.Values" />
		/// </summary>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x00018EC4 File Offset: 0x000170C4
		ICollection IDictionary.Values
		{
			get
			{
				return base.InnerHashtable.Values;
			}
		}

		/// <summary>
		/// See <see cref="P:System.Collections.IDictionary.Keys" />
		/// </summary>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00018ED1 File Offset: 0x000170D1
		ICollection IDictionary.Keys
		{
			get
			{
				return base.InnerHashtable.Keys;
			}
		}

		/// <summary>
		/// See <see cref="P:System.Collections.IDictionary.IsFixedSize" />
		/// </summary>
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00018EDE File Offset: 0x000170DE
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// See <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />
		/// </summary>
		/// <param name="array"></param>
		/// <param name="index"></param>
		// Token: 0x06000804 RID: 2052 RVA: 0x00018EE1 File Offset: 0x000170E1
		void ICollection.CopyTo(Array array, int index)
		{
			base.InnerHashtable.CopyTo(array, index);
		}

		/// <summary>
		/// See <see cref="P:System.Collections.ICollection.IsSynchronized" />
		/// </summary>
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00018EF0 File Offset: 0x000170F0
		bool ICollection.IsSynchronized
		{
			get
			{
				return base.InnerHashtable.IsSynchronized;
			}
		}

		/// <summary>
		/// See <see cref="P:System.Collections.ICollection.SyncRoot" />
		/// </summary>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00018EFD File Offset: 0x000170FD
		object ICollection.SyncRoot
		{
			get
			{
				return base.InnerHashtable.SyncRoot;
			}
		}

		/// <summary>
		/// See <see cref="M:System.Collections.IEnumerable.GetEnumerator" />
		/// </summary>
		// Token: 0x06000807 RID: 2055 RVA: 0x00018F0A File Offset: 0x0001710A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)base.InnerHashtable).GetEnumerator();
		}
	}
}
