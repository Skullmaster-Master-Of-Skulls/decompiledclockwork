using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063E RID: 1598
	internal static class Error
	{
		// Token: 0x06004F1F RID: 20255 RVA: 0x00112CC4 File Offset: 0x00110EC4
		public static InvalidOperationException BindingBehavior_ValueNotFound(string fieldName)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("BindingBehavior_ValueNotFound"), new object[] { fieldName });
			return new InvalidOperationException(text);
		}

		// Token: 0x06004F20 RID: 20256 RVA: 0x00112CF8 File Offset: 0x00110EF8
		public static ArgumentException Common_TypeMustImplementInterface(Type providedType, Type requiredInterfaceType, string parameterName)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustImplementInterface"), new object[] { providedType, requiredInterfaceType });
			return new ArgumentException(text, parameterName);
		}

		// Token: 0x06004F21 RID: 20257 RVA: 0x00112D30 File Offset: 0x00110F30
		public static ArgumentException GenericModelBinderProvider_ParameterMustSpecifyOpenGenericType(Type specifiedType, string parameterName)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("GenericModelBinderProvider_ParameterMustSpecifyOpenGenericType"), new object[] { specifiedType });
			return new ArgumentException(text, parameterName);
		}

		// Token: 0x06004F22 RID: 20258 RVA: 0x00112D64 File Offset: 0x00110F64
		public static ArgumentException GenericModelBinderProvider_TypeArgumentCountMismatch(Type modelType, Type modelBinderType)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("GenericModelBinderProvider_TypeArgumentCountMismatch"), new object[]
			{
				modelType,
				modelType.GetGenericArguments().Length,
				modelBinderType,
				modelBinderType.GetGenericArguments().Length
			});
			return new ArgumentException(text, "modelBinderType");
		}

		// Token: 0x06004F23 RID: 20259 RVA: 0x00112DC0 File Offset: 0x00110FC0
		public static InvalidOperationException ModelBinderProviderCollection_BinderForTypeNotFound(Type modelType)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderProviderCollection_BinderForTypeNotFound"), new object[] { modelType });
			return new InvalidOperationException(text);
		}

		// Token: 0x06004F24 RID: 20260 RVA: 0x00112DF4 File Offset: 0x00110FF4
		public static ArgumentException ModelBinderUtil_ModelCannotBeNull(Type expectedType)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderUtil_ModelCannotBeNull"), new object[] { expectedType });
			return new ArgumentException(text, "bindingContext");
		}

		// Token: 0x06004F25 RID: 20261 RVA: 0x00112E2C File Offset: 0x0011102C
		public static ArgumentException ModelBinderUtil_ModelInstanceIsWrong(Type actualType, Type expectedType)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderUtil_ModelInstanceIsWrong"), new object[] { actualType, expectedType });
			return new ArgumentException(text, "bindingContext");
		}

		// Token: 0x06004F26 RID: 20262 RVA: 0x00112E67 File Offset: 0x00111067
		public static ArgumentException ModelBinderUtil_ModelMetadataCannotBeNull()
		{
			return new ArgumentException(SR.GetString("ModelBinderUtil_ModelMetadataCannotBeNull"), "bindingContext");
		}

		// Token: 0x06004F27 RID: 20263 RVA: 0x00112E80 File Offset: 0x00111080
		public static ArgumentException ModelBinderUtil_ModelTypeIsWrong(Type actualType, Type expectedType)
		{
			string text = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderUtil_ModelTypeIsWrong"), new object[] { actualType, expectedType });
			return new ArgumentException(text, "bindingContext");
		}

		// Token: 0x06004F28 RID: 20264 RVA: 0x00112EBB File Offset: 0x001110BB
		public static InvalidOperationException ModelBindingContext_ModelMetadataMustBeSet()
		{
			return new InvalidOperationException(SR.GetString("ModelBindingContext_ModelMetadataMustBeSet"));
		}
	}
}
