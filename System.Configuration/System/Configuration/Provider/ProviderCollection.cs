using System;
using System.Collections;

namespace System.Configuration.Provider
{
	/// <summary>Represents a collection of provider objects that inherit from <see cref="T:System.Configuration.Provider.ProviderBase" />.</summary>
	// Token: 0x020000C2 RID: 194
	public class ProviderCollection : IEnumerable, ICollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Provider.ProviderCollection" /> class.</summary>
		// Token: 0x060007B4 RID: 1972 RVA: 0x0002075C File Offset: 0x0001E95C
		public ProviderCollection()
		{
			this._Hashtable = new Hashtable(10, StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Adds a provider to the collection.</summary>
		/// <param name="provider">The provider to be added.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="provider" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of <paramref name="provider" /> is <see langword="null" />.  
		/// -or-
		///  The length of the <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of <paramref name="provider" /> is less than 1.</exception>
		// Token: 0x060007B5 RID: 1973 RVA: 0x00020778 File Offset: 0x0001E978
		public virtual void Add(ProviderBase provider)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (provider.Name == null || provider.Name.Length < 1)
			{
				throw new ArgumentException(SR.GetString("Config_provider_name_null_or_empty"));
			}
			this._Hashtable.Add(provider.Name, provider);
		}

		/// <summary>Removes a provider from the collection.</summary>
		/// <param name="name">The name of the provider to be removed.</param>
		/// <exception cref="T:System.NotSupportedException">The collection has been set to read-only.</exception>
		// Token: 0x060007B6 RID: 1974 RVA: 0x000207E3 File Offset: 0x0001E9E3
		public void Remove(string name)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			this._Hashtable.Remove(name);
		}

		/// <summary>Gets the provider with the specified name.</summary>
		/// <param name="name">The key by which the provider is identified.</param>
		/// <returns>The provider with the specified name.</returns>
		// Token: 0x1700023C RID: 572
		public ProviderBase this[string name]
		{
			get
			{
				return this._Hashtable[name] as ProviderBase;
			}
		}

		/// <summary>Returns an object that implements the <see cref="T:System.Collections.IEnumerator" /> interface to iterate through the collection.</summary>
		/// <returns>An object that implements <see cref="T:System.Collections.IEnumerator" /> to iterate through the collection.</returns>
		// Token: 0x060007B8 RID: 1976 RVA: 0x0002081C File Offset: 0x0001EA1C
		public IEnumerator GetEnumerator()
		{
			return this._Hashtable.Values.GetEnumerator();
		}

		/// <summary>Sets the collection to be read-only.</summary>
		// Token: 0x060007B9 RID: 1977 RVA: 0x0002082E File Offset: 0x0001EA2E
		public void SetReadOnly()
		{
			if (this._ReadOnly)
			{
				return;
			}
			this._ReadOnly = true;
		}

		/// <summary>Removes all items from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The collection is set to read-only.</exception>
		// Token: 0x060007BA RID: 1978 RVA: 0x00020840 File Offset: 0x0001EA40
		public void Clear()
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			this._Hashtable.Clear();
		}

		/// <summary>Gets the number of providers in the collection.</summary>
		/// <returns>The number of providers in the collection.</returns>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x00020865 File Offset: 0x0001EA65
		public int Count
		{
			get
			{
				return this._Hashtable.Count;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread safe).</summary>
		/// <returns>
		///   <see langword="false" /> in all cases.</returns>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0000871D File Offset: 0x0000691D
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the current object.</summary>
		/// <returns>The current object.</returns>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00010184 File Offset: 0x0000E384
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Copies the contents of the collection to the given array starting at the specified index.</summary>
		/// <param name="array">The array to copy the elements of the collection to.</param>
		/// <param name="index">The index of the collection item at which to start the copying process.</param>
		// Token: 0x060007BE RID: 1982 RVA: 0x0000DD0C File Offset: 0x0000BF0C
		public void CopyTo(ProviderBase[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Copies the elements of the <see cref="T:System.Configuration.Provider.ProviderCollection" /> to an array, starting at a particular array index.</summary>
		/// <param name="array">The array to copy the elements of the collection to.</param>
		/// <param name="index">The index of the array at which to start copying provider instances from the collection.</param>
		// Token: 0x060007BF RID: 1983 RVA: 0x00020872 File Offset: 0x0001EA72
		void ICollection.CopyTo(Array array, int index)
		{
			this._Hashtable.Values.CopyTo(array, index);
		}

		// Token: 0x04000466 RID: 1126
		private Hashtable _Hashtable;

		// Token: 0x04000467 RID: 1127
		private bool _ReadOnly;
	}
}
