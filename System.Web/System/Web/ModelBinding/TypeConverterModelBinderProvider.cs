using System;
using System.ComponentModel;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for a model that requires type conversion.</summary>
	// Token: 0x0200068B RID: 1675
	public sealed class TypeConverterModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for a model that requires type conversion.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the type cannot be converted or there is no value to convert.</returns>
		// Token: 0x0600510C RID: 20748 RVA: 0x0011726C File Offset: 0x0011546C
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.GetValue(bindingContext.ModelName, !bindingContext.ValidateRequest) == null)
			{
				return null;
			}
			if (!TypeDescriptor.GetConverter(bindingContext.ModelType).CanConvertFrom(typeof(string)))
			{
				return null;
			}
			return new TypeConverterModelBinder();
		}
	}
}
