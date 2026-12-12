using System;
using System.ComponentModel;
using System.Reflection;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002F3 RID: 755
	internal sealed class PropertyMapper
	{
		// Token: 0x06002300 RID: 8960 RVA: 0x000030B5 File Offset: 0x000012B5
		private PropertyMapper()
		{
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x00071DF0 File Offset: 0x0006FFF0
		internal static MemberInfo GetMemberInfo(Type ctrlType, string name, out string nameForCodeGen)
		{
			Type type = ctrlType;
			PropertyInfo propertyInfo = null;
			FieldInfo fieldInfo = null;
			string text = PropertyMapper.MapNameToPropertyName(name);
			nameForCodeGen = null;
			int i = 0;
			while (i < text.Length)
			{
				int num = text.IndexOf('.', i);
				string text2;
				if (num < 0)
				{
					text2 = text.Substring(i);
					i = text.Length;
				}
				else
				{
					text2 = text.Substring(i, num - i);
					i = num + 1;
				}
				BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
				try
				{
					propertyInfo = TargetFrameworkUtil.GetProperty(type, text2, bindingFlags, null, null, false);
				}
				catch (AmbiguousMatchException)
				{
					bindingFlags |= BindingFlags.DeclaredOnly;
					propertyInfo = TargetFrameworkUtil.GetProperty(type, text2, bindingFlags, null, null, false);
				}
				if (propertyInfo == null)
				{
					fieldInfo = TargetFrameworkUtil.GetField(type, text2, bindingFlags);
					if (fieldInfo == null)
					{
						nameForCodeGen = null;
						break;
					}
				}
				text2 = null;
				if (propertyInfo != null)
				{
					type = propertyInfo.PropertyType;
					text2 = propertyInfo.Name;
				}
				else
				{
					type = fieldInfo.FieldType;
					text2 = fieldInfo.Name;
				}
				if (!PropertyMapper.IsTypeCLSCompliant(type))
				{
					throw new HttpException(SR.GetString("Property_Not_ClsCompliant", new object[] { name, ctrlType.FullName, type.FullName }));
				}
				if (text2 != null)
				{
					if (nameForCodeGen == null)
					{
						nameForCodeGen = text2;
					}
					else
					{
						nameForCodeGen = nameForCodeGen + "." + text2;
					}
				}
			}
			if (propertyInfo != null)
			{
				return propertyInfo;
			}
			return fieldInfo;
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x00071F48 File Offset: 0x00070148
		private static bool IsTypeCLSCompliant(Type type)
		{
			return !(type == typeof(sbyte)) && !(type == typeof(TypedReference)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(UIntPtr));
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x00071FC4 File Offset: 0x000701C4
		internal static string MapNameToPropertyName(string attrName)
		{
			return attrName.Replace('-', '.');
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x00071FD0 File Offset: 0x000701D0
		internal static object LocatePropertyObject(object obj, string mappedName, out string propertyName, bool inDesigner)
		{
			object obj2 = obj;
			Type type = obj.GetType();
			propertyName = null;
			int i = 0;
			while (i < mappedName.Length)
			{
				int num = mappedName.IndexOf('.', i);
				if (num < 0)
				{
					break;
				}
				propertyName = mappedName.Substring(i, num - i);
				i = num + 1;
				obj2 = FastPropertyAccessor.GetProperty(obj2, propertyName, inDesigner);
				if (obj2 == null)
				{
					return null;
				}
			}
			if (i > 0)
			{
				propertyName = mappedName.Substring(i);
			}
			else
			{
				propertyName = mappedName;
			}
			return obj2;
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x00072038 File Offset: 0x00070238
		internal static PropertyDescriptor GetMappedPropertyDescriptor(object obj, string mappedName, out object childObject, out string propertyName, bool inDesigner)
		{
			childObject = PropertyMapper.LocatePropertyObject(obj, mappedName, out propertyName, inDesigner);
			if (childObject == null)
			{
				return null;
			}
			PropertyDescriptorCollection properties = TargetFrameworkUtil.GetProperties(childObject);
			return properties[propertyName];
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x00072068 File Offset: 0x00070268
		internal static void SetMappedPropertyValue(object obj, string mappedName, object value, bool inDesigner)
		{
			string text;
			object obj2 = PropertyMapper.LocatePropertyObject(obj, mappedName, out text, inDesigner);
			if (obj2 == null)
			{
				return;
			}
			FastPropertyAccessor.SetProperty(obj2, text, value, inDesigner);
		}

		// Token: 0x04001C94 RID: 7316
		private const char PERSIST_CHAR = '-';

		// Token: 0x04001C95 RID: 7317
		private const char OM_CHAR = '.';

		// Token: 0x04001C96 RID: 7318
		private const string STR_OM_CHAR = ".";
	}
}
