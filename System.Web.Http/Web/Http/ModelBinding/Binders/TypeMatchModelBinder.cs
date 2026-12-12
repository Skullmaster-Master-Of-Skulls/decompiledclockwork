using System;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Maps a browser request to a data object. This class is used when model binding does not require type conversion.</summary>
	// Token: 0x02000184 RID: 388
	public sealed class TypeMatchModelBinder : IModelBinder
	{
		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <returns>true if model binding is successful; otherwise, false.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x06000A13 RID: 2579 RVA: 0x000215B4 File Offset: 0x0001F7B4
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ValueProviderResult compatibleValueProviderResult = TypeMatchModelBinder.GetCompatibleValueProviderResult(bindingContext);
			if (compatibleValueProviderResult == null)
			{
				return false;
			}
			bindingContext.ModelState.SetModelValue(bindingContext.ModelName, compatibleValueProviderResult);
			object rawValue = compatibleValueProviderResult.RawValue;
			ModelBindingHelper.ReplaceEmptyStringWithNull(bindingContext.ModelMetadata, ref rawValue);
			bindingContext.Model = rawValue;
			if (bindingContext.ModelMetadata.IsComplexType)
			{
				HttpControllerContext controllerContext = actionContext.ControllerContext;
				if (controllerContext == null)
				{
					throw Error.Argument("actionContext", SRResources.TypePropertyMustNotBeNull, new object[]
					{
						typeof(HttpActionContext).Name,
						"ControllerContext"
					});
				}
				HttpConfiguration configuration = controllerContext.Configuration;
				if (configuration == null)
				{
					throw Error.Argument("actionContext", SRResources.TypePropertyMustNotBeNull, new object[]
					{
						typeof(HttpControllerContext).Name,
						"Configuration"
					});
				}
				ServicesContainer services = configuration.Services;
				IBodyModelValidator bodyModelValidator = services.GetBodyModelValidator();
				ModelMetadataProvider modelMetadataProvider = services.GetModelMetadataProvider();
				if (bodyModelValidator != null && modelMetadataProvider != null)
				{
					bodyModelValidator.Validate(rawValue, bindingContext.ModelType, modelMetadataProvider, actionContext, bindingContext.ModelName);
				}
			}
			return true;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x000216C8 File Offset: 0x0001F8C8
		internal static ValueProviderResult GetCompatibleValueProviderResult(ModelBindingContext bindingContext)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext);
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
			if (value == null)
			{
				return null;
			}
			if (!TypeHelper.IsCompatibleObject(bindingContext.ModelType, value.RawValue))
			{
				return null;
			}
			return value;
		}
	}
}
