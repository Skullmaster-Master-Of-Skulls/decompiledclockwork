using System;
using System.Collections;

namespace System.Configuration
{
	/// <summary>Represents a collection of configuration-element properties.</summary>
	// Token: 0x02000034 RID: 52
	public class ConfigurationPropertyCollection : ICollection, IEnumerable
	{
		/// <summary>Gets the number of properties in the collection.</summary>
		/// <returns>The number of properties in the collection.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0001141B File Offset: 0x0000F61B
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread safe).</summary>
		/// <returns>
		///   <see langword="true" /> if access to the <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> is synchronized; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000871D File Offset: 0x0000691D
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object to synchronize access to the collection.</summary>
		/// <returns>The object to synchronize access to the collection.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00011428 File Offset: 0x0000F628
		public object SyncRoot
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00011430 File Offset: 0x0000F630
		internal ConfigurationProperty DefaultCollectionProperty
		{
			get
			{
				return this[ConfigurationProperty.DefaultCollectionPropertyName];
			}
		}

		/// <summary>Copies this collection to an array.</summary>
		/// <param name="array">The array to which to copy.</param>
		/// <param name="index">The index location at which to begin copying.</param>
		// Token: 0x0600027F RID: 639 RVA: 0x0001143D File Offset: 0x0000F63D
		void ICollection.CopyTo(Array array, int index)
		{
			this._items.CopyTo(array, index);
		}

		/// <summary>Copies this ConfigurationPropertyCollection to an array.</summary>
		/// <param name="array">Array to which to copy.</param>
		/// <param name="index">Index at which to begin copying.</param>
		// Token: 0x06000280 RID: 640 RVA: 0x0000DD0C File Offset: 0x0000BF0C
		public void CopyTo(ConfigurationProperty[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Gets the <see cref="T:System.Collections.IEnumerator" /> object as it applies to the collection.</summary>
		/// <returns>The <see cref="T:System.Collections.IEnumerator" /> object as it applies to the collection</returns>
		// Token: 0x06000281 RID: 641 RVA: 0x0001144C File Offset: 0x0000F64C
		public IEnumerator GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		/// <summary>Gets the collection item with the specified name.</summary>
		/// <param name="name">The <see cref="T:System.Configuration.ConfigurationProperty" /> to return.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationProperty" /> with the specified <paramref name="name" />.</returns>
		// Token: 0x170000B0 RID: 176
		public ConfigurationProperty this[string name]
		{
			get
			{
				for (int i = 0; i < this._items.Count; i++)
				{
					ConfigurationProperty configurationProperty = (ConfigurationProperty)this._items[i];
					if (configurationProperty.Name == name)
					{
						return (ConfigurationProperty)this._items[i];
					}
				}
				return null;
			}
		}

		/// <summary>Specifies whether the configuration property is contained in this collection.</summary>
		/// <param name="name">An identifier for the <see cref="T:System.Configuration.ConfigurationProperty" /> to verify.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Configuration.ConfigurationProperty" /> is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000283 RID: 643 RVA: 0x000114B4 File Offset: 0x0000F6B4
		public bool Contains(string name)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)this._items[i];
				if (configurationProperty.Name == name)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Adds a configuration property to the collection.</summary>
		/// <param name="property">The <see cref="T:System.Configuration.ConfigurationProperty" /> to add.</param>
		// Token: 0x06000284 RID: 644 RVA: 0x000114FA File Offset: 0x0000F6FA
		public void Add(ConfigurationProperty property)
		{
			if (!this.Contains(property.Name))
			{
				this._items.Add(property);
			}
		}

		/// <summary>Removes a configuration property from the collection.</summary>
		/// <param name="name">The <see cref="T:System.Configuration.ConfigurationProperty" /> to remove.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Configuration.ConfigurationProperty" /> was removed; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000285 RID: 645 RVA: 0x00011518 File Offset: 0x0000F718
		public bool Remove(string name)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)this._items[i];
				if (configurationProperty.Name == name)
				{
					this._items.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		/// <summary>Removes all configuration property objects from the collection.</summary>
		// Token: 0x06000286 RID: 646 RVA: 0x0001156A File Offset: 0x0000F76A
		public void Clear()
		{
			this._items.Clear();
		}

		// Token: 0x040001F5 RID: 501
		private ArrayList _items = new ArrayList();
	}
}
