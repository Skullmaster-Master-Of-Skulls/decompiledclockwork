using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for a collection of key/value pairs.</summary>
	// Token: 0x02000672 RID: 1650
	public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for a key/value pair collection.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The model binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the value provider does not contain a key and a value.</returns>
		// Token: 0x06005070 RID: 20592 RVA: 0x0011584C File Offset: 0x00113A4C
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			string text = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, "key");
			string text2 = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, "value");
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(text) && bindingContext.UnvalidatedValueProvider.ContainsPrefix(text2))
			{
				return ModelBinderUtil.GetPossibleBinderInstance(bindingContext.ModelType, typeof(KeyValuePair<, >), typeof(KeyValuePairModelBinder<, >));
			}
			return null;
		}
	}
}
