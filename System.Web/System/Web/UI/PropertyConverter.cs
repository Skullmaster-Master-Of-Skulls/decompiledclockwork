using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace System.Web.UI
{
	/// <summary>Contains helper functions to convert property values to and from strings.</summary>
	// Token: 0x020002F1 RID: 753
	public static class PropertyConverter
	{
		/// <summary>Converts the string representation to a value of the specified enumeration type. </summary>
		/// <param name="enumType">A <see cref="T:System.Type" /> that represents the enumeration type to create from the <paramref name="value" /> parameter.</param>
		/// <param name="value">The <see cref="T:System.String" /> that represents a value in the enumerator.</param>
		/// <returns>An enumeration of type <paramref name="enumType" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="enumType" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.- or -
		///         <paramref name="value" /> is either an empty string ("") or contains only white spaces.- or - 
		///         <paramref name="value" /> is a name, but not one of the named constants defined for the enumeration.</exception>
		// Token: 0x060022EE RID: 8942 RVA: 0x00071B54 File Offset: 0x0006FD54
		public static object EnumFromString(Type enumType, string value)
		{
			object obj;
			try
			{
				obj = Enum.Parse(enumType, value, true);
			}
			catch
			{
				obj = null;
			}
			return obj;
		}

		/// <summary>Converts the value of the specified enumeration type to its equivalent string representation.</summary>
		/// <param name="enumType">A <see cref="T:System.Type" /> that represents the enumeration type of <paramref name="enumValue" />. </param>
		/// <param name="enumValue">The value to convert. </param>
		/// <returns>The string representation of <paramref name="enumValue" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="enumType" /> or <paramref name="enumValue" /> parameter is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="enumType" /> parameter is not an <see cref="T:System.Enum" /> type.- or - The <paramref name="enumValue" /> parameter contains a value from an enumeration that differs in type from <paramref name="enumType" />.- or - The type of <paramref name="enumValue" /> is not an underlying type of <paramref name="enumType" />. </exception>
		// Token: 0x060022EF RID: 8943 RVA: 0x00071B84 File Offset: 0x0006FD84
		public static string EnumToString(Type enumType, object enumValue)
		{
			string text = Enum.Format(enumType, enumValue, "G");
			return text.Replace('_', '-');
		}

		/// <summary>Converts the string value to the specified object type.</summary>
		/// <param name="objType">The <see cref="T:System.Type" /> to create from <paramref name="value" />.</param>
		/// <param name="propertyInfo">The properties to use during conversion.</param>
		/// <param name="value">The <see cref="T:System.String" /> to convert into an object.</param>
		/// <returns>An object of type <paramref name="objType" />.</returns>
		/// <exception cref="T:System.Web.HttpException">An object of the type specified by <paramref name="objType" /> cannot be created from the <paramref name="value" /> parameter.</exception>
		// Token: 0x060022F0 RID: 8944 RVA: 0x00071BA8 File Offset: 0x0006FDA8
		public static object ObjectFromString(Type objType, MemberInfo propertyInfo, string value)
		{
			if (value == null)
			{
				return null;
			}
			if (objType.Equals(typeof(bool)) && value.Length == 0)
			{
				return null;
			}
			bool flag = true;
			object obj = null;
			try
			{
				if (objType.IsEnum)
				{
					flag = false;
					obj = PropertyConverter.EnumFromString(objType, value);
				}
				else if (objType.Equals(typeof(string)))
				{
					flag = false;
					obj = value;
				}
				else
				{
					PropertyDescriptor propertyDescriptor = null;
					if (propertyInfo != null)
					{
						propertyDescriptor = TypeDescriptor.GetProperties(propertyInfo.ReflectedType)[propertyInfo.Name];
					}
					if (propertyDescriptor != null)
					{
						TypeConverter converter = propertyDescriptor.Converter;
						if (converter != null && converter.CanConvertFrom(typeof(string)))
						{
							flag = false;
							obj = converter.ConvertFromInvariantString(value);
						}
					}
				}
			}
			catch
			{
			}
			if (flag)
			{
				MethodInfo methodInfo = objType.GetMethod("Parse", PropertyConverter.s_parseMethodTypesWithSOP);
				if (methodInfo != null)
				{
					object[] array = new object[]
					{
						value,
						CultureInfo.InvariantCulture
					};
					try
					{
						obj = Util.InvokeMethod(methodInfo, null, array);
						goto IL_011F;
					}
					catch
					{
						goto IL_011F;
					}
				}
				methodInfo = objType.GetMethod("Parse", PropertyConverter.s_parseMethodTypes);
				if (methodInfo != null)
				{
					object[] array2 = new object[] { value };
					try
					{
						obj = Util.InvokeMethod(methodInfo, null, array2);
					}
					catch
					{
					}
				}
			}
			IL_011F:
			if (obj == null)
			{
				throw new HttpException(SR.GetString("Type_not_creatable_from_string", new object[] { objType.FullName, value, propertyInfo.Name }));
			}
			return obj;
		}

		// Token: 0x04001C8C RID: 7308
		private static readonly Type[] s_parseMethodTypes = new Type[] { typeof(string) };

		// Token: 0x04001C8D RID: 7309
		private static readonly Type[] s_parseMethodTypesWithSOP = new Type[]
		{
			typeof(string),
			typeof(IServiceProvider)
		};
	}
}
