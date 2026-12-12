using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Mvc
{
	/// <summary>Represents the state of an attempt to bind a posted form to an action method, which includes validation information.</summary>
	// Token: 0x020001C1 RID: 449
	[Serializable]
	public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelStateDictionary" /> class.</summary>
		// Token: 0x06000D3F RID: 3391 RVA: 0x000233BE File Offset: 0x000215BE
		public ModelStateDictionary()
		{
			this._innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelStateDictionary" /> class by using values that are copied from the specified model-state dictionary.</summary>
		/// <param name="dictionary">The model-state dictionary.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dictionary " />parameter is null.</exception>
		// Token: 0x06000D40 RID: 3392 RVA: 0x000233D6 File Offset: 0x000215D6
		public ModelStateDictionary(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._innerDictionary = new CopyOnWriteDictionary<string, ModelState>(dictionary, StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Gets the number of key/value pairs in the collection.</summary>
		/// <returns>The number of key/value pairs in the collection.</returns>
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x000233FD File Offset: 0x000215FD
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		/// <summary>Gets a value that indicates whether the collection is read-only.</summary>
		/// <returns>true if the collection is read-only; otherwise, false.</returns>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0002340A File Offset: 0x0002160A
		public bool IsReadOnly
		{
			get
			{
				return this._innerDictionary.IsReadOnly;
			}
		}

		/// <summary>Gets a value that indicates whether this instance of the model-state dictionary is valid.</summary>
		/// <returns>true if this instance is valid; otherwise, false.</returns>
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00023427 File Offset: 0x00021627
		public bool IsValid
		{
			get
			{
				return this.Values.All<ModelState>((ModelState modelState) => modelState.Errors.Count == 0);
			}
		}

		/// <summary>Gets a collection that contains the keys in the dictionary.</summary>
		/// <returns>A collection that contains the keys of the model-state dictionary.</returns>
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x00023451 File Offset: 0x00021651
		public ICollection<string> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		/// <summary>Gets a collection that contains the values in the dictionary.</summary>
		/// <returns>A collection that contains the values of the model-state dictionary.</returns>
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0002345E File Offset: 0x0002165E
		public ICollection<ModelState> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		/// <summary>Gets or sets the value that is associated with the specified key.</summary>
		/// <returns>The model state item.</returns>
		// Token: 0x170002E9 RID: 745
		public ModelState this[string key]
		{
			get
			{
				ModelState modelState;
				this._innerDictionary.TryGetValue(key, out modelState);
				return modelState;
			}
			set
			{
				this._innerDictionary[key] = value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00023498 File Offset: 0x00021698
		internal IDictionary<string, ModelState> InnerDictionary
		{
			get
			{
				return this._innerDictionary;
			}
		}

		/// <summary>Adds the specified item to the model-state dictionary.</summary>
		/// <param name="item">The object to add to the model-state dictionary.</param>
		/// <exception cref="T:System.NotSupportedException">The model-state dictionary is read-only.</exception>
		// Token: 0x06000D49 RID: 3401 RVA: 0x000234A0 File Offset: 0x000216A0
		public void Add(KeyValuePair<string, ModelState> item)
		{
			this._innerDictionary.Add(item);
		}

		/// <summary>Adds an element that has the specified key and value to the model-state dictionary.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add.</param>
		/// <exception cref="T:System.NotSupportedException">The model-state dictionary is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element that has the specified key already occurs in the model-state dictionary.</exception>
		// Token: 0x06000D4A RID: 3402 RVA: 0x000234AE File Offset: 0x000216AE
		public void Add(string key, ModelState value)
		{
			this._innerDictionary.Add(key, value);
		}

		/// <summary>Adds the specified model error to the errors collection for the model-state dictionary that is associated with the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <param name="exception">The exception.</param>
		// Token: 0x06000D4B RID: 3403 RVA: 0x000234BD File Offset: 0x000216BD
		public void AddModelError(string key, Exception exception)
		{
			this.GetModelStateForKey(key).Errors.Add(exception);
		}

		/// <summary>Adds the specified error message to the errors collection for the model-state dictionary that is associated with the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x06000D4C RID: 3404 RVA: 0x000234D1 File Offset: 0x000216D1
		public void AddModelError(string key, string errorMessage)
		{
			this.GetModelStateForKey(key).Errors.Add(errorMessage);
		}

		/// <summary>Removes all items from the model-state dictionary.</summary>
		/// <exception cref="T:System.NotSupportedException">The model-state dictionary is read-only.</exception>
		// Token: 0x06000D4D RID: 3405 RVA: 0x000234E5 File Offset: 0x000216E5
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		/// <summary>Determines whether the model-state dictionary contains a specific value.</summary>
		/// <returns>true if <paramref name="item" /> is found in the model-state dictionary; otherwise, false.</returns>
		/// <param name="item">The object to locate in the model-state dictionary.</param>
		// Token: 0x06000D4E RID: 3406 RVA: 0x000234F2 File Offset: 0x000216F2
		public bool Contains(KeyValuePair<string, ModelState> item)
		{
			return this._innerDictionary.Contains(item);
		}

		/// <summary>Determines whether the model-state dictionary contains the specified key.</summary>
		/// <returns>true if the model-state dictionary contains the specified key; otherwise, false.</returns>
		/// <param name="key">The key to locate in the model-state dictionary. </param>
		// Token: 0x06000D4F RID: 3407 RVA: 0x00023500 File Offset: 0x00021700
		public bool ContainsKey(string key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		/// <summary>Copies the elements of the model-state dictionary to an array, starting at a specified index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.ICollection`1" /> object. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.-or- <paramref name="arrayIndex" /> is equal to or greater than the length of <paramref name="array" />.-or- The number of elements in the source collection is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.-or- Type <paramref name="T" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000D50 RID: 3408 RVA: 0x0002350E File Offset: 0x0002170E
		public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
		{
			this._innerDictionary.CopyTo(array, arrayIndex);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000D51 RID: 3409 RVA: 0x0002351D File Offset: 0x0002171D
		public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0002352C File Offset: 0x0002172C
		private ModelState GetModelStateForKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ModelState modelState;
			if (!this.TryGetValue(key, out modelState))
			{
				modelState = new ModelState();
				this[key] = modelState;
			}
			return modelState;
		}

		/// <summary>Determines whether there are any <see cref="T:System.Web.Mvc.ModelError" /> objects that are associated with or prefixed with the specified key.</summary>
		/// <returns>true if the model-state dictionary contains a value that is associated with the specified key; otherwise, false.</returns>
		/// <param name="key">The key.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is null.</exception>
		// Token: 0x06000D53 RID: 3411 RVA: 0x00023577 File Offset: 0x00021777
		public bool IsValidField(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return DictionaryHelpers.FindKeysWithPrefix<ModelState>(this, key).All<KeyValuePair<string, ModelState>>((KeyValuePair<string, ModelState> entry) => entry.Value.Errors.Count == 0);
		}

		/// <summary>Copies the values from the specified <see cref="T:System.Web.Mvc.ModelStateDictionary" /> object into this dictionary, overwriting existing values if keys are the same.</summary>
		/// <param name="dictionary">The dictionary.</param>
		// Token: 0x06000D54 RID: 3412 RVA: 0x000235B0 File Offset: 0x000217B0
		public void Merge(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		/// <summary>Removes the first occurrence of the specified object from the model-state dictionary.</summary>
		/// <returns>true if <paramref name="item" /> was successfully removed the model-state dictionary; otherwise, false. This method also returns false if <paramref name="item" /> is not found in the model-state dictionary.</returns>
		/// <param name="item">The object to remove from the model-state dictionary.</param>
		/// <exception cref="T:System.NotSupportedException">The model-state dictionary is read-only.</exception>
		// Token: 0x06000D55 RID: 3413 RVA: 0x0002360C File Offset: 0x0002180C
		public bool Remove(KeyValuePair<string, ModelState> item)
		{
			return this._innerDictionary.Remove(item);
		}

		/// <summary>Removes the element that has the specified key from the model-state dictionary.</summary>
		/// <returns>true if the element is successfully removed; otherwise, false. This method also returns false if <paramref name="key" /> was not found in the model-state dictionary.</returns>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The model-state dictionary is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000D56 RID: 3414 RVA: 0x0002361A File Offset: 0x0002181A
		public bool Remove(string key)
		{
			return this._innerDictionary.Remove(key);
		}

		/// <summary>Sets the value for the specified key by using the specified value provider dictionary.</summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		// Token: 0x06000D57 RID: 3415 RVA: 0x00023628 File Offset: 0x00021828
		public void SetModelValue(string key, ValueProviderResult value)
		{
			this.GetModelStateForKey(key).Value = value;
		}

		/// <summary>Attempts to gets the value that is associated with the specified key.</summary>
		/// <returns>true if the object that implements <see cref="T:System.Collections.Generic.IDictionary`2" /> contains an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000D58 RID: 3416 RVA: 0x00023637 File Offset: 0x00021837
		public bool TryGetValue(string key, out ModelState value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000D59 RID: 3417 RVA: 0x00023646 File Offset: 0x00021846
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000368 RID: 872
		private readonly IDictionary<string, ModelState> _innerDictionary;
	}
}
