using System;
using System.Collections.Generic;
using System.Reflection;
using System.Spatial;

namespace System.Data.Services.Client
{
	/// <summary>Utility functions for processing Expression trees</summary>
	// Token: 0x020000DB RID: 219
	internal static class TypeSystem
	{
		/// <summary>
		/// Initializes method map
		/// </summary>
		// Token: 0x06000711 RID: 1809 RVA: 0x0001CF80 File Offset: 0x0001B180
		static TypeSystem()
		{
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("Contains", new Type[] { typeof(string) }), "substringof");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("EndsWith", new Type[] { typeof(string) }), "endswith");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("StartsWith", new Type[] { typeof(string) }), "startswith");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("IndexOf", new Type[] { typeof(string) }), "indexof");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("Replace", new Type[]
			{
				typeof(string),
				typeof(string)
			}), "replace");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("Substring", new Type[] { typeof(int) }), "substring");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("Substring", new Type[]
			{
				typeof(int),
				typeof(int)
			}), "substring");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("ToLower", PlatformHelper.EmptyTypes), "tolower");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("ToUpper", PlatformHelper.EmptyTypes), "toupper");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("Trim", PlatformHelper.EmptyTypes), "trim");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetMethod("Concat", new Type[]
			{
				typeof(string),
				typeof(string)
			}), "concat");
			TypeSystem.expressionMethodMap.Add(typeof(string).GetProperty("Length", typeof(int)).GetGetMethod(), "length");
			TypeSystem.expressionMethodMap.Add(typeof(DateTime).GetProperty("Day", typeof(int)).GetGetMethod(), "day");
			TypeSystem.expressionMethodMap.Add(typeof(DateTime).GetProperty("Hour", typeof(int)).GetGetMethod(), "hour");
			TypeSystem.expressionMethodMap.Add(typeof(DateTime).GetProperty("Month", typeof(int)).GetGetMethod(), "month");
			TypeSystem.expressionMethodMap.Add(typeof(DateTime).GetProperty("Minute", typeof(int)).GetGetMethod(), "minute");
			TypeSystem.expressionMethodMap.Add(typeof(DateTime).GetProperty("Second", typeof(int)).GetGetMethod(), "second");
			TypeSystem.expressionMethodMap.Add(typeof(DateTime).GetProperty("Year", typeof(int)).GetGetMethod(), "year");
			TypeSystem.expressionMethodMap.Add(typeof(DateTimeOffset).GetProperty("Day", typeof(int)).GetGetMethod(), "day");
			TypeSystem.expressionMethodMap.Add(typeof(DateTimeOffset).GetProperty("Hour", typeof(int)).GetGetMethod(), "hour");
			TypeSystem.expressionMethodMap.Add(typeof(DateTimeOffset).GetProperty("Month", typeof(int)).GetGetMethod(), "month");
			TypeSystem.expressionMethodMap.Add(typeof(DateTimeOffset).GetProperty("Minute", typeof(int)).GetGetMethod(), "minute");
			TypeSystem.expressionMethodMap.Add(typeof(DateTimeOffset).GetProperty("Second", typeof(int)).GetGetMethod(), "second");
			TypeSystem.expressionMethodMap.Add(typeof(DateTimeOffset).GetProperty("Year", typeof(int)).GetGetMethod(), "year");
			TypeSystem.expressionMethodMap.Add(typeof(TimeSpan).GetProperty("Hours", typeof(int)).GetGetMethod(), "hour");
			TypeSystem.expressionMethodMap.Add(typeof(TimeSpan).GetProperty("Minutes", typeof(int)).GetGetMethod(), "minute");
			TypeSystem.expressionMethodMap.Add(typeof(TimeSpan).GetProperty("Seconds", typeof(int)).GetGetMethod(), "second");
			TypeSystem.expressionMethodMap.Add(typeof(Math).GetMethod("Round", new Type[] { typeof(double) }), "round");
			TypeSystem.expressionMethodMap.Add(typeof(Math).GetMethod("Round", new Type[] { typeof(decimal) }), "round");
			TypeSystem.expressionMethodMap.Add(typeof(Math).GetMethod("Floor", new Type[] { typeof(double) }), "floor");
			MethodInfo methodInfo = null;
			if (typeof(Math).TryGetMethod("Floor", new Type[] { typeof(decimal) }, out methodInfo))
			{
				TypeSystem.expressionMethodMap.Add(methodInfo, "floor");
			}
			TypeSystem.expressionMethodMap.Add(typeof(Math).GetMethod("Ceiling", new Type[] { typeof(double) }), "ceiling");
			if (typeof(Math).TryGetMethod("Ceiling", new Type[] { typeof(decimal) }, out methodInfo))
			{
				TypeSystem.expressionMethodMap.Add(methodInfo, "ceiling");
			}
			TypeSystem.expressionMethodMap.Add(typeof(GeographyOperationsExtensions).GetMethod("Distance", new Type[]
			{
				typeof(GeographyPoint),
				typeof(GeographyPoint)
			}, true, true), "geo.distance");
			TypeSystem.expressionMethodMap.Add(typeof(GeometryOperationsExtensions).GetMethod("Distance", new Type[]
			{
				typeof(GeometryPoint),
				typeof(GeometryPoint)
			}, true, true), "geo.distance");
			TypeSystem.expressionVBMethodMap = new Dictionary<string, string>(StringComparer.Ordinal);
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.Strings.Trim", "trim");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.Strings.Len", "length");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.Strings.Mid", "substring");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.Strings.UCase", "toupper");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.Strings.LCase", "tolower");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.DateAndTime.Year", "year");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.DateAndTime.Month", "month");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.DateAndTime.Day", "day");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.DateAndTime.Hour", "hour");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.DateAndTime.Minute", "minute");
			TypeSystem.expressionVBMethodMap.Add("Microsoft.VisualBasic.DateAndTime.Second", "second");
			TypeSystem.propertiesAsMethodsMap = new Dictionary<PropertyInfo, MethodInfo>(EqualityComparer<PropertyInfo>.Default);
			TypeSystem.propertiesAsMethodsMap.Add(typeof(string).GetProperty("Length", typeof(int)), typeof(string).GetProperty("Length", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTime).GetProperty("Day", typeof(int)), typeof(DateTime).GetProperty("Day", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTime).GetProperty("Hour", typeof(int)), typeof(DateTime).GetProperty("Hour", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTime).GetProperty("Minute", typeof(int)), typeof(DateTime).GetProperty("Minute", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTime).GetProperty("Second", typeof(int)), typeof(DateTime).GetProperty("Second", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTime).GetProperty("Month", typeof(int)), typeof(DateTime).GetProperty("Month", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTime).GetProperty("Year", typeof(int)), typeof(DateTime).GetProperty("Year", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTimeOffset).GetProperty("Day", typeof(int)), typeof(DateTimeOffset).GetProperty("Day", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTimeOffset).GetProperty("Hour", typeof(int)), typeof(DateTimeOffset).GetProperty("Hour", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTimeOffset).GetProperty("Minute", typeof(int)), typeof(DateTimeOffset).GetProperty("Minute", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTimeOffset).GetProperty("Second", typeof(int)), typeof(DateTimeOffset).GetProperty("Second", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTimeOffset).GetProperty("Month", typeof(int)), typeof(DateTimeOffset).GetProperty("Month", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(DateTimeOffset).GetProperty("Year", typeof(int)), typeof(DateTimeOffset).GetProperty("Year", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(TimeSpan).GetProperty("Hours", typeof(int)), typeof(TimeSpan).GetProperty("Hours", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(TimeSpan).GetProperty("Minutes", typeof(int)), typeof(TimeSpan).GetProperty("Minutes", typeof(int)).GetGetMethod());
			TypeSystem.propertiesAsMethodsMap.Add(typeof(TimeSpan).GetProperty("Seconds", typeof(int)), typeof(TimeSpan).GetProperty("Seconds", typeof(int)).GetGetMethod());
		}

		/// <summary>
		/// Sees if method has URI equivalent
		/// </summary>
		/// <param name="mi">The method info</param>
		/// <param name="methodName">uri method name</param>
		/// <returns>true/ false</returns>
		// Token: 0x06000712 RID: 1810 RVA: 0x0001DCEC File Offset: 0x0001BEEC
		internal static bool TryGetQueryOptionMethod(MethodInfo mi, out string methodName)
		{
			return TypeSystem.expressionMethodMap.TryGetValue(mi, out methodName) || (TypeSystem.IsVisualBasicAssembly(mi.DeclaringType.GetAssembly()) && TypeSystem.expressionVBMethodMap.TryGetValue(mi.DeclaringType.FullName + "." + mi.Name, out methodName));
		}

		/// <summary>
		/// Sees if property can be represented as method for translation to URI
		/// </summary>
		/// <param name="pi">The property info</param>
		/// <param name="mi">get method for property</param>
		/// <returns>true/ false</returns>
		// Token: 0x06000713 RID: 1811 RVA: 0x0001DD43 File Offset: 0x0001BF43
		internal static bool TryGetPropertyAsMethod(PropertyInfo pi, out MethodInfo mi)
		{
			return TypeSystem.propertiesAsMethodsMap.TryGetValue(pi, out mi);
		}

		/// <summary>
		/// Gets the elementtype for a sequence
		/// </summary>
		/// <param name="seqType">The sequence type</param>
		/// <returns>The element type</returns>
		// Token: 0x06000714 RID: 1812 RVA: 0x0001DD54 File Offset: 0x0001BF54
		internal static Type GetElementType(Type seqType)
		{
			Type type = TypeSystem.FindIEnumerable(seqType);
			if (type == null)
			{
				return seqType;
			}
			return type.GetGenericArguments()[0];
		}

		/// <summary>
		/// Determines whether a property is private
		/// </summary>
		/// <param name="pi">The PropertyInfo structure for the property</param>
		/// <returns>true/ false if property is private</returns>
		// Token: 0x06000715 RID: 1813 RVA: 0x0001DD7C File Offset: 0x0001BF7C
		internal static bool IsPrivate(PropertyInfo pi)
		{
			MethodInfo methodInfo = pi.GetGetMethod() ?? pi.GetSetMethod();
			return !(methodInfo != null) || methodInfo.IsPrivate;
		}

		/// <summary>
		/// Finds type that implements IEnumerable so can get element type
		/// </summary>
		/// <param name="seqType">The Type to check</param>
		/// <returns>returns the type which implements IEnumerable</returns>
		// Token: 0x06000716 RID: 1814 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		internal static Type FindIEnumerable(Type seqType)
		{
			if (seqType == null || seqType == typeof(string) || seqType.IsPrimitive() || seqType.IsValueType() || Nullable.GetUnderlyingType(seqType) != null)
			{
				return null;
			}
			Type type;
			lock (TypeSystem.ienumerableElementTypeCache)
			{
				if (!TypeSystem.ienumerableElementTypeCache.TryGetValue(seqType, out type))
				{
					type = TypeSystem.FindIEnumerableForNonPrimitiveType(seqType);
					TypeSystem.ienumerableElementTypeCache.Add(seqType, type);
				}
			}
			return type;
		}

		/// <summary>Finds whether a non-primitive implements IEnumerable and returns element type if it does.</summary>
		/// <param name="seqType">Type to check.</param>
		/// <returns>Type of the element if the <paramref name="seqType" /> implements IEnumerable{T}. Otherwise null.</returns>
		// Token: 0x06000717 RID: 1815 RVA: 0x0001DE44 File Offset: 0x0001C044
		private static Type FindIEnumerableForNonPrimitiveType(Type seqType)
		{
			if (seqType.IsArray)
			{
				return typeof(IEnumerable<>).MakeGenericType(new Type[] { seqType.GetElementType() });
			}
			if (seqType.IsGenericType())
			{
				foreach (Type type in seqType.GetGenericArguments())
				{
					Type type2 = typeof(IEnumerable<>).MakeGenericType(new Type[] { type });
					if (type2.IsAssignableFrom(seqType))
					{
						return type2;
					}
				}
			}
			IEnumerable<Type> interfaces = seqType.GetInterfaces();
			if (interfaces != null)
			{
				foreach (Type type3 in interfaces)
				{
					Type type4 = TypeSystem.FindIEnumerable(type3);
					if (type4 != null)
					{
						return type4;
					}
				}
			}
			if (seqType.GetBaseType() != null && seqType.GetBaseType() != typeof(object))
			{
				return TypeSystem.FindIEnumerable(seqType.GetBaseType());
			}
			return null;
		}

		/// <summary>
		/// Checks if the given assembly is the VisualBasic assembly.
		/// </summary>
		/// <param name="assembly">assembly to check.</param>
		/// <returns>true if the assembly is Microsoft.VisualBasic, otherwise returns false.root
		/// </returns>
		// Token: 0x06000718 RID: 1816 RVA: 0x0001DF68 File Offset: 0x0001C168
		private static bool IsVisualBasicAssembly(Assembly assembly)
		{
			string fullName = assembly.FullName;
			return fullName.Contains("Microsoft.VisualBasic,") && assembly.FullName.Contains("PublicKeyToken=b03f5f7f11d50a3a");
		}

		/// <summary>Used for comparison with external assemblies for silverlight like Microsoft.VisualBasic.</summary>
		// Token: 0x04000445 RID: 1093
		private const string OfficialSilverLightPublicKeyToken = "31bf3856ad364e35";

		/// <summary>Used for comparison with external assemblies for desktop like Microsoft.VisualBasic.</summary>
		// Token: 0x04000446 RID: 1094
		private const string OfficialDesktopPublicKeyToken = "b03f5f7f11d50a3a";

		/// <summary> VB Assembly name</summary>
		// Token: 0x04000447 RID: 1095
		private const string VisualBasicAssemblyName = "Microsoft.VisualBasic,";

		/// <summary> VB Assembly public key token</summary>
		// Token: 0x04000448 RID: 1096
		private const string VisualBasicAssemblyPublicKeyToken = "PublicKeyToken=b03f5f7f11d50a3a";

		/// <summary> Method map for methods in URI query options</summary>
		// Token: 0x04000449 RID: 1097
		private static readonly Dictionary<MethodInfo, string> expressionMethodMap = new Dictionary<MethodInfo, string>(EqualityComparer<MethodInfo>.Default);

		/// <summary> VB Method map for methods in URI query options</summary>
		// Token: 0x0400044A RID: 1098
		private static readonly Dictionary<string, string> expressionVBMethodMap;

		/// <summary> Properties that should be represented as methods</summary>
		// Token: 0x0400044B RID: 1099
		private static readonly Dictionary<PropertyInfo, MethodInfo> propertiesAsMethodsMap;

		/// <summary>
		/// Cache used to store element type (TElement) for key Type if key Type implements IEnumerable{TElement} or 
		/// null if the key Type does not implement IEnumerable{T} e.g.:
		/// List{Entity} - Entity
		/// Entity       - null
		/// </summary>
		// Token: 0x0400044C RID: 1100
		private static readonly Dictionary<Type, Type> ienumerableElementTypeCache = new Dictionary<Type, Type>(EqualityComparer<Type>.Default);
	}
}
