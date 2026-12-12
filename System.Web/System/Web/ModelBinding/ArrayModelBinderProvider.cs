using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for arrays.</summary>
	// Token: 0x0200062A RID: 1578
	public sealed class ArrayModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for arrays.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>A model binder object, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		// Token: 0x06004ECF RID: 20175 RVA: 0x001121A0 File Offset: 0x001103A0
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (!bindingContext.ModelMetadata.IsReadOnly && bindingContext.ModelType.IsArray && bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				Type elementType = bindingContext.ModelType.GetElementType();
				return (IModelBinder)Activator.CreateInstance(typeof(ArrayModelBinder<>).MakeGenericType(new Type[] { elementType }));
			}
			return null;
		}
	}
}
