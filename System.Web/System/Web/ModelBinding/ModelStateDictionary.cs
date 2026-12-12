using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Represents the state of model binding.</summary>
	// Token: 0x0200065D RID: 1629
	[Serializable]
	public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelStateDictionary" /> class.</summary>
		// Token: 0x06005001 RID: 20481 RVA: 0x00114AFB File Offset: 0x00112CFB
		public ModelStateDictionary()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelStateDictionary" /> class using an existing dictionary collection.</summary>
		/// <param name="dictionary">The dictionary.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dictionary" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005002 RID: 20482 RVA: 0x00114B14 File Offset: 0x00112D14
		public ModelStateDictionary(ModelStateDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			foreach (KeyValuePair<string, ModelState> keyValuePair in dictionary)
			{
				this._innerDictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		/// <summary>Gets the number of key/value pairs in the collection.</summary>
		/// <returns>The number of key/value pairs in the collection.</returns>
		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x06005003 RID: 20483 RVA: 0x00114B94 File Offset: 0x00112D94
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		/// <summary>Gets a value that indicates whether the dictionary is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the dictionary is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x00114BA1 File Offset: 0x00112DA1
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).IsReadOnly;
			}
		}

		/// <summary>Gets a value that indicates whether there are any errors in any of the model state objects in the dictionary.</summary>
		/// <returns>
		///     <see langword="false" /> if any errors were found; otherwise, <see langword="true" />.</returns>
		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06005005 RID: 20485 RVA: 0x00114BAE File Offset: 0x00112DAE
		public bool IsValid
		{
			get
			{
				return this.Values.All<ModelState>((ModelState modelState) => modelState.Errors.Count == 0);
			}
		}

		/// <summary>Gets a collection that contains the keys of the dictionary.</summary>
		/// <returns>The keys of the dictionary.</returns>
		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x00114BDA File Offset: 0x00112DDA
		public ICollection<string> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		/// <summary>Gets or sets the value that is associated with the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <returns>The item.</returns>
		// Token: 0x1700171D RID: 5917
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

		/// <summary>Gets a collection that contains the values of the dictionary.</summary>
		/// <returns>The values of the dictionary.</returns>
		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06005009 RID: 20489 RVA: 0x00114C14 File Offset: 0x00112E14
		public ICollection<ModelState> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		/// <summary>Adds the specified item to the dictionary.</summary>
		/// <param name="item">The item.</param>
		// Token: 0x0600500A RID: 20490 RVA: 0x00114C21 File Offset: 0x00112E21
		public void Add(KeyValuePair<string, ModelState> item)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Add(item);
		}

		/// <summary>Adds an item that has the specified key and value to the dictionary.</summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		// Token: 0x0600500B RID: 20491 RVA: 0x00114C2F File Offset: 0x00112E2F
		public void Add(string key, ModelState value)
		{
			this._innerDictionary.Add(key, value);
		}

		/// <summary>Adds a model error to the errors collection using the specified key and using the specified exception for the value.</summary>
		/// <param name="key">The key.</param>
		/// <param name="exception">The exception object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600500C RID: 20492 RVA: 0x00114C3E File Offset: 0x00112E3E
		public void AddModelError(string key, Exception exception)
		{
			this.GetModelStateForKey(key).Errors.Add(exception);
		}

		/// <summary>Adds the specified model error to the errors collection using the specified key and using the specified error message string for the value.</summary>
		/// <param name="key">The key.</param>
		/// <param name="errorMessage">The error message.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600500D RID: 20493 RVA: 0x00114C52 File Offset: 0x00112E52
		public void AddModelError(string key, string errorMessage)
		{
			this.GetModelStateForKey(key).Errors.Add(errorMessage);
		}

		/// <summary>Removes all items from the dictionary.</summary>
		// Token: 0x0600500E RID: 20494 RVA: 0x00114C66 File Offset: 0x00112E66
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		/// <summary>Determines whether the model-state dictionary contains a specific item.</summary>
		/// <param name="item">The item to locate in the model-state dictionary.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="item" /> is found in the dictionary; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600500F RID: 20495 RVA: 0x00114C73 File Offset: 0x00112E73
		public bool Contains(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Contains(item);
		}

		/// <summary>Determines whether the model-state dictionary contains the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005010 RID: 20496 RVA: 0x00114C81 File Offset: 0x00112E81
		public bool ContainsKey(string key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		/// <summary>Copies the elements of the dictionary to an array, starting at a specified index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the dictionary. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		// Token: 0x06005011 RID: 20497 RVA: 0x00114C8F File Offset: 0x00112E8F
		public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the dictionary.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06005012 RID: 20498 RVA: 0x00114C9E File Offset: 0x00112E9E
		public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06005013 RID: 20499 RVA: 0x00114CB0 File Offset: 0x00112EB0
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

		/// <summary>Determines whether there are any <see cref="T:System.Web.ModelBinding.ModelError" /> objects that are associated with the specified key or that are prefixed with the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <returns>
		///     <see langword="true" /> if any <see cref="T:System.Web.ModelBinding.ModelError" /> objects are associated with the specified key or prefixed with the specified key; otherwise, <see langword="false" />. If the key is not found in the dictionary, this method returns <see langword="true" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005014 RID: 20500 RVA: 0x00114CE5 File Offset: 0x00112EE5
		public bool IsValidField(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return DictionaryHelpers.FindKeysWithPrefix<ModelState>(this, key).All<KeyValuePair<string, ModelState>>((KeyValuePair<string, ModelState> entry) => entry.Value.Errors.Count == 0);
		}

		/// <summary>Copies the values from the specified model-state dictionary object into this dictionary, overwriting existing values if the keys are the same.</summary>
		/// <param name="dictionary">The model-state dictionary to be merged into this one.</param>
		// Token: 0x06005015 RID: 20501 RVA: 0x00114D20 File Offset: 0x00112F20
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

		/// <summary>Removes the first occurrence of the specified item from the model-state dictionary.</summary>
		/// <param name="item">The item to remove.</param>
		/// <returns>
		///     <see langword="true" /> if the item was successfully removed from the dictionary, or <see langword="false" /> if the item was not removed or was not found in the dictionary.</returns>
		// Token: 0x06005016 RID: 20502 RVA: 0x00114D7C File Offset: 0x00112F7C
		public bool Remove(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Remove(item);
		}

		/// <summary>Removes the item that has the specified key from the dictionary.</summary>
		/// <param name="key">The key of the item to remove.</param>
		/// <returns>
		///     <see langword="true" /> if the item was successfully removed from the dictionary, or <see langword="false" /> if the item was not removed or was not found in the dictionary.</returns>
		// Token: 0x06005017 RID: 20503 RVA: 0x00114D8A File Offset: 0x00112F8A
		public bool Remove(string key)
		{
			return this._innerDictionary.Remove(key);
		}

		/// <summary>Sets the value for the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		// Token: 0x06005018 RID: 20504 RVA: 0x00114D98 File Offset: 0x00112F98
		public void SetModelValue(string key, ValueProviderResult value)
		{
			this.GetModelStateForKey(key).Value = value;
		}

		/// <summary>Attempts to gets the value that is associated with the specified key.</summary>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, contains the value that is associated with the specified key, if the key was found; otherwise, contains the default value for the type of this parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains an item that has the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005019 RID: 20505 RVA: 0x00114DA7 File Offset: 0x00112FA7
		public bool TryGetValue(string key, out ModelState value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x0600501A RID: 20506 RVA: 0x00114DB6 File Offset: 0x00112FB6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04002AAE RID: 10926
		private readonly Dictionary<string, ModelState> _innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
	}
}
