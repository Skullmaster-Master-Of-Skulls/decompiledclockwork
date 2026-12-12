using System;
using System.Collections;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200067B RID: 1659
	internal static class ModelBinderUtil
	{
		// Token: 0x0600509D RID: 20637 RVA: 0x00115EAC File Offset: 0x001140AC
		public static TModel CastOrDefault<TModel>(object model)
		{
			if (!(model is TModel))
			{
				return default(TModel);
			}
			return (TModel)((object)model);
		}

		// Token: 0x0600509E RID: 20638 RVA: 0x00115ED1 File Offset: 0x001140D1
		public static string CreateIndexModelName(string parentName, int index)
		{
			return ModelBinderUtil.CreateIndexModelName(parentName, index.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600509F RID: 20639 RVA: 0x00115EE5 File Offset: 0x001140E5
		public static string CreateIndexModelName(string parentName, string index)
		{
			if (parentName.Length != 0)
			{
				return parentName + "[" + index + "]";
			}
			return "[" + index + "]";
		}

		// Token: 0x060050A0 RID: 20640 RVA: 0x00115F11 File Offset: 0x00114111
		public static string CreatePropertyModelName(string prefix, string propertyName)
		{
			if (string.IsNullOrEmpty(prefix))
			{
				return propertyName ?? string.Empty;
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				return prefix ?? string.Empty;
			}
			return prefix + "." + propertyName;
		}

		// Token: 0x060050A1 RID: 20641 RVA: 0x00115F48 File Offset: 0x00114148
		public static IModelBinder GetPossibleBinderInstance(Type closedModelType, Type openModelType, Type openBinderType)
		{
			Type[] typeArgumentsIfMatch = TypeHelpers.GetTypeArgumentsIfMatch(closedModelType, openModelType);
			if (typeArgumentsIfMatch == null)
			{
				return null;
			}
			return (IModelBinder)Activator.CreateInstance(openBinderType.MakeGenericType(typeArgumentsIfMatch));
		}

		// Token: 0x060050A2 RID: 20642 RVA: 0x00115F74 File Offset: 0x00114174
		public static object[] RawValueToObjectArray(object rawValue)
		{
			if (rawValue is string)
			{
				return new object[] { rawValue };
			}
			object[] array = rawValue as object[];
			if (array != null)
			{
				return array;
			}
			IEnumerable enumerable = rawValue as IEnumerable;
			if (enumerable != null)
			{
				return enumerable.Cast<object>().ToArray<object>();
			}
			return new object[] { rawValue };
		}

		// Token: 0x060050A3 RID: 20643 RVA: 0x00115FC0 File Offset: 0x001141C0
		public static void ReplaceEmptyStringWithNull(ModelMetadata modelMetadata, ref object model)
		{
			if (modelMetadata.ConvertEmptyStringToNull && ModelBinderUtil.StringIsEmptyOrWhitespace(model as string))
			{
				model = null;
			}
		}

		// Token: 0x060050A4 RID: 20644 RVA: 0x00115FDC File Offset: 0x001141DC
		private static bool StringIsEmptyOrWhitespace(string s)
		{
			if (s == null)
			{
				return false;
			}
			if (s.Length != 0)
			{
				for (int i = 0; i < s.Length; i++)
				{
					if (!char.IsWhiteSpace(s[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060050A5 RID: 20645 RVA: 0x00116018 File Offset: 0x00114218
		public static void ValidateBindingContext(ModelBindingContext bindingContext)
		{
			if (bindingContext == null)
			{
				throw new ArgumentNullException("bindingContext");
			}
			if (bindingContext.ModelMetadata == null)
			{
				throw Error.ModelBinderUtil_ModelMetadataCannotBeNull();
			}
		}

		// Token: 0x060050A6 RID: 20646 RVA: 0x00116038 File Offset: 0x00114238
		public static void ValidateBindingContext(ModelBindingContext bindingContext, Type requiredType, bool allowNullModel)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.ModelType != requiredType)
			{
				throw Error.ModelBinderUtil_ModelTypeIsWrong(bindingContext.ModelType, requiredType);
			}
			if (!allowNullModel && bindingContext.Model == null)
			{
				throw Error.ModelBinderUtil_ModelCannotBeNull(requiredType);
			}
			if (bindingContext.Model != null && !requiredType.IsInstanceOfType(bindingContext.Model))
			{
				throw Error.ModelBinderUtil_ModelInstanceIsWrong(bindingContext.Model.GetType(), requiredType);
			}
		}
	}
}
