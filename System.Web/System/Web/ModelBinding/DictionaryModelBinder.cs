using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to a dictionary data object.</summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x0200063C RID: 1596
	public class DictionaryModelBinder<TKey, TValue> : CollectionModelBinder<KeyValuePair<TKey, TValue>>
	{
		/// <summary>Converts the collection to a dictionary.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <param name="newCollection">The new collection.</param>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x06004F14 RID: 20244 RVA: 0x00112BFD File Offset: 0x00110DFD
		protected override bool CreateOrReplaceCollection(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, IList<KeyValuePair<TKey, TValue>> newCollection)
		{
			CollectionModelBinderUtil.CreateOrReplaceDictionary<TKey, TValue>(bindingContext, newCollection, () => new Dictionary<TKey, TValue>());
			return true;
		}
	}
}
