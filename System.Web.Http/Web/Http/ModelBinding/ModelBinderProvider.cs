using System;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Provides an abstract base class for model binder providers.</summary>
	// Token: 0x020000FB RID: 251
	public abstract class ModelBinderProvider
	{
		/// <summary>Finds a binder for the given type.</summary>
		/// <returns>A binder, which can attempt to bind this type. Or null if the binder knows statically that it will never be able to bind the type.</returns>
		/// <param name="configuration">A configuration object.</param>
		/// <param name="modelType">The type of the model to bind against.</param>
		// Token: 0x0600061E RID: 1566
		public abstract IModelBinder GetBinder(HttpConfiguration configuration, Type modelType);
	}
}
