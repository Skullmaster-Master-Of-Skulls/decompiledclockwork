using System;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for a model that does not require type conversion.</summary>
	// Token: 0x02000185 RID: 389
	public sealed class TypeMatchModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>The associated model binder.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The type of model.</param>
		// Token: 0x06000A16 RID: 2582 RVA: 0x00021710 File Offset: 0x0001F910
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			return TypeMatchModelBinderProvider._binder;
		}

		// Token: 0x040002FD RID: 765
		private static readonly TypeMatchModelBinder _binder = new TypeMatchModelBinder();
	}
}
