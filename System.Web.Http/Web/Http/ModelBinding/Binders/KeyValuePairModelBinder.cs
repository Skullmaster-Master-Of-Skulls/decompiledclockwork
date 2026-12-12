using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Maps a browser request to a key/value pair data object.</summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x02000149 RID: 329
	public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
	{
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0001AA8C File Offset: 0x00018C8C
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0001AA94 File Offset: 0x00018C94
		internal ModelMetadataProvider MetadataProvider { private get; set; }

		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <returns>true if model binding is successful; otherwise, false.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x06000824 RID: 2084 RVA: 0x0001AAA0 File Offset: 0x00018CA0
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelMetadataProvider modelMetadataProvider = this.MetadataProvider ?? actionContext.GetMetadataProvider();
			ModelBindingHelper.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), true);
			TKey tkey;
			bool flag = actionContext.TryBindStrongModel<TKey>(bindingContext, "key", modelMetadataProvider, out tkey);
			TValue tvalue;
			bool flag2 = actionContext.TryBindStrongModel<TValue>(bindingContext, "value", modelMetadataProvider, out tvalue);
			if (flag && flag2)
			{
				bindingContext.Model = new KeyValuePair<TKey, TValue>(tkey, tvalue);
			}
			return flag || flag2;
		}
	}
}
