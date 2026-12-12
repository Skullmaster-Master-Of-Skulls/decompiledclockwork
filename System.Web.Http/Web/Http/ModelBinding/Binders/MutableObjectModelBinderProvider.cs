using System;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for mutable objects.</summary>
	// Token: 0x0200017F RID: 383
	public sealed class MutableObjectModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieves the model binder for the specified type.</summary>
		/// <returns>The model binder.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The type of the model to retrieve.</param>
		// Token: 0x06000A04 RID: 2564 RVA: 0x00021330 File Offset: 0x0001F530
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			if (!MutableObjectModelBinder.CanBindType(modelType))
			{
				return null;
			}
			return new MutableObjectModelBinder();
		}
	}
}
