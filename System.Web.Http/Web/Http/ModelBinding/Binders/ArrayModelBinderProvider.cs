using System;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for arrays.</summary>
	// Token: 0x0200013A RID: 314
	public sealed class ArrayModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for arrays.</summary>
		/// <returns>A model binder object or null if the attempt to get a model binder is unsuccessful.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The type of model.</param>
		// Token: 0x060007D7 RID: 2007 RVA: 0x0001A130 File Offset: 0x00018330
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (!modelType.IsArray)
			{
				return null;
			}
			Type elementType = modelType.GetElementType();
			return (IModelBinder)Activator.CreateInstance(typeof(ArrayModelBinder<>).MakeGenericType(new Type[] { elementType }));
		}
	}
}
