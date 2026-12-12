using System;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to a data object. This class is used when model binding does not require type conversion. </summary>
	// Token: 0x0200068D RID: 1677
	public sealed class TypeMatchModelBinder : IModelBinder
	{
		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005113 RID: 20755 RVA: 0x0011736C File Offset: 0x0011556C
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ValueProviderResult compatibleValueProviderResult = TypeMatchModelBinder.GetCompatibleValueProviderResult(bindingContext);
			if (compatibleValueProviderResult == null)
			{
				return false;
			}
			bindingContext.ModelState.SetModelValue(bindingContext.ModelName, compatibleValueProviderResult);
			object rawValue = compatibleValueProviderResult.RawValue;
			ModelBinderUtil.ReplaceEmptyStringWithNull(bindingContext.ModelMetadata, ref rawValue);
			bindingContext.Model = rawValue;
			return true;
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x001173B4 File Offset: 0x001155B4
		internal static ValueProviderResult GetCompatibleValueProviderResult(ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			ValueProviderResult value = bindingContext.UnvalidatedValueProvider.GetValue(bindingContext.ModelName, !bindingContext.ValidateRequest);
			if (value == null)
			{
				return null;
			}
			if (!TypeHelpers.IsCompatibleObject(bindingContext.ModelType, value.RawValue))
			{
				return null;
			}
			return value;
		}
	}
}
