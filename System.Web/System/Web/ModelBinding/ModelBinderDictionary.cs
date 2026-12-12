using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for all model binders for the application, listed by binder type.</summary>
	// Token: 0x02000655 RID: 1621
	public class ModelBinderDictionary : IDictionary<Type, IModelBinder>, ICollection<KeyValuePair<Type, IModelBinder>>, IEnumerable<KeyValuePair<Type, IModelBinder>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelBinderDictionary" /> class.</summary>
		// Token: 0x06004F9F RID: 20383 RVA: 0x00114488 File Offset: 0x00112688
		public ModelBinderDictionary()
			: this(ModelBinderProviders.Providers)
		{
		}

		// Token: 0x06004FA0 RID: 20384 RVA: 0x00114495 File Offset: 0x00112695
		internal ModelBinderDictionary(ModelBinderProviderCollection modelBinderProviders)
		{
			this._modelBinderProviders = modelBinderProviders;
		}

		/// <summary>Gets the number of items in the dictionary.</summary>
		/// <returns>The number of items in the dictionary.</returns>
		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06004FA1 RID: 20385 RVA: 0x001144AF File Offset: 0x001126AF
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		/// <summary>Gets or sets the default model binder.</summary>
		/// <returns>The default model binder.</returns>
		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x001144BC File Offset: 0x001126BC
		// (set) Token: 0x06004FA3 RID: 20387 RVA: 0x001144D7 File Offset: 0x001126D7
		public IModelBinder DefaultBinder
		{
			get
			{
				if (this._defaultBinder == null)
				{
					this._defaultBinder = new DefaultModelBinder();
				}
				return this._defaultBinder;
			}
			set
			{
				this._defaultBinder = value;
			}
		}

		/// <summary>Gets a value that indicates whether the dictionary is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the dictionary is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06004FA4 RID: 20388 RVA: 0x001144E0 File Offset: 0x001126E0
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).IsReadOnly;
			}
		}

		/// <summary>Gets a collection that contains the keys in the dictionary.</summary>
		/// <returns>A collection that contains the keys in the dictionary.</returns>
		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06004FA5 RID: 20389 RVA: 0x001144ED File Offset: 0x001126ED
		public ICollection<Type> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		/// <summary>Gets or sets the specified key in an object that implements the <see cref="T:System.Web.ModelBinding.IModelBinder" /> interface.</summary>
		/// <param name="key">The item key.</param>
		/// <returns>The element that has the specified key.</returns>
		// Token: 0x170016F5 RID: 5877
		public IModelBinder this[Type key]
		{
			get
			{
				IModelBinder modelBinder;
				this._innerDictionary.TryGetValue(key, out modelBinder);
				return modelBinder;
			}
			set
			{
				this._innerDictionary[key] = value;
			}
		}

		/// <summary>Gets a collection that contains the values in the model binder dictionary.</summary>
		/// <returns>A collection that contains the values in the model binder dictionary.</returns>
		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06004FA8 RID: 20392 RVA: 0x00114528 File Offset: 0x00112728
		public ICollection<IModelBinder> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		/// <summary>Adds the specified item to the dictionary.</summary>
		/// <param name="item">The object to add to the dictionary.</param>
		// Token: 0x06004FA9 RID: 20393 RVA: 0x00114535 File Offset: 0x00112735
		public void Add(KeyValuePair<Type, IModelBinder> item)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Add(item);
		}

		/// <summary>Adds the specified item to the dictionary.</summary>
		/// <param name="key">The key of the item to add.</param>
		/// <param name="value">The value of the item to add.</param>
		// Token: 0x06004FAA RID: 20394 RVA: 0x00114543 File Offset: 0x00112743
		public void Add(Type key, IModelBinder value)
		{
			this._innerDictionary.Add(key, value);
		}

		/// <summary>Removes all items from the dictionary.</summary>
		// Token: 0x06004FAB RID: 20395 RVA: 0x00114552 File Offset: 0x00112752
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		/// <summary>Determines whether the model binder dictionary contains a specified value.</summary>
		/// <param name="item">The item to search for.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="item" /> is found; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004FAC RID: 20396 RVA: 0x0011455F File Offset: 0x0011275F
		public bool Contains(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Contains(item);
		}

		/// <summary>Determines whether the model binder dictionary contains an element that has the specified key.</summary>
		/// <param name="key">The key to search for.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="key" /> is found; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004FAD RID: 20397 RVA: 0x0011456D File Offset: 0x0011276D
		public bool ContainsKey(Type key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		/// <summary>Copies the elements of the model binder dictionary to an array, starting at a specified index.</summary>
		/// <param name="array">The destination array. The array must be one-dimensional and have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		// Token: 0x06004FAE RID: 20398 RVA: 0x0011457B File Offset: 0x0011277B
		public void CopyTo(KeyValuePair<Type, IModelBinder>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06004FAF RID: 20399 RVA: 0x0011458A File Offset: 0x0011278A
		public IEnumerator<KeyValuePair<Type, IModelBinder>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		/// <summary>Removes the first occurrence of the specified element from the model binder dictionary.</summary>
		/// <param name="item">The item to remove.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="item" /> was successfully removed from the dictionary; <see langword="false" /> if <paramref name="item" /> was not removed or was not found in the dictionary.</returns>
		// Token: 0x06004FB0 RID: 20400 RVA: 0x0011459C File Offset: 0x0011279C
		public bool Remove(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Remove(item);
		}

		/// <summary>Removes the element that has the specified key from the model binder dictionary.</summary>
		/// <param name="key">The key of the item to remove.</param>
		/// <returns>
		///     <see langword="true" /> if the element was successfully removed; <see langword="false" /> if <paramref name="key" /> was note removed or was not found in the dictionary.</returns>
		// Token: 0x06004FB1 RID: 20401 RVA: 0x001145AA File Offset: 0x001127AA
		public bool Remove(Type key)
		{
			return this._innerDictionary.Remove(key);
		}

		/// <summary>Gets the value that is associated with the specified key.</summary>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, the value that is associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains an element that has the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004FB2 RID: 20402 RVA: 0x001145B8 File Offset: 0x001127B8
		public bool TryGetValue(Type key, out IModelBinder value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		/// <summary>Returns an enumerator that can be used to iterate through a collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06004FB3 RID: 20403 RVA: 0x001145C7 File Offset: 0x001127C7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04002A89 RID: 10889
		private IModelBinder _defaultBinder;

		// Token: 0x04002A8A RID: 10890
		private readonly Dictionary<Type, IModelBinder> _innerDictionary = new Dictionary<Type, IModelBinder>();

		// Token: 0x04002A8B RID: 10891
		private ModelBinderProviderCollection _modelBinderProviders;
	}
}
