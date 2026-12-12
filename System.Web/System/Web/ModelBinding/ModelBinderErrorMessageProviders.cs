using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for model-binder error message providers.</summary>
	// Token: 0x02000675 RID: 1653
	public static class ModelBinderErrorMessageProviders
	{
		/// <summary>Returns the current provider for type-conversion error messages.</summary>
		/// <returns>The error message provider.</returns>
		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x06005077 RID: 20599 RVA: 0x001159D6 File Offset: 0x00113BD6
		// (set) Token: 0x06005078 RID: 20600 RVA: 0x001159F5 File Offset: 0x00113BF5
		public static ModelBinderErrorMessageProvider TypeConversionErrorMessageProvider
		{
			get
			{
				if (ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider == null)
				{
					ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider = new ModelBinderErrorMessageProvider(ModelBinderErrorMessageProviders.DefaultTypeConversionErrorMessageProvider);
				}
				return ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider;
			}
			set
			{
				ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider = value;
			}
		}

		/// <summary>Returns the current provider for value-required error messages.</summary>
		/// <returns>The error message provider.</returns>
		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x06005079 RID: 20601 RVA: 0x001159FD File Offset: 0x00113BFD
		// (set) Token: 0x0600507A RID: 20602 RVA: 0x00115A1C File Offset: 0x00113C1C
		public static ModelBinderErrorMessageProvider ValueRequiredErrorMessageProvider
		{
			get
			{
				if (ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider == null)
				{
					ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider = new ModelBinderErrorMessageProvider(ModelBinderErrorMessageProviders.DefaultValueRequiredErrorMessageProvider);
				}
				return ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider;
			}
			set
			{
				ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider = value;
			}
		}

		// Token: 0x0600507B RID: 20603 RVA: 0x00115A24 File Offset: 0x00113C24
		private static string DefaultTypeConversionErrorMessageProvider(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return ModelBinderErrorMessageProviders.GetResourceCommon(modelBindingExecutionContext, modelMetadata, incomingValue, new Func<ModelBindingExecutionContext, string>(ModelBinderErrorMessageProviders.GetValueInvalidResource));
		}

		// Token: 0x0600507C RID: 20604 RVA: 0x00115A3A File Offset: 0x00113C3A
		private static string DefaultValueRequiredErrorMessageProvider(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return ModelBinderErrorMessageProviders.GetResourceCommon(modelBindingExecutionContext, modelMetadata, incomingValue, new Func<ModelBindingExecutionContext, string>(ModelBinderErrorMessageProviders.GetValueRequiredResource));
		}

		// Token: 0x0600507D RID: 20605 RVA: 0x00115A50 File Offset: 0x00113C50
		private static string GetResourceCommon(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue, Func<ModelBindingExecutionContext, string> resourceAccessor)
		{
			string displayName = modelMetadata.GetDisplayName();
			string text = resourceAccessor(modelBindingExecutionContext);
			return string.Format(CultureInfo.CurrentCulture, text, new object[] { incomingValue, displayName });
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x00115A87 File Offset: 0x00113C87
		private static string GetUserResourceString(ModelBindingExecutionContext modelBindingExecutionContext, string resourceName)
		{
			return ModelBinderErrorMessageProviders.GetUserResourceString(modelBindingExecutionContext, resourceName, string.Empty);
		}

		// Token: 0x0600507F RID: 20607 RVA: 0x00115A95 File Offset: 0x00113C95
		internal static string GetUserResourceString(ModelBindingExecutionContext modelBindingExecutionContext, string resourceName, string resourceClassKey)
		{
			if (string.IsNullOrEmpty(resourceClassKey) || modelBindingExecutionContext == null || modelBindingExecutionContext.HttpContext == null)
			{
				return null;
			}
			return modelBindingExecutionContext.HttpContext.GetGlobalResourceObject(resourceClassKey, resourceName, CultureInfo.CurrentUICulture) as string;
		}

		// Token: 0x06005080 RID: 20608 RVA: 0x00115AC3 File Offset: 0x00113CC3
		private static string GetValueInvalidResource(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			return ModelBinderErrorMessageProviders.GetUserResourceString(modelBindingExecutionContext, "PropertyValueInvalid") ?? SR.GetString("ModelBinderConfig_ValueInvalid");
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x00115ADE File Offset: 0x00113CDE
		private static string GetValueRequiredResource(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			return ModelBinderErrorMessageProviders.GetUserResourceString(modelBindingExecutionContext, "PropertyValueRequired") ?? SR.GetString("ModelBinderConfig_ValueRequired");
		}

		// Token: 0x04002AC3 RID: 10947
		private static ModelBinderErrorMessageProvider _typeConversionErrorMessageProvider;

		// Token: 0x04002AC4 RID: 10948
		private static ModelBinderErrorMessageProvider _valueRequiredErrorMessageProvider;
	}
}
