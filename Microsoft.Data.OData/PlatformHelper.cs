using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper methods that provide a common API surface on all platforms.
	/// </summary>
	// Token: 0x020002B2 RID: 690
	internal static class PlatformHelper
	{
		/// <summary>
		/// Replacement for Type.Assembly.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06001784 RID: 6020 RVA: 0x00054C9C File Offset: 0x00052E9C
		internal static Assembly GetAssembly(this Type type)
		{
			return type.Assembly;
		}

		/// <summary>
		/// Replacement for Type.IsValueType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06001785 RID: 6021 RVA: 0x00054CA4 File Offset: 0x00052EA4
		internal static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		/// <summary>
		/// Replacement for Type.IsGenericParameter.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06001786 RID: 6022 RVA: 0x00054CAC File Offset: 0x00052EAC
		internal static bool IsGenericParameter(this Type type)
		{
			return type.IsGenericParameter;
		}

		/// <summary>
		/// Replacement for Type.IsAbstract.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06001787 RID: 6023 RVA: 0x00054CB4 File Offset: 0x00052EB4
		internal static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		/// <summary>
		/// Replacement for Type.IsGenericType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06001788 RID: 6024 RVA: 0x00054CBC File Offset: 0x00052EBC
		internal static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		/// <summary>
		/// Replacement for Type.IsGenericTypeDefinition.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06001789 RID: 6025 RVA: 0x00054CC4 File Offset: 0x00052EC4
		internal static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		/// <summary>
		/// Replacement for Type.IsVisible.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600178A RID: 6026 RVA: 0x00054CCC File Offset: 0x00052ECC
		internal static bool IsVisible(this Type type)
		{
			return type.IsVisible;
		}

		/// <summary>
		/// Replacement for Type.IsInterface.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600178B RID: 6027 RVA: 0x00054CD4 File Offset: 0x00052ED4
		internal static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		/// <summary>
		/// Replacement for Type.IsClass.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600178C RID: 6028 RVA: 0x00054CDC File Offset: 0x00052EDC
		internal static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		/// <summary>
		/// Replacement for Type.IsEnum.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600178D RID: 6029 RVA: 0x00054CE4 File Offset: 0x00052EE4
		internal static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		/// <summary>
		/// Replacement for Type.BaseType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600178E RID: 6030 RVA: 0x00054CEC File Offset: 0x00052EEC
		internal static Type GetBaseType(this Type type)
		{
			return type.BaseType;
		}

		/// <summary>
		/// Replacement for Type.ContainsGenericParameters.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600178F RID: 6031 RVA: 0x00054CF4 File Offset: 0x00052EF4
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
		// Token: 0x06001790 RID: 6032 RVA: 0x00054CFC File Offset: 0x00052EFC
		internal static ReadOnlyCollection<T> AsReadOnly<T>(this T[] array)
		{
			return Array.AsReadOnly<T>(array);
		}

		/// <summary>
		/// Converts a string to a DateTime.
		/// </summary>
		/// <param name="text">String to be converted.</param>
		/// <returns>See documentation for method being accessed in the body of the method.</returns>
		// Token: 0x06001791 RID: 6033 RVA: 0x00054D04 File Offset: 0x00052F04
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
		// Token: 0x06001792 RID: 6034 RVA: 0x00054D15 File Offset: 0x00052F15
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
		// Token: 0x06001793 RID: 6035 RVA: 0x00054D28 File Offset: 0x00052F28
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
		// Token: 0x06001794 RID: 6036 RVA: 0x00054D70 File Offset: 0x00052F70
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
		// Token: 0x06001795 RID: 6037 RVA: 0x00054DB9 File Offset: 0x00052FB9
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
		// Token: 0x06001796 RID: 6038 RVA: 0x00054DC2 File Offset: 0x00052FC2
		internal static Type GetTypeOrThrow(string typeName)
		{
			return Type.GetType(typeName, true);
		}

		/// <summary>
		/// Gets the TypeCode for the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>TypeCode representing the specified type.</returns>
		// Token: 0x06001797 RID: 6039 RVA: 0x00054DCB File Offset: 0x00052FCB
		internal static TypeCode GetTypeCode(Type type)
		{
			return Type.GetTypeCode(type);
		}

		/// <summary>
		/// Gets the Unicode Category of the specified character.
		/// </summary>
		/// <param name="c">Character to get category of.</param>
		/// <returns>Category of the character.</returns>
		// Token: 0x06001798 RID: 6040 RVA: 0x00054DD3 File Offset: 0x00052FD3
		internal static UnicodeCategory GetUnicodeCategory(char c)
		{
			return char.GetUnicodeCategory(c);
		}

		/// <summary>
		/// Replacement for usage of MemberInfo.MemberType property.
		/// </summary>
		/// <param name="member">MemberInfo on which to access this method.</param>
		/// <returns>True if the specified member is a property, otherwise false.</returns>
		// Token: 0x06001799 RID: 6041 RVA: 0x00054DDB File Offset: 0x00052FDB
		internal static bool IsProperty(MemberInfo member)
		{
			return member.MemberType == MemberTypes.Property;
		}

		/// <summary>
		/// Replacement for usage of Type.IsPrimitive property.
		/// </summary>
		/// <param name="type">Type on which to access this method.</param>
		/// <returns>True if the specified type is primitive, otherwise false.</returns>
		// Token: 0x0600179A RID: 6042 RVA: 0x00054DE7 File Offset: 0x00052FE7
		internal static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		/// <summary>
		/// Replacement for usage of Type.IsSealed property.
		/// </summary>
		/// <param name="type">Type on which to access this method.</param>
		/// <returns>True if the specified type is sealed, otherwise false.</returns>
		// Token: 0x0600179B RID: 6043 RVA: 0x00054DEF File Offset: 0x00052FEF
		internal static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		/// <summary>
		/// Replacement for usage of MemberInfo.MemberType property.
		/// </summary>
		/// <param name="member">MemberInfo on which to access this method.</param>
		/// <returns>True if the specified member is a method, otherwise false.</returns>
		// Token: 0x0600179C RID: 6044 RVA: 0x00054DF7 File Offset: 0x00052FF7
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
		// Token: 0x0600179D RID: 6045 RVA: 0x00054E02 File Offset: 0x00053002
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
		// Token: 0x0600179E RID: 6046 RVA: 0x00054E12 File Offset: 0x00053012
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
		// Token: 0x0600179F RID: 6047 RVA: 0x00054E1C File Offset: 0x0005301C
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
		// Token: 0x060017A0 RID: 6048 RVA: 0x00054E44 File Offset: 0x00053044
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
		// Token: 0x060017A1 RID: 6049 RVA: 0x00054E68 File Offset: 0x00053068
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
		// Token: 0x060017A2 RID: 6050 RVA: 0x00054E90 File Offset: 0x00053090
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
		// Token: 0x060017A3 RID: 6051 RVA: 0x00054ECC File Offset: 0x000530CC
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
		// Token: 0x060017A4 RID: 6052 RVA: 0x00054EFC File Offset: 0x000530FC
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
		// Token: 0x060017A5 RID: 6053 RVA: 0x00054F2D File Offset: 0x0005312D
		internal static IEnumerable<MethodInfo> GetPublicStaticMethods(this Type type)
		{
			return type.GetMethods(BindingFlags.Static | BindingFlags.Public);
		}

		/// <summary>
		/// Replacement for Type.GetNestedTypes(BindingFlags.NonPublic)
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>All types nested in the current type</returns>
		// Token: 0x060017A6 RID: 6054 RVA: 0x00054F37 File Offset: 0x00053137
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
		// Token: 0x060017A7 RID: 6055 RVA: 0x00054F41 File Offset: 0x00053141
		public static Regex CreateCompiled(string pattern, RegexOptions options)
		{
			options |= RegexOptions.Compiled;
			return new Regex(pattern, options);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x00054F4F File Offset: 0x0005314F
		public static string[] GetSegments(this Uri uri)
		{
			return uri.Segments;
		}

		/// <summary>
		/// Use this instead of Type.EmptyTypes.
		/// </summary>
		// Token: 0x040009AF RID: 2479
		internal static readonly Type[] EmptyTypes = new Type[0];

		/// <summary>
		/// Use this instead of Uri.UriSchemeHttp.
		/// </summary>
		// Token: 0x040009B0 RID: 2480
		internal static readonly string UriSchemeHttp = Uri.UriSchemeHttp;

		/// <summary>
		/// Use this instead of Uri.UriSchemeHttps.
		/// </summary>
		// Token: 0x040009B1 RID: 2481
		internal static readonly string UriSchemeHttps = Uri.UriSchemeHttps;
	}
}
