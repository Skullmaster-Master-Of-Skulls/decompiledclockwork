using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.WebPages.Html
{
	/// <summary>Represents the result of binding a posted form to an action method, which includes information such as validation status and validation error messages.</summary>
	// Token: 0x02000087 RID: 135
	public class ModelStateDictionary : IDictionary<string, ModelState>, ICollection<KeyValuePair<string, ModelState>>, IEnumerable<KeyValuePair<string, ModelState>>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.WebPages.Html.ModelStateDictionary" /> class.</summary>
		// Token: 0x0600040F RID: 1039 RVA: 0x0000CF3E File Offset: 0x0000B13E
		public ModelStateDictionary()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.WebPages.Html.ModelStateDictionary" /> class by using values that are copied from the specified model-state dictionary.</summary>
		/// <param name="dictionary">The model-state dictionary that values are copied from.</param>
		// Token: 0x06000410 RID: 1040 RVA: 0x0000CF58 File Offset: 0x0000B158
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

		/// <summary>Gets the number of model states that the model-state dictionary contains.</summary>
		/// <returns>The number of model states in the model-state dictionary.</returns>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		/// <summary>Gets a value that indicates whether the model-state dictionary is read-only.</summary>
		/// <returns>true if the model-state dictionary is read-only; otherwise, false.</returns>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000CFE5 File Offset: 0x0000B1E5
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).IsReadOnly;
			}
		}

		/// <summary>Gets a value that indicates whether any error messages are associated with any model state in the model-state dictionary.</summary>
		/// <returns>true if any error messages are associated with any model state in the dictionary; otherwise, false.</returns>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000CFFA File Offset: 0x0000B1FA
		public bool IsValid
		{
			get
			{
				return !this.Values.SelectMany<ModelState, string>((ModelState modelState) => modelState.Errors).Any<string>();
			}
		}

		/// <summary>Gets a list that contains the keys in the model-state dictionary.</summary>
		/// <returns>The list of keys in the dictionary.</returns>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000D02C File Offset: 0x0000B22C
		public ICollection<string> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		/// <summary>Gets a list that contains the values in the model-state dictionary.</summary>
		/// <returns>The list of values in the dictionary.</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000D039 File Offset: 0x0000B239
		public ICollection<ModelState> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		/// <summary>Gets or sets the model state that is associated with the specified key in the model-state dictionary.</summary>
		/// <returns>The model state that is associated with the specified key in the dictionary.</returns>
		// Token: 0x170000E5 RID: 229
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

		/// <summary>Adds the specified item to the model-state dictionary.</summary>
		/// <param name="item">The item to add to the model-state dictionary.</param>
		// Token: 0x06000418 RID: 1048 RVA: 0x0000D074 File Offset: 0x0000B274
		public void Add(KeyValuePair<string, ModelState> item)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Add(item);
		}

		/// <summary>Adds an item that has the specified key and value to the model-state dictionary.</summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		// Token: 0x06000419 RID: 1049 RVA: 0x0000D082 File Offset: 0x0000B282
		public void Add(string key, ModelState value)
		{
			this._innerDictionary.Add(key, value);
		}

		/// <summary>Adds an error message to the model state that is associated with the specified key.</summary>
		/// <param name="key">The key that is associated with the model state that the error message is added to.</param>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x0600041A RID: 1050 RVA: 0x0000D091 File Offset: 0x0000B291
		public void AddError(string key, string errorMessage)
		{
			this.GetModelStateForKey(key).Errors.Add(errorMessage);
		}

		/// <summary>Adds an error message to the model state that is associated with the entire form.</summary>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x0600041B RID: 1051 RVA: 0x0000D0A5 File Offset: 0x0000B2A5
		public void AddFormError(string errorMessage)
		{
			this.GetModelStateForKey("_FORM").Errors.Add(errorMessage);
		}

		/// <summary>Removes all items from the model-state dictionary.</summary>
		// Token: 0x0600041C RID: 1052 RVA: 0x0000D0BD File Offset: 0x0000B2BD
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		/// <summary>Determines whether the model-state dictionary contains the specified item.</summary>
		/// <returns>true if the model-state dictionary contains the specified item; otherwise, false.</returns>
		/// <param name="item">The item to look for.</param>
		// Token: 0x0600041D RID: 1053 RVA: 0x0000D0CA File Offset: 0x0000B2CA
		public bool Contains(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Contains(item);
		}

		/// <summary>Determines whether the model-state dictionary contains the specified key.</summary>
		/// <returns>true if the model-state dictionary contains the specified key; otherwise, false.</returns>
		/// <param name="key">The key to look for.</param>
		// Token: 0x0600041E RID: 1054 RVA: 0x0000D0D8 File Offset: 0x0000B2D8
		public bool ContainsKey(string key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		/// <summary>Copies the elements of the model-state dictionary to an array, starting at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> instance where the elements will be copied to.</param>
		/// <param name="arrayIndex">The index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x0600041F RID: 1055 RVA: 0x0000D0E6 File Offset: 0x0000B2E6
		public void CopyTo(KeyValuePair<string, ModelState>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000420 RID: 1056 RVA: 0x0000D0F5 File Offset: 0x0000B2F5
		public IEnumerator<KeyValuePair<string, ModelState>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000D108 File Offset: 0x0000B308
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
				this._innerDictionary[key] = modelState;
			}
			return modelState;
		}

		/// <summary>Determines whether any error messages are associated with the specified key.</summary>
		/// <returns>true if no error messages are associated with the specified key, or the specified key does not exist; otherwise, false.</returns>
		/// <param name="key">The key.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null.</exception>
		// Token: 0x06000422 RID: 1058 RVA: 0x0000D144 File Offset: 0x0000B344
		public bool IsValidField(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ModelState modelState = this[key];
			return modelState == null || !modelState.Errors.Any<string>();
		}

		/// <summary>Copies the values from the specified model-state dictionary into this <see cref="T:System.Web.WebPages.Html.ModelStateDictionary" /> instance, overwriting existing values when the keys are the same.</summary>
		/// <param name="dictionary">The model-state dictionary that values are copied from.</param>
		// Token: 0x06000423 RID: 1059 RVA: 0x0000D17C File Offset: 0x0000B37C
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
		/// <returns>true if the item was successfully removed from the model-state dictionary; false if the item was not removed or if the item does not exist in the model-state dictionary.</returns>
		/// <param name="item">The item to remove.</param>
		// Token: 0x06000424 RID: 1060 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
		public bool Remove(KeyValuePair<string, ModelState> item)
		{
			return ((ICollection<KeyValuePair<string, ModelState>>)this._innerDictionary).Remove(item);
		}

		/// <summary>Removes the item that has the specified key from the model-state dictionary.</summary>
		/// <returns>true if the item was successfully removed from the model-state dictionary; false if the item was not removed or does not exist in the model-state dictionary.</returns>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x06000425 RID: 1061 RVA: 0x0000D1E6 File Offset: 0x0000B3E6
		public bool Remove(string key)
		{
			return this._innerDictionary.Remove(key);
		}

		/// <summary>Gets the model-state value that is associated with the specified key.</summary>
		/// <returns>true if the model-state dictionary contains an element that has the specified key; otherwise, false.</returns>
		/// <param name="key">The key to get the value of.</param>
		/// <param name="value">When this method returns, if the key is found, contains the model-state value that is associated with the specified key; otherwise, contains the default value for the <see cref="T:System.Web.WebPages.Html.ModelState" /> type. This parameter is passed uninitialized.</param>
		// Token: 0x06000426 RID: 1062 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		public bool TryGetValue(string key, out ModelState value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		/// <summary>Sets the value of the model state that is associated with the specified key.</summary>
		/// <param name="key">The key to set the value of.</param>
		/// <param name="value">The value to set the key to.</param>
		// Token: 0x06000427 RID: 1063 RVA: 0x0000D204 File Offset: 0x0000B404
		public void SetModelValue(string key, object value)
		{
			ModelState modelStateForKey = this.GetModelStateForKey(key);
			modelStateForKey.Value = value;
		}

		/// <summary>Returns an enumerator that can be used to iterate through the model-state dictionary.</summary>
		/// <returns>An enumerator that can be used to iterate through the model-state dictionary.</returns>
		// Token: 0x06000428 RID: 1064 RVA: 0x0000D220 File Offset: 0x0000B420
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04000129 RID: 297
		internal const string FormFieldKey = "_FORM";

		// Token: 0x0400012A RID: 298
		private readonly Dictionary<string, ModelState> _innerDictionary = new Dictionary<string, ModelState>(StringComparer.OrdinalIgnoreCase);
	}
}
