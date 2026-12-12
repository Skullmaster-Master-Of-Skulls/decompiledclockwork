using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc.Html
{
	/// <summary>Provides methods for working with enumeration values and select lists.</summary>
	// Token: 0x02000040 RID: 64
	public static class EnumHelper
	{
		/// <summary>Gets a value indicating whether the given type or an expression of this type is suitable for use in <see cref="M:System.Web.Mvc.Html.EnumHelper.GetSelectList(System.Type)" /> and <see cref="M:System.Web.Mvc.Html.SelectExtensions.EnumDropDownListFor``2(System.Web.Mvc.HtmlHelper{``0},System.Linq.Expressions.Expression{System.Func{``0,``1}})" /> calls.</summary>
		/// <returns>true if <see cref="M:System.Web.Mvc.Html.EnumHelper.GetSelectList(System.Type)" /> will not throw when passed the given type and <see cref="M:System.Web.Mvc.Html.SelectExtensions.EnumDropDownListFor``2(System.Web.Mvc.HtmlHelper{``0},System.Linq.Expressions.Expression{System.Func{``0,``1}})" /> will not throw when passed an expression of this type; otherwise, false.</returns>
		/// <param name="type">The type to check.</param>
		// Token: 0x06000138 RID: 312 RVA: 0x00005B70 File Offset: 0x00003D70
		public static bool IsValidForEnumHelper(Type type)
		{
			bool flag = false;
			if (type != null)
			{
				Type type2 = Nullable.GetUnderlyingType(type) ?? type;
				if (type2.IsEnum)
				{
					flag = !EnumHelper.HasFlagsInternal(type2);
				}
			}
			return flag;
		}

		/// <summary>Gets a value indicating whether the given metadata or associated expression is suitable for use in <see cref="M:System.Web.Mvc.Html.EnumHelper.GetSelectList(System.Web.Mvc.ModelMetadata)" /> and <see cref="M:System.Web.Mvc.Html.SelectExtensions.EnumDropDownListFor``2(System.Web.Mvc.HtmlHelper{``0},System.Linq.Expressions.Expression{System.Func{``0,``1}})" /> calls.</summary>
		/// <returns>true if <see cref="M:System.Web.Mvc.Html.EnumHelper.GetSelectList(System.Web.Mvc.ModelMetadata)" /> will return not throw when passed given <see cref="T:System.Web.Mvc.ModelMetadata" /> and <see cref="M:System.Web.Mvc.Html.SelectExtensions.EnumDropDownListFor``2(System.Web.Mvc.HtmlHelper{``0},System.Linq.Expressions.Expression{System.Func{``0,``1}})" /> will not throw when passed associated expression; otherwise, false.</returns>
		/// <param name="metadata">The metadata to check.</param>
		// Token: 0x06000139 RID: 313 RVA: 0x00005BA7 File Offset: 0x00003DA7
		public static bool IsValidForEnumHelper(ModelMetadata metadata)
		{
			return metadata != null && EnumHelper.IsValidForEnumHelper(metadata.ModelType);
		}

		/// <summary>Gets a list of <see cref="T:System.Web.Mvc.SelectListItem" /> objects corresponding to enum constants defined in the given type.</summary>
		/// <returns>A list for the given <paramref name="type" />.</returns>
		/// <param name="type">The type to evaluate.</param>
		// Token: 0x0600013A RID: 314 RVA: 0x00005BBC File Offset: 0x00003DBC
		public static IList<SelectListItem> GetSelectList(Type type)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (!EnumHelper.IsValidForEnumHelper(type))
			{
				throw Error.Argument("type", MvcResources.EnumHelper_InvalidParameterType, new object[] { type.FullName });
			}
			IList<SelectListItem> list = new List<SelectListItem>();
			Type type2 = Nullable.GetUnderlyingType(type) ?? type;
			if (type2 != type)
			{
				list.Add(new SelectListItem
				{
					Text = string.Empty,
					Value = string.Empty
				});
			}
			foreach (FieldInfo fieldInfo in type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.GetField))
			{
				object rawConstantValue = fieldInfo.GetRawConstantValue();
				list.Add(new SelectListItem
				{
					Text = EnumHelper.GetDisplayName(fieldInfo),
					Value = rawConstantValue.ToString()
				});
			}
			return list;
		}

		/// <summary>Gets a list of <see cref="T:System.Web.Mvc.SelectListItem" /> objects corresponding to enum constants defined in the given metadata.</summary>
		/// <returns>A list for the given metadata.</returns>
		/// <param name="metadata">The model metadata to evaluate.</param>
		// Token: 0x0600013B RID: 315 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public static IList<SelectListItem> GetSelectList(ModelMetadata metadata)
		{
			if (metadata == null)
			{
				throw Error.ArgumentNull("metadata");
			}
			if (metadata.ModelType == null)
			{
				throw Error.Argument("metadata", MvcResources.EnumHelper_InvalidMetadataParameter, new object[0]);
			}
			if (!EnumHelper.IsValidForEnumHelper(metadata))
			{
				throw Error.Argument("metadata", MvcResources.EnumHelper_InvalidParameterType, new object[] { metadata.ModelType.FullName });
			}
			return EnumHelper.GetSelectList(metadata.ModelType);
		}

		/// <summary>Gets a list of <see cref="T:System.Web.Mvc.SelectListItem" /> objects corresponding to enum constants defined in the given type.  Also ensures the <paramref name="value" /> will round-trip even if it does not match a defined constant and sets the Selected property to true for one element in the returned list -- matching the <paramref name="value" />.</summary>
		/// <returns>A list for the given <paramref name="type" />, possibly extended to include an unrecognized <paramref name="value" />.</returns>
		/// <param name="type">The type to evaluate.</param>
		/// <param name="value">The value from type to select.</param>
		// Token: 0x0600013C RID: 316 RVA: 0x00005D18 File Offset: 0x00003F18
		public static IList<SelectListItem> GetSelectList(Type type, Enum value)
		{
			IList<SelectListItem> selectList = EnumHelper.GetSelectList(type);
			Type type2 = ((value == null) ? null : value.GetType());
			if (type2 != null && type2 != type && type2 != Nullable.GetUnderlyingType(type))
			{
				throw Error.Argument("value", MvcResources.EnumHelper_InvalidValueParameter, new object[] { type2.FullName, type.FullName });
			}
			if (value == null && selectList.Count != 0 && string.IsNullOrEmpty(selectList[0].Value))
			{
				selectList[0].Selected = true;
			}
			else
			{
				string text = ((value == null) ? "0" : value.ToString("d"));
				bool flag = false;
				int num = selectList.Count - 1;
				while (!flag && num >= 0)
				{
					SelectListItem selectListItem = selectList[num];
					selectListItem.Selected = text == selectListItem.Value;
					flag |= selectListItem.Selected;
					num--;
				}
				if (!flag)
				{
					if (selectList.Count != 0 && string.IsNullOrEmpty(selectList[0].Value))
					{
						selectList[0].Selected = true;
						selectList[0].Value = text;
					}
					else
					{
						selectList.Insert(0, new SelectListItem
						{
							Selected = true,
							Text = string.Empty,
							Value = text
						});
					}
				}
			}
			return selectList;
		}

		/// <summary>Gets a list of <see cref="T:System.Web.Mvc.SelectListItem" /> objects corresponding to enum constants defined in the given metadata.  Also ensures the value will round-trip even if it does not match a defined constant and sets the Selected property to true for one element in the returned list -- matching the value.</summary>
		/// <returns>A list for the given <paramref name="metadata" />, possibly extended to include an unrecognized <paramref name="value" />.</returns>
		/// <param name="metadata">The metadata to evaluate.</param>
		/// <param name="value">Value from the type of metadata to select.</param>
		// Token: 0x0600013D RID: 317 RVA: 0x00005E78 File Offset: 0x00004078
		public static IList<SelectListItem> GetSelectList(ModelMetadata metadata, Enum value)
		{
			if (metadata == null)
			{
				throw Error.ArgumentNull("metadata");
			}
			if (metadata.ModelType == null)
			{
				throw Error.Argument("metadata", MvcResources.EnumHelper_InvalidMetadataParameter, new object[0]);
			}
			if (!EnumHelper.IsValidForEnumHelper(metadata))
			{
				throw Error.Argument("metadata", MvcResources.EnumHelper_InvalidParameterType, new object[] { metadata.ModelType.FullName });
			}
			return EnumHelper.GetSelectList(metadata.ModelType, value);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005EF4 File Offset: 0x000040F4
		internal static bool HasFlags(Type type)
		{
			Type type2 = Nullable.GetUnderlyingType(type) ?? type;
			return EnumHelper.HasFlagsInternal(type2);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005F14 File Offset: 0x00004114
		private static bool HasFlagsInternal(Type type)
		{
			FlagsAttribute customAttribute = type.GetCustomAttribute<FlagsAttribute>(false);
			return customAttribute != null;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005F30 File Offset: 0x00004130
		private static string GetDisplayName(FieldInfo field)
		{
			DisplayAttribute customAttribute = field.GetCustomAttribute<DisplayAttribute>(false);
			if (customAttribute != null)
			{
				string name = customAttribute.GetName();
				if (!string.IsNullOrEmpty(name))
				{
					return name;
				}
			}
			return field.Name;
		}
	}
}
