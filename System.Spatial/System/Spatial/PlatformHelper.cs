using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;

namespace System.Spatial
{
	/// <summary>
	/// Helper methods that provide a common API surface on all platforms.
	/// </summary>
	// Token: 0x02000002 RID: 2
	internal static class PlatformHelper
	{
		/// <summary>
		/// Replacement for Type.Assembly.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		internal static Assembly GetAssembly(this Type type)
		{
			return type.Assembly;
		}

		/// <summary>
		/// Replacement for Type.IsValueType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
		internal static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		/// <summary>
		/// Replacement for Type.IsGenericParameter.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000003 RID: 3 RVA: 0x000020E0 File Offset: 0x000002E0
		internal static bool IsGenericParameter(this Type type)
		{
			return type.IsGenericParameter;
		}

		/// <summary>
		/// Replacement for Type.IsAbstract.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000004 RID: 4 RVA: 0x000020E8 File Offset: 0x000002E8
		internal static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		/// <summary>
		/// Replacement for Type.IsGenericType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000005 RID: 5 RVA: 0x000020F0 File Offset: 0x000002F0
		internal static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		/// <summary>
		/// Replacement for Type.IsGenericTypeDefinition.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000006 RID: 6 RVA: 0x000020F8 File Offset: 0x000002F8
		internal static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		/// <summary>
		/// Replacement for Type.IsVisible.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000007 RID: 7 RVA: 0x00002100 File Offset: 0x00000300
		internal static bool IsVisible(this Type type)
		{
			return type.IsVisible;
		}

		/// <summary>
		/// Replacement for Type.IsInterface.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000008 RID: 8 RVA: 0x00002108 File Offset: 0x00000308
		internal static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		/// <summary>
		/// Replacement for Type.IsClass.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x06000009 RID: 9 RVA: 0x00002110 File Offset: 0x00000310
		internal static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		/// <summary>
		/// Replacement for Type.IsEnum.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600000A RID: 10 RVA: 0x00002118 File Offset: 0x00000318
		internal static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		/// <summary>
		/// Replacement for Type.BaseType.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600000B RID: 11 RVA: 0x00002120 File Offset: 0x00000320
		internal static Type GetBaseType(this Type type)
		{
			return type.BaseType;
		}

		/// <summary>
		/// Replacement for Type.ContainsGenericParameters.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>See documentation for property being accessed in the body of the method.</returns>
		// Token: 0x0600000C RID: 12 RVA: 0x00002128 File Offset: 0x00000328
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
		// Token: 0x0600000D RID: 13 RVA: 0x00002130 File Offset: 0x00000330
		internal static ReadOnlyCollection<T> AsReadOnly<T>(this T[] array)
		{
			return Array.AsReadOnly<T>(array);
		}

		/// <summary>
		/// Converts a string to a DateTime.
		/// </summary>
		/// <param name="text">String to be converted.</param>
		/// <returns>See documentation for method being accessed in the body of the method.</returns>
		// Token: 0x0600000E RID: 14 RVA: 0x00002138 File Offset: 0x00000338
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
		// Token: 0x0600000F RID: 15 RVA: 0x00002149 File Offset: 0x00000349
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
		// Token: 0x06000010 RID: 16 RVA: 0x0000215C File Offset: 0x0000035C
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
		// Token: 0x06000011 RID: 17 RVA: 0x000021A4 File Offset: 0x000003A4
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
		// Token: 0x06000012 RID: 18 RVA: 0x000021ED File Offset: 0x000003ED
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
		// Token: 0x06000013 RID: 19 RVA: 0x000021F6 File Offset: 0x000003F6
		internal static Type GetTypeOrThrow(string typeName)
		{
			return Type.GetType(typeName, true);
		}

		/// <summary>
		/// Gets the TypeCode for the specified type.
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>TypeCode representing the specified type.</returns>
		// Token: 0x06000014 RID: 20 RVA: 0x000021FF File Offset: 0x000003FF
		internal static TypeCode GetTypeCode(Type type)
		{
			return Type.GetTypeCode(type);
		}

		/// <summary>
		/// Gets the Unicode Category of the specified character.
		/// </summary>
		/// <param name="c">Character to get category of.</param>
		/// <returns>Category of the character.</returns>
		// Token: 0x06000015 RID: 21 RVA: 0x00002207 File Offset: 0x00000407
		internal static UnicodeCategory GetUnicodeCategory(char c)
		{
			return char.GetUnicodeCategory(c);
		}

		/// <summary>
		/// Replacement for usage of MemberInfo.MemberType property.
		/// </summary>
		/// <param name="member">MemberInfo on which to access this method.</param>
		/// <returns>True if the specified member is a property, otherwise false.</returns>
		// Token: 0x06000016 RID: 22 RVA: 0x0000220F File Offset: 0x0000040F
		internal static bool IsProperty(MemberInfo member)
		{
			return member.MemberType == MemberTypes.Property;
		}

		/// <summary>
		/// Replacement for usage of Type.IsPrimitive property.
		/// </summary>
		/// <param name="type">Type on which to access this method.</param>
		/// <returns>True if the specified type is primitive, otherwise false.</returns>
		// Token: 0x06000017 RID: 23 RVA: 0x0000221B File Offset: 0x0000041B
		internal static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		/// <summary>
		/// Replacement for usage of Type.IsSealed property.
		/// </summary>
		/// <param name="type">Type on which to access this method.</param>
		/// <returns>True if the specified type is sealed, otherwise false.</returns>
		// Token: 0x06000018 RID: 24 RVA: 0x00002223 File Offset: 0x00000423
		internal static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		/// <summary>
		/// Replacement for usage of MemberInfo.MemberType property.
		/// </summary>
		/// <param name="member">MemberInfo on which to access this method.</param>
		/// <returns>True if the specified member is a method, otherwise false.</returns>
		// Token: 0x06000019 RID: 25 RVA: 0x0000222B File Offset: 0x0000042B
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
		// Token: 0x0600001A RID: 26 RVA: 0x00002236 File Offset: 0x00000436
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
		// Token: 0x0600001B RID: 27 RVA: 0x00002246 File Offset: 0x00000446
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
		// Token: 0x0600001C RID: 28 RVA: 0x00002250 File Offset: 0x00000450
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
		// Token: 0x0600001D RID: 29 RVA: 0x00002278 File Offset: 0x00000478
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
		// Token: 0x0600001E RID: 30 RVA: 0x0000229C File Offset: 0x0000049C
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
		// Token: 0x0600001F RID: 31 RVA: 0x000022C4 File Offset: 0x000004C4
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
		// Token: 0x06000020 RID: 32 RVA: 0x00002300 File Offset: 0x00000500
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
		// Token: 0x06000021 RID: 33 RVA: 0x00002330 File Offset: 0x00000530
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
		// Token: 0x06000022 RID: 34 RVA: 0x00002361 File Offset: 0x00000561
		internal static IEnumerable<MethodInfo> GetPublicStaticMethods(this Type type)
		{
			return type.GetMethods(BindingFlags.Static | BindingFlags.Public);
		}

		/// <summary>
		/// Replacement for Type.GetNestedTypes(BindingFlags.NonPublic)
		/// </summary>
		/// <param name="type">Type on which to call this helper method.</param>
		/// <returns>All types nested in the current type</returns>
		// Token: 0x06000023 RID: 35 RVA: 0x0000236B File Offset: 0x0000056B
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
		// Token: 0x06000024 RID: 36 RVA: 0x00002375 File Offset: 0x00000575
		public static Regex CreateCompiled(string pattern, RegexOptions options)
		{
			options |= RegexOptions.Compiled;
			return new Regex(pattern, options);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002383 File Offset: 0x00000583
		public static string[] GetSegments(this Uri uri)
		{
			return uri.Segments;
		}

		/// <summary>
		/// Use this instead of Type.EmptyTypes.
		/// </summary>
		// Token: 0x04000001 RID: 1
		internal static readonly Type[] EmptyTypes = new Type[0];

		/// <summary>
		/// Use this instead of Uri.UriSchemeHttp.
		/// </summary>
		// Token: 0x04000002 RID: 2
		internal static readonly string UriSchemeHttp = Uri.UriSchemeHttp;

		/// <summary>
		/// Use this instead of Uri.UriSchemeHttps.
		/// </summary>
		// Token: 0x04000003 RID: 3
		internal static readonly string UriSchemeHttps = Uri.UriSchemeHttps;
	}
}
