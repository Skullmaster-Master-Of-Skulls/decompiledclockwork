using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Helper methods that provide a common API surface on all platforms.
	/// </summary>
	// Token: 0x02000139 RID: 313
	internal static class PlatformHelper
	{
		/// <summary>
		/// Replacement for Type.Assembly.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B38 RID: 2872 RVA: 0x0002CA5F File Offset: 0x0002AC5F
		internal static Assembly GetAssembly(this Type type)
		{
			return type.Assembly;
		}

		/// <summary>
		/// Replacement for Type.IsValueType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B39 RID: 2873 RVA: 0x0002CA67 File Offset: 0x0002AC67
		internal static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		/// <summary>
		/// Replacement for Type.IsGenericParameter.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B3A RID: 2874 RVA: 0x0002CA6F File Offset: 0x0002AC6F
		internal static bool IsGenericParameter(this Type type)
		{
			return type.IsGenericParameter;
		}

		/// <summary>
		/// Replacement for Type.IsAbstract.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B3B RID: 2875 RVA: 0x0002CA77 File Offset: 0x0002AC77
		internal static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		/// <summary>
		/// Replacement for Type.IsGenericType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B3C RID: 2876 RVA: 0x0002CA7F File Offset: 0x0002AC7F
		internal static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		/// <summary>
		/// Replacement for Type.IsGenericTypeDefinition.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B3D RID: 2877 RVA: 0x0002CA87 File Offset: 0x0002AC87
		internal static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		/// <summary>
		/// Replacement for Type.IsVisible.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B3E RID: 2878 RVA: 0x0002CA8F File Offset: 0x0002AC8F
		internal static bool IsVisible(this Type type)
		{
			return type.IsVisible;
		}

		/// <summary>
		/// Replacement for Type.IsInterface.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B3F RID: 2879 RVA: 0x0002CA97 File Offset: 0x0002AC97
		internal static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		/// <summary>
		/// Replacement for Type.IsClass.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B40 RID: 2880 RVA: 0x0002CA9F File Offset: 0x0002AC9F
		internal static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		/// <summary>
		/// Replacement for Type.IsEnum.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B41 RID: 2881 RVA: 0x0002CAA7 File Offset: 0x0002ACA7
		internal static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		/// <summary>
		/// Replacement for Type.BaseType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B42 RID: 2882 RVA: 0x0002CAAF File Offset: 0x0002ACAF
		internal static Type GetBaseType(this Type type)
		{
			return type.BaseType;
		}

		/// <summary>
		/// Replacement for Type.ContainsGenericParameters.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B43 RID: 2883 RVA: 0x0002CAB7 File Offset: 0x0002ACB7
		internal static bool ContainsGenericParameters(this Type type)
		{
			return type.ContainsGenericParameters;
		}

		/// <summary>
		/// Replacement for Array.AsReadOnly(T[]).
		/// </summary>
		/// <typeparam name="T">Type of items in the array.</typeparam>
		/// <param name="array">Array to use to create the ReadOnlyCollection.</param>
		/// <returns>ReadOnlyCollection containing the specified array items.</returns>
		// Token: 0x06000B44 RID: 2884 RVA: 0x0002CABF File Offset: 0x0002ACBF
		internal static ReadOnlyCollection<T> AsReadOnly<T>(this T[] array)
		{
			return Array.AsReadOnly<T>(array);
		}

		/// <summary>
		/// Converts a string to a DateTime.
		/// </summary>
		/// <param name="text">String to be converted.</param>
		/// <returns>See documentation for method being accessed in the body of the method.</returns>
		// Token: 0x06000B45 RID: 2885 RVA: 0x0002CAC7 File Offset: 0x0002ACC7
		internal static DateTime ConvertStringToDateTime(string text)
		{
			text = PlatformHelper.AddSecondsPaddingIfMissing(text);
			return XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
		}

		/// <summary>
		/// Converts a string to a DateTimeOffset.
		/// </summary>
		/// <param name="text">String to be converted.</param>
		/// <returns>See documentation for method being accessed in the body of the method.</returns>
		// Token: 0x06000B46 RID: 2886 RVA: 0x0002CAD8 File Offset: 0x0002ACD8
		internal static DateTimeOffset ConvertStringToDateTimeOffset(string text)
		{
			text = PlatformHelper.AddSecondsPaddingIfMissing(text);
			return XmlConvert.ToDateTimeOffset(text);
		}

		/// <summary>
		/// Adds the seconds padding as zeros to the date time string if seconds part is missing.
		/// </summary>
		/// <param name="text">String that needs seconds padding</param>
		/// <returns>DateTime string after adding seconds padding</returns>
		// Token: 0x06000B47 RID: 2887 RVA: 0x0002CAE8 File Offset: 0x0002ACE8
		internal static string AddSecondsPaddingIfMissing(string text)
		{
			int num = text.IndexOf("T", StringComparison.Ordinal);
			int num2 = num + 6;
			if (num > 0 && (text.Length <= num2 || text[num2] != ':'))
			{
				text = text.Insert(num2, ":00");
			}
			return text;
		}

		/// <summary>
		/// Converts the DateTime to a string, internal method.
		/// </summary>
		/// <param name="dateTime">DateTime to convert to String.</param>
		/// <returns>Converted String.</returns>
		// Token: 0x06000B48 RID: 2888 RVA: 0x0002CB30 File Offset: 0x0002AD30
		internal static string ConvertDateTimeToStringInternal(DateTime dateTime)
		{
			if (dateTime.Kind == DateTimeKind.Unspecified)
			{
				DateTimeOffset dateTimeOffset = new DateTimeOffset(dateTime, TimeSpan.Zero);
				string text = XmlConvert.ToString(dateTimeOffset);
				return text.TrimEnd(new char[] { 'Z' });
			}
			return XmlConvert.ToString(dateTime);
		}

		/// <summary>
		/// Converts a DateTime to a string.
		/// </summary>
		/// <param name="dateTime">DateTime to be converted.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000B49 RID: 2889 RVA: 0x0002CB79 File Offset: 0x0002AD79
		internal static string ConvertDateTimeToString(DateTime dateTime)
		{
			return XmlConvert.ToString(dateTime, XmlDateTimeSerializationMode.RoundtripKind);
		}

		/// <summary>
		/// Gets the specified type.
		/// </summary>
		/// <param name="typeName">Name of the type to get.</param>
		/// <exception cref="T:System.TypeLoadException">Throws if the type could not be found.</exception>
		/// <returns>Type instance that represents the specified type name.</returns>
		// Token: 0x06000B4A RID: 2890 RVA: 0x0002CB82 File Offset: 0x0002AD82
		internal static Type GetTypeOrThrow(string typeName)
		{
			return Type.GetType(typeName, true);
		}

		/// <summary>
		/// Gets the TypeCode for the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>TypeCode representing the specified type.</returns>
		// Token: 0x06000B4B RID: 2891 RVA: 0x0002CB8B File Offset: 0x0002AD8B
		internal static TypeCode GetTypeCode(Type type)
		{
			return Type.GetTypeCode(type);
		}

		/// <summary>
		/// Gets the Unicode Category of the specified character.
		/// </summary>
		/// <param name="c">Character to get category of.</param>
		/// <returns>Category of the character.</returns>
		// Token: 0x06000B4C RID: 2892 RVA: 0x0002CB93 File Offset: 0x0002AD93
		internal static UnicodeCategory GetUnicodeCategory(char c)
		{
			return char.GetUnicodeCategory(c);
		}

		/// <summary>
		/// Replacement for usage of MemberInfo.MemberType property.
		/// </summary>
		/// <param name="member">MemberInfo on which to access this method.</param>
		/// <returns>True if the specified member is a property, otherwise false.</returns>
		// Token: 0x06000B4D RID: 2893 RVA: 0x0002CB9B File Offset: 0x0002AD9B
		internal static bool IsProperty(MemberInfo member)
		{
			return member.MemberType == MemberTypes.Property;
		}

		/// <summary>
		/// Replacement for usage of Type.IsPrimitive property.
		/// </summary>
		/// <param name="type">Type on which to access this method.</param>
		/// <returns>True if the specified type is primitive, otherwise false.</returns>
		// Token: 0x06000B4E RID: 2894 RVA: 0x0002CBA7 File Offset: 0x0002ADA7
		internal static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		/// <summary>
		/// Replacement for usage of Type.IsSealed property.
		/// </summary>
		/// <param name="type">Type on which to access this method.</param>
		/// <returns>True if the specified type is sealed, otherwise false.</returns>
		// Token: 0x06000B4F RID: 2895 RVA: 0x0002CBAF File Offset: 0x0002ADAF
		internal static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		/// <summary>
		/// Replacement for usage of MemberInfo.MemberType property.
		/// </summary>
		/// <param name="member">MemberInfo on which to access this method.</param>
		/// <returns>True if the specified member is a method, otherwise false.</returns>
		// Token: 0x06000B50 RID: 2896 RVA: 0x0002CBB7 File Offset: 0x0002ADB7
		internal static bool IsMethod(MemberInfo member)
		{
			return member.MemberType == MemberTypes.Method;
		}

		/// <summary>
		/// Compares two methodInfos and returns true if they represent the same method.
		/// Need this for Windows Phone as the method Infos of the same method are not always instance equivalent.
		/// </summary>
		/// <param name="member1">MemberInfo to compare.</param>
		/// <param name="member2">MemberInfo to compare.</param>
		/// <returns>True if the specified member is a method, otherwise false.</returns>
		// Token: 0x06000B51 RID: 2897 RVA: 0x0002CBC2 File Offset: 0x0002ADC2
		internal static bool AreMembersEqual(MemberInfo member1, MemberInfo member2)
		{
			return member1.MetadataToken == member2.MetadataToken;
		}

		/// <summary>
		/// Gets public properties for the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <param name="instanceOnly">True if method should return only instance properties, false if it should return both instance and static properties.</param>
		/// <returns>Enumerable of public properties for the type.</returns>
		// Token: 0x06000B52 RID: 2898 RVA: 0x0002CBD2 File Offset: 0x0002ADD2
		internal static IEnumerable<PropertyInfo> GetPublicProperties(this Type type, bool instanceOnly)
		{
			return type.GetPublicProperties(instanceOnly, false);
		}

		/// <summary>
		/// Gets public properties for the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <param name="instanceOnly">True if method should return only instance properties, false if it should return both instance and static properties.</param>
		/// <param name="declaredOnly">True if method should return only properties that are declared on the type, false if it should return properties declared on the type as well as those inherited from any base types.</param>
		/// <returns>Enumerable of public properties for the type.</returns>
		// Token: 0x06000B53 RID: 2899 RVA: 0x0002CBDC File Offset: 0x0002ADDC
		internal static IEnumerable<PropertyInfo> GetPublicProperties(this Type type, bool instanceOnly, bool declaredOnly)
		{
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			if (!instanceOnly)
			{
				bindingFlags |= BindingFlags.Static;
			}
			if (declaredOnly)
			{
				bindingFlags |= BindingFlags.DeclaredOnly;
			}
			return type.GetProperties(bindingFlags);
		}

		/// <summary>
		/// Gets instance constructors for the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <param name="isPublic">True if method should return only public constructors, false if it should return only non-public constructors.</param>
		/// <returns>Enumerable of instance constructors for the specified type.</returns>
		// Token: 0x06000B54 RID: 2900 RVA: 0x0002CC04 File Offset: 0x0002AE04
		internal static IEnumerable<ConstructorInfo> GetInstanceConstructors(this Type type, bool isPublic)
		{
			BindingFlags bindingFlags = BindingFlags.Instance;
			bindingFlags |= (isPublic ? BindingFlags.Public : BindingFlags.NonPublic);
			return type.GetConstructors(bindingFlags);
		}

		/// <summary>
		/// Gets a instance constructor for the type that takes the specified argument types.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <param name="isPublic">True if method should search only public constructors, false if it should search only non-public constructors.</param>
		/// <param name="argTypes">Array of argument types for the constructor.</param>
		/// <returns>ConstructorInfo for the constructor with the specified characteristics if found, otherwise null.</returns>
		// Token: 0x06000B55 RID: 2901 RVA: 0x0002CC28 File Offset: 0x0002AE28
		internal static ConstructorInfo GetInstanceConstructor(this Type type, bool isPublic, Type[] argTypes)
		{
			BindingFlags bindingFlags = BindingFlags.Instance;
			bindingFlags |= (isPublic ? BindingFlags.Public : BindingFlags.NonPublic);
			return type.GetConstructor(bindingFlags, null, argTypes, null);
		}

		/// <summary>
		/// Tries to the get method from the type, returns null if not found.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <param name="name">The name.</param>
		/// <param name="parameterTypes">The parameter types.</param>
		/// <returns>Returns True if found.</returns>
		// Token: 0x06000B56 RID: 2902 RVA: 0x0002CC50 File Offset: 0x0002AE50
		internal static bool TryGetMethod(this Type type, string name, Type[] parameterTypes, out MethodInfo foundMethod)
		{
			foundMethod = null;
			bool flag;
			try
			{
				foundMethod = type.GetMethod(name, parameterTypes);
				flag = foundMethod != null;
			}
			catch (ArgumentNullException)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Gets a method on the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <param name="name">Name of the method on the type.</param>
		/// <param name="isPublic">True if method should search only public methods, false if it should search only non-public methods.</param>
		/// <param name="isStatic">True if method should search only static methods, false if it should search only instance methods.</param>
		/// <returns>MethodInfo for the method with the specified characteristics if found, otherwise null.</returns>
		// Token: 0x06000B57 RID: 2903 RVA: 0x0002CC8C File Offset: 0x0002AE8C
		internal static MethodInfo GetMethod(this Type type, string name, bool isPublic, bool isStatic)
		{
			BindingFlags bindingFlags = BindingFlags.Default;
			bindingFlags |= (isPublic ? BindingFlags.Public : BindingFlags.NonPublic);
			bindingFlags |= (isStatic ? BindingFlags.Static : BindingFlags.Instance);
			return type.GetMethod(name, bindingFlags);
		}

		/// <summary>
		/// Gets a method on the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <param name="name">Name of the method on the type.</param>
		/// <param name="types">Argument types for the method.</param>
		/// <param name="isPublic">True if method should search only public methods, false if it should search only non-public methods.</param>
		/// <param name="isStatic">True if method should search only static methods, false if it should search only instance methods.</param>
		/// <returns>MethodInfo for the method with the specified characteristics if found, otherwise null.</returns>
		// Token: 0x06000B58 RID: 2904 RVA: 0x0002CCBC File Offset: 0x0002AEBC
		internal static MethodInfo GetMethod(this Type type, string name, Type[] types, bool isPublic, bool isStatic)
		{
			BindingFlags bindingFlags = BindingFlags.Default;
			bindingFlags |= (isPublic ? BindingFlags.Public : BindingFlags.NonPublic);
			bindingFlags |= (isStatic ? BindingFlags.Static : BindingFlags.Instance);
			return type.GetMethod(name, bindingFlags, null, types, null);
		}

		/// <summary>
		/// Gets all public static methods for a type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>Enumerable of all public static methods for the specified type.</returns>
		// Token: 0x06000B59 RID: 2905 RVA: 0x0002CCED File Offset: 0x0002AEED
		internal static IEnumerable<MethodInfo> GetPublicStaticMethods(this Type type)
		{
			return type.GetMethods(BindingFlags.Static | BindingFlags.Public);
		}

		/// <summary>
		/// Replacement for Type.GetNestedTypes(BindingFlags.NonPublic)
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>All types nested in the current type</returns>
		// Token: 0x06000B5A RID: 2906 RVA: 0x0002CCF7 File Offset: 0x0002AEF7
		internal static IEnumerable<Type> GetNonPublicNestedTypes(this Type type)
		{
			return type.GetNestedTypes(BindingFlags.NonPublic);
		}

		/// <summary>
		/// Creates a Compiled Regex expression
		/// </summary>
		/// <param name="pattern">Pattern to match.</param>
		/// <param name="options">Options to use.</param>
		/// <returns>Regex expression to match supplied patter</returns>
		/// <remarks>Is marked as compiled option only in platforms otherwise RegexOption.None is used</remarks>
		// Token: 0x06000B5B RID: 2907 RVA: 0x0002CD01 File Offset: 0x0002AF01
		public static Regex CreateCompiled(string pattern, RegexOptions options)
		{
			options |= RegexOptions.Compiled;
			return new Regex(pattern, options);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0002CD0F File Offset: 0x0002AF0F
		public static string[] GetSegments(this Uri uri)
		{
			return uri.Segments;
		}

		/// <summary>
		/// Use this instead of Type.EmptyTypes.
		/// </summary>
		// Token: 0x04000611 RID: 1553
		internal static readonly Type[] EmptyTypes = new Type[0];

		/// <summary>
		/// Use this instead of Uri.UriSchemeHttp.
		/// </summary>
		// Token: 0x04000612 RID: 1554
		internal static readonly string UriSchemeHttp = Uri.UriSchemeHttp;

		/// <summary>
		/// Use this instead of Uri.UriSchemeHttps.
		/// </summary>
		// Token: 0x04000613 RID: 1555
		internal static readonly string UriSchemeHttps = Uri.UriSchemeHttps;
	}
}
