using System;

namespace System.Web.ModelBinding
{
	/// <summary>Defines the method that is required for a model binder.</summary>
	// Token: 0x02000671 RID: 1649
	public interface IModelBinder
	{
		/// <summary>Binds the model to a value by using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600506F RID: 20591
		bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext);
	}
}
