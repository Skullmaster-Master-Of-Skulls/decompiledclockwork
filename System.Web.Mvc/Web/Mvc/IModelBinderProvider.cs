using System;

namespace System.Web.Mvc
{
	/// <summary>Defines methods that enable dynamic implementations of model binding for classes that implement the <see cref="T:System.Web.Mvc.IModelBinder" /> interface. </summary>
	// Token: 0x020000BA RID: 186
	public interface IModelBinderProvider
	{
		/// <summary>Returns the model binder for the specified type.</summary>
		/// <returns>The model binder for the specified type.</returns>
		/// <param name="modelType">The type of the model.</param>
		// Token: 0x060004F8 RID: 1272
		IModelBinder GetBinder(Type modelType);
	}
}
