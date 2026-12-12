using System;
using System.Collections.Generic;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for a collection of key/value pairs.</summary>
	// Token: 0x02000148 RID: 328
	public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>The associated model binder.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The type of model.</param>
		// Token: 0x06000820 RID: 2080 RVA: 0x0001AA68 File Offset: 0x00018C68
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			return ModelBindingHelper.GetPossibleBinderInstance(modelType, typeof(KeyValuePair<, >), typeof(KeyValuePairModelBinder<, >));
		}
	}
}
