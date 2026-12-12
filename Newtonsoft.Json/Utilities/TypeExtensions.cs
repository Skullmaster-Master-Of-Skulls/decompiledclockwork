using System;
using System.Collections.Generic;
using System.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000064 RID: 100
	internal static class TypeExtensions
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x00018FB8 File Offset: 0x000171B8
		public static MethodInfo Method(this Delegate d)
		{
			return d.Method;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00018FC0 File Offset: 0x000171C0
		public static MemberTypes MemberType(this MemberInfo memberInfo)
		{
			return memberInfo.MemberType;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00018FC8 File Offset: 0x000171C8
		public static bool ContainsGenericParameters(this Type type)
		{
			return type.ContainsGenericParameters;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00018FD0 File Offset: 0x000171D0
		public static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00018FD8 File Offset: 0x000171D8
		public static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00018FE0 File Offset: 0x000171E0
		public static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00018FE8 File Offset: 0x000171E8
		public static Type BaseType(this Type type)
		{
			return type.BaseType;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00018FF0 File Offset: 0x000171F0
		public static Assembly Assembly(this Type type)
		{
			return type.Assembly;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00018FF8 File Offset: 0x000171F8
		public static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00019000 File Offset: 0x00017200
		public static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00019008 File Offset: 0x00017208
		public static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00019010 File Offset: 0x00017210
		public static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00019018 File Offset: 0x00017218
		public static bool IsVisible(this Type type)
		{
			return type.IsVisible;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00019020 File Offset: 0x00017220
		public static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00019028 File Offset: 0x00017228
		public static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00019030 File Offset: 0x00017230
		public static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces, out Type match)
		{
			Type type2 = type;
			while (type2 != null)
			{
				if (string.Equals(type2.FullName, fullTypeName, StringComparison.Ordinal))
				{
					match = type2;
					return true;
				}
				type2 = type2.BaseType();
			}
			if (searchInterfaces)
			{
				Type[] interfaces = type.GetInterfaces();
				for (int i = 0; i < interfaces.Length; i++)
				{
					if (string.Equals(interfaces[i].Name, fullTypeName, StringComparison.Ordinal))
					{
						match = type;
						return true;
					}
				}
			}
			match = null;
			return false;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00019098 File Offset: 0x00017298
		public static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces)
		{
			Type type2;
			return type.AssignableToTypeName(fullTypeName, searchInterfaces, out type2);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000190B0 File Offset: 0x000172B0
		public static bool ImplementInterface(this Type type, Type interfaceType)
		{
			Type type2 = type;
			while (type2 != null)
			{
				foreach (Type type3 in ((IEnumerable<Type>)type2.GetInterfaces()))
				{
					if (type3 == interfaceType || (type3 != null && type3.ImplementInterface(interfaceType)))
					{
						return true;
					}
				}
				type2 = type2.BaseType();
			}
			return false;
		}
	}
}
