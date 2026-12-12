using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Encapsulates basic validation rules that indicate whether a piece of custom data is considered personalizable in either <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> or <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.</summary>
	// Token: 0x02000557 RID: 1367
	public class PersonalizationDictionary : IDictionary, ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class. </summary>
		// Token: 0x06004582 RID: 17794 RVA: 0x000E53AE File Offset: 0x000E35AE
		public PersonalizationDictionary()
		{
			this._dictionary = new HybridDictionary(true);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class using the provided parameter. </summary>
		/// <param name="initialSize">The estimated number of entries to be stored in the dictionary.</param>
		// Token: 0x06004583 RID: 17795 RVA: 0x000E53C2 File Offset: 0x000E35C2
		public PersonalizationDictionary(int initialSize)
		{
			this._dictionary = new HybridDictionary(initialSize, true);
		}

		/// <summary>Gets the number of entries in the dictionary.</summary>
		/// <returns>The number of entries in the dictionary.</returns>
		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06004584 RID: 17796 RVA: 0x000E53D7 File Offset: 0x000E35D7
		public virtual int Count
		{
			get
			{
				return this._dictionary.Count;
			}
		}

		/// <summary>Gets whether the personalization dictionary is of a fixed size.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06004585 RID: 17797 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets whether the personalization dictionary is read-only.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x06004586 RID: 17798 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets whether the personalization dictionary is synchronized.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x06004587 RID: 17799 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a reference to an <see cref="T:System.Collections.ICollection" /> object containing the keys for the personalization dictionary.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys for the personalization dictionary.</returns>
		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06004588 RID: 17800 RVA: 0x000E53E4 File Offset: 0x000E35E4
		public virtual ICollection Keys
		{
			get
			{
				return this._dictionary.Keys;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the personalization dictionary.</summary>
		/// <returns>An object that can be used to synchronize access to the personalization dictionary.</returns>
		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06004589 RID: 17801 RVA: 0x00004335 File Offset: 0x00002535
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a reference to an <see cref="T:System.Collections.ICollection" /> object containing the values in the personalization dictionary.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values for the personalization dictionary.</returns>
		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x000E53F1 File Offset: 0x000E35F1
		public virtual ICollection Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		/// <summary>Gets or sets an entry in the personalization dictionary. </summary>
		/// <param name="key">The key of the entry to be retrieved or changed.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> representing custom personalization information identified by the <paramref name="key" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is either an empty string (""), or trimming <paramref name="key" /> results in an empty string.</exception>
		// Token: 0x17001484 RID: 5252
		public virtual PersonalizationEntry this[string key]
		{
			get
			{
				key = StringUtil.CheckAndTrimString(key, "key");
				return (PersonalizationEntry)this._dictionary[key];
			}
			set
			{
				key = StringUtil.CheckAndTrimString(key, "key");
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._dictionary[key] = value;
			}
		}

		/// <summary>Adds personalization entries to the personalization dictionary.</summary>
		/// <param name="key">The unique identifier for a piece of state information.</param>
		/// <param name="value">A piece of state information to be added to the personalization dictionary. This value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is a duplicate of a key already in the dictionary.- or -
		///         <paramref name="key" /> is either an empty string ("") or trimming <paramref name="key" /> results in an empty string.- or -
		///         <paramref name="value" /> is not a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> is <see langword="null" />.- or - 
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x0600458D RID: 17805 RVA: 0x000E5448 File Offset: 0x000E3648
		public virtual void Add(string key, PersonalizationEntry value)
		{
			key = StringUtil.CheckAndTrimString(key, "key");
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._dictionary.Add(key, value);
		}

		/// <summary>Removes all custom state information from the current <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> object.</summary>
		// Token: 0x0600458E RID: 17806 RVA: 0x000E5472 File Offset: 0x000E3672
		public virtual void Clear()
		{
			this._dictionary.Clear();
		}

		/// <summary>Returns a value indicating whether a piece of custom state information with the same key is contained in the personalization dictionary.</summary>
		/// <param name="key">A key value.</param>
		/// <returns>
		///     <see langword="true" /> if the provided key matches a key in the personalization dictionary; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is either an empty string (""), or trimming <paramref name="key" /> results in an empty string.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x0600458F RID: 17807 RVA: 0x000E547F File Offset: 0x000E367F
		public virtual bool Contains(string key)
		{
			key = StringUtil.CheckAndTrimString(key, "key");
			return this._dictionary.Contains(key);
		}

		/// <summary>Copies the personalization dictionary state entries as <see cref="T:System.Collections.DictionaryEntry" /> instances into the specified array.</summary>
		/// <param name="array">The array the <see cref="T:System.Collections.DictionaryEntry" /> instances are copied into.</param>
		/// <param name="index">The index location at which to begin copying.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.- or -
		///         <paramref name="array" /> is the wrong size based on the <paramref name="index" /> parameter.- or - 
		///         <paramref name="array" /> has insufficient capacity to hold the values contained in the personalization dictionary.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.</exception>
		// Token: 0x06004590 RID: 17808 RVA: 0x000E549A File Offset: 0x000E369A
		public virtual void CopyTo(DictionaryEntry[] array, int index)
		{
			this._dictionary.CopyTo(array, index);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the entries in the personalization dictionary.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the personalization dictionary.</returns>
		// Token: 0x06004591 RID: 17809 RVA: 0x000E54A9 File Offset: 0x000E36A9
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return this._dictionary.GetEnumerator();
		}

		/// <summary>Removes a custom state entry based on the provided key.</summary>
		/// <param name="key">The key of the entry to be removed.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is either an empty string (""), or trimming <paramref name="key" /> results in an empty string.</exception>
		// Token: 0x06004592 RID: 17810 RVA: 0x000E54B6 File Offset: 0x000E36B6
		public virtual void Remove(string key)
		{
			key = StringUtil.CheckAndTrimString(key, "key");
			this._dictionary.Remove(key);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x000E54D4 File Offset: 0x000E36D4
		internal void RemoveSharedProperties()
		{
			DictionaryEntry[] array = new DictionaryEntry[this.Count];
			this.CopyTo(array, 0);
			foreach (DictionaryEntry dictionaryEntry in array)
			{
				if (((PersonalizationEntry)dictionaryEntry.Value).Scope == PersonalizationScope.Shared)
				{
					this.Remove((string)dictionaryEntry.Key);
				}
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Collections.IDictionary.Item(System.Object)" /> property value for the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class.</summary>
		/// <param name="key">A <see cref="T:System.String" /> that identifies a particular <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> object in the personalization dictionary. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> object whose value matches <paramref name="key" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is not a <see cref="T:System.String" /> object.</exception>
		// Token: 0x17001485 RID: 5253
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
				}
				return this[(string)key];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
				}
				if (!(value is PersonalizationEntry))
				{
					throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypePersonalizationEntry"), "value");
				}
				this[(string)key] = (PersonalizationEntry)value;
			}
		}

		/// <summary>Implements the <see cref="M:System.Collections.IDictionary.Add(System.Object,System.Object)" /> method for the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class. </summary>
		/// <param name="key">The <see cref="T:System.String" /> to use as the key for an item in the personalization dictionary. </param>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> to add to the personalization dictionary. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is not a <see cref="T:System.String" /> object.- or -
		///         <paramref name="value" /> is not a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> object.</exception>
		// Token: 0x06004596 RID: 17814 RVA: 0x000E55C8 File Offset: 0x000E37C8
		void IDictionary.Add(object key, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
			}
			if (!(value is PersonalizationEntry))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypePersonalizationEntry"), "value");
			}
			this.Add((string)key, (PersonalizationEntry)value);
		}

		/// <summary>Implements the <see cref="M:System.Collections.IDictionary.Contains(System.Object)" /> method for the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class.</summary>
		/// <param name="key">A <see cref="T:System.String" /> object that identifies a particular <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> to check for existence in the personalization dictionary.  </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="key" /> exists in the personalization dictionary; otherwise <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is not a <see cref="T:System.String" />.</exception>
		// Token: 0x06004597 RID: 17815 RVA: 0x000E562F File Offset: 0x000E382F
		bool IDictionary.Contains(object key)
		{
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
			}
			return this.Contains((string)key);
		}

		/// <summary>Implements the <see cref="M:System.Collections.IDictionary.Remove(System.Object)" /> method for the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class.</summary>
		/// <param name="key">A <see cref="T:System.String" /> that identifies a particular <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> object to remove from the personalization dictionary. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is not a <see cref="T:System.String" />.</exception>
		// Token: 0x06004598 RID: 17816 RVA: 0x000E565A File Offset: 0x000E385A
		void IDictionary.Remove(object key)
		{
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
			}
			this.Remove((string)key);
		}

		/// <summary>Implements the <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" /> method for the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class.</summary>
		/// <param name="array">An <see cref="T:System.Array" /> of <see cref="T:System.Collections.DictionaryEntry" /> items to copy into a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" />.</param>
		/// <param name="index">The starting point in a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> at which to insert <paramref name="array" />. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is not an array of <see cref="T:System.Collections.DictionaryEntry" /> items.</exception>
		// Token: 0x06004599 RID: 17817 RVA: 0x000E5685 File Offset: 0x000E3885
		void ICollection.CopyTo(Array array, int index)
		{
			if (!(array is DictionaryEntry[]))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeDictionaryEntryArray"), "array");
			}
			this.CopyTo((DictionaryEntry[])array, index);
		}

		/// <summary>Implements the <see cref="M:System.Collections.IEnumerable.GetEnumerator" /> method for the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> class.</summary>
		/// <returns>An instance of <see cref="T:System.Collections.IEnumerator" /> to enumerate through the items in a personalization dictionary.</returns>
		// Token: 0x0600459A RID: 17818 RVA: 0x000E56B1 File Offset: 0x000E38B1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400266E RID: 9838
		private HybridDictionary _dictionary;
	}
}
