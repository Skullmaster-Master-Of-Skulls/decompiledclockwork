using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model binder for a collection.</summary>
	// Token: 0x02000631 RID: 1585
	public sealed class CollectionModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for a collection.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		// Token: 0x06004EDD RID: 20189 RVA: 0x00112320 File Offset: 0x00110520
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return CollectionModelBinderUtil.GetGenericBinder(typeof(ICollection<>), typeof(List<>), typeof(CollectionModelBinder<>), bindingContext.ModelMetadata);
			}
			return null;
		}
	}
}
