using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents a class that contains all model binders for the application, listed by binder type.</summary>
	// Token: 0x02000183 RID: 387
	public class ModelBinderDictionary : IDictionary<Type, IModelBinder>, ICollection<KeyValuePair<Type, IModelBinder>>, IEnumerable<KeyValuePair<Type, IModelBinder>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelBinderDictionary" /> class.</summary>
		// Token: 0x06000A8B RID: 2699 RVA: 0x0001CEA0 File Offset: 0x0001B0A0
		public ModelBinderDictionary()
			: this(ModelBinderProviders.BinderProviders)
		{
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0001CEAD File Offset: 0x0001B0AD
		internal ModelBinderDictionary(ModelBinderProviderCollection modelBinderProviders)
		{
			this._modelBinderProviders = modelBinderProviders;
		}

		/// <summary>Gets the number of elements in the model binder dictionary.</summary>
		/// <returns>The number of elements in the model binder dictionary.</returns>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0001CEC7 File Offset: 0x0001B0C7
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		/// <summary>Gets or sets the default model binder.</summary>
		/// <returns>The default model binder.</returns>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0001CED4 File Offset: 0x0001B0D4
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0001CEEF File Offset: 0x0001B0EF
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

		/// <summary>Gets a value that indicates whether the model binder dictionary is read-only.</summary>
		/// <returns>true if the model binder dictionary is read-only; otherwise, false.</returns>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x0001CEF8 File Offset: 0x0001B0F8
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).IsReadOnly;
			}
		}

		/// <summary>Gets a collection that contains the keys in the model binder dictionary.</summary>
		/// <returns>A collection that contains the keys in the model binder dictionary.</returns>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0001CF05 File Offset: 0x0001B105
		public ICollection<Type> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		/// <summary>Gets a collection that contains the values in the model binder dictionary.</summary>
		/// <returns>A collection that contains the values in the model binder dictionary.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x0001CF12 File Offset: 0x0001B112
		public ICollection<IModelBinder> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		/// <summary>Gets or sets the specified key in an object that implements the <see cref="T:System.Web.Mvc.IModelBinder" /> interface.</summary>
		/// <returns>The key for the specified item.</returns>
		// Token: 0x1700026E RID: 622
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

		/// <summary>Adds the specified item to the model binder dictionary.</summary>
		/// <param name="item">The object to add to the <see cref="T:System.Collections.Generic.ICollection`1" /> instance.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> object is read-only.</exception>
		// Token: 0x06000A95 RID: 2709 RVA: 0x0001CF4C File Offset: 0x0001B14C
		public void Add(KeyValuePair<Type, IModelBinder> item)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Add(item);
		}

		/// <summary>Adds the specified item to the model binder dictionary using the specified key.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IDictionary`2" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element that has the same key already exists in the <see cref="T:System.Collections.Generic.IDictionary`2" /> object.</exception>
		// Token: 0x06000A96 RID: 2710 RVA: 0x0001CF5A File Offset: 0x0001B15A
		public void Add(Type key, IModelBinder value)
		{
			this._innerDictionary.Add(key, value);
		}

		/// <summary>Removes all items from the model binder dictionary.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> object is read-only.</exception>
		// Token: 0x06000A97 RID: 2711 RVA: 0x0001CF69 File Offset: 0x0001B169
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		/// <summary>Determines whether the model binder dictionary contains a specified value.</summary>
		/// <returns>true if <paramref name="item" /> is found in the model binder dictionary; otherwise, false.</returns>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.ICollection`1" /> object.</param>
		// Token: 0x06000A98 RID: 2712 RVA: 0x0001CF76 File Offset: 0x0001B176
		public bool Contains(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Contains(item);
		}

		/// <summary>Determines whether the model binder dictionary contains an element that has the specified key.</summary>
		/// <returns>true if the model binder dictionary contains an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.IDictionary`2" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000A99 RID: 2713 RVA: 0x0001CF84 File Offset: 0x0001B184
		public bool ContainsKey(Type key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		/// <summary>Copies the elements of the model binder dictionary to an array, starting at a specified index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from <see cref="T:System.Collections.Generic.ICollection`1" />. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.-or- <paramref name="arrayIndex" /> is equal to or greater than the length of <paramref name="array" />.-or- The number of elements in the source <see cref="T:System.Collections.Generic.ICollection`1" /> object is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination array. -or- Type <paramref name="T" /> cannot be cast automatically to the type of the destination array.</exception>
		// Token: 0x06000A9A RID: 2714 RVA: 0x0001CF92 File Offset: 0x0001B192
		public void CopyTo(KeyValuePair<Type, IModelBinder>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		/// <summary>Retrieves the model binder for the specified type.</summary>
		/// <returns>The model binder.</returns>
		/// <param name="modelType">The type of the model to retrieve.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelType" /> parameter is null.</exception>
		// Token: 0x06000A9B RID: 2715 RVA: 0x0001CFA1 File Offset: 0x0001B1A1
		public IModelBinder GetBinder(Type modelType)
		{
			return this.GetBinder(modelType, true);
		}

		/// <summary>Retrieves the model binder for the specified type or retrieves the default model binder.</summary>
		/// <returns>The model binder.</returns>
		/// <param name="modelType">The type of the model to retrieve.</param>
		/// <param name="fallbackToDefault">true to retrieve the default model binder.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelType" /> parameter is null.</exception>
		// Token: 0x06000A9C RID: 2716 RVA: 0x0001CFAB File Offset: 0x0001B1AB
		public virtual IModelBinder GetBinder(Type modelType, bool fallbackToDefault)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			return this.GetBinder(modelType, fallbackToDefault ? this.DefaultBinder : null);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0001D008 File Offset: 0x0001B208
		private IModelBinder GetBinder(Type modelType, IModelBinder fallbackBinder)
		{
			IModelBinder modelBinder = this._modelBinderProviders.GetBinder(modelType);
			if (modelBinder != null)
			{
				return modelBinder;
			}
			if (this._innerDictionary.TryGetValue(modelType, out modelBinder))
			{
				return modelBinder;
			}
			modelBinder = ModelBinders.GetBinderFromAttributes(modelType, delegate(Type errorModel)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.ModelBinderDictionary_MultipleAttributes, new object[] { errorModel.FullName }));
			});
			return modelBinder ?? fallbackBinder;
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000A9E RID: 2718 RVA: 0x0001D063 File Offset: 0x0001B263
		public IEnumerator<KeyValuePair<Type, IModelBinder>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		/// <summary>Removes the first occurrence of the specified element from the model binder dictionary.</summary>
		/// <returns>true if <paramref name="item" /> was successfully removed from the model binder dictionary; otherwise, false. This method also returns false if <paramref name="item" /> is not found in the model binder dictionary.</returns>
		/// <param name="item">The object to remove from the <see cref="T:System.Collections.Generic.ICollection`1" /> object.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1" /> object is read-only.</exception>
		// Token: 0x06000A9F RID: 2719 RVA: 0x0001D075 File Offset: 0x0001B275
		public bool Remove(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Remove(item);
		}

		/// <summary>Removes the element that has the specified key from the model binder dictionary.</summary>
		/// <returns>true if the element is successfully removed; otherwise, false. This method also returns false if <paramref name="key" /> was not found in the model binder dictionary.</returns>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IDictionary`2" /> object is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000AA0 RID: 2720 RVA: 0x0001D083 File Offset: 0x0001B283
		public bool Remove(Type key)
		{
			return this._innerDictionary.Remove(key);
		}

		/// <summary>Gets the value that is associated with the specified key.</summary>
		/// <returns>true if the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" /> contains an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000AA1 RID: 2721 RVA: 0x0001D091 File Offset: 0x0001B291
		public bool TryGetValue(Type key, out IModelBinder value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		/// <summary>Returns an enumerator that can be used to iterate through a collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000AA2 RID: 2722 RVA: 0x0001D0A0 File Offset: 0x0001B2A0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x040002D3 RID: 723
		private readonly Dictionary<Type, IModelBinder> _innerDictionary = new Dictionary<Type, IModelBinder>();

		// Token: 0x040002D4 RID: 724
		private IModelBinder _defaultBinder;

		// Token: 0x040002D5 RID: 725
		private ModelBinderProviderCollection _modelBinderProviders;
	}
}
