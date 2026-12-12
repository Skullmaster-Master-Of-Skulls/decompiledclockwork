using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a model binder.</summary>
	// Token: 0x02000073 RID: 115
	public interface IModelBinder
	{
		/// <summary>Binds the model to a value by using the specified controller context and binding context.</summary>
		/// <returns>The bound value.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x060003B4 RID: 948
		object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext);
	}
}
