using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to a key/value pair data object.</summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x02000674 RID: 1652
	public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
	{
		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x06005073 RID: 20595 RVA: 0x0011594F File Offset: 0x00113B4F
		// (set) Token: 0x06005074 RID: 20596 RVA: 0x0011596A File Offset: 0x00113B6A
		internal ModelMetadataProvider MetadataProvider
		{
			get
			{
				if (this._metadataProvider == null)
				{
					this._metadataProvider = ModelMetadataProviders.Current;
				}
				return this._metadataProvider;
			}
			set
			{
				this._metadataProvider = value;
			}
		}

		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005075 RID: 20597 RVA: 0x00115974 File Offset: 0x00113B74
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), true);
			TKey tkey;
			bool flag = KeyValuePairModelBinderUtil.TryBindStrongModel<TKey>(modelBindingExecutionContext, bindingContext, "key", this.MetadataProvider, out tkey);
			TValue tvalue;
			bool flag2 = KeyValuePairModelBinderUtil.TryBindStrongModel<TValue>(modelBindingExecutionContext, bindingContext, "value", this.MetadataProvider, out tvalue);
			if (flag && flag2)
			{
				bindingContext.Model = new KeyValuePair<TKey, TValue>(tkey, tvalue);
			}
			return flag || flag2;
		}

		// Token: 0x04002AC2 RID: 10946
		private ModelMetadataProvider _metadataProvider;
	}
}
