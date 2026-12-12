using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for a model that does not require type conversion.</summary>
	// Token: 0x0200068E RID: 1678
	[ModelBinderProviderOptions(FrontOfList = true)]
	public sealed class TypeMatchModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for a model that does not require type conversion.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		// Token: 0x06005116 RID: 20758 RVA: 0x001173FD File Offset: 0x001155FD
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			if (TypeMatchModelBinder.GetCompatibleValueProviderResult(bindingContext) == null)
			{
				return null;
			}
			return new TypeMatchModelBinder();
		}
	}
}
