using System;
using System.Reflection;

namespace Dapper
{
	// Token: 0x02000047 RID: 71
	internal static class TypeExtensions
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x000119F4 File Offset: 0x0000FBF4
		public static string Name(this Type type)
		{
			return type.Name;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000119FC File Offset: 0x0000FBFC
		public static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00011A04 File Offset: 0x0000FC04
		public static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00011A0C File Offset: 0x0000FC0C
		public static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00011A14 File Offset: 0x0000FC14
		public static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public static TypeCode GetTypeCode(Type type)
		{
			return Type.GetTypeCode(type);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00011A24 File Offset: 0x0000FC24
		public static MethodInfo GetPublicInstanceMethod(this Type type, string name, Type[] types)
		{
			return type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public, null, types, null);
		}
	}
}
