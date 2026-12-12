using System;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200068C RID: 1676
	internal static class TypeHelpers
	{
		// Token: 0x0600510E RID: 20750 RVA: 0x001172C4 File Offset: 0x001154C4
		public static Type ExtractGenericInterface(Type queryType, Type interfaceType)
		{
			Func<Type, bool> func = (Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == interfaceType;
			if (!func(queryType))
			{
				return queryType.GetInterfaces().FirstOrDefault<Type>(func);
			}
			return queryType;
		}

		// Token: 0x0600510F RID: 20751 RVA: 0x00117304 File Offset: 0x00115504
		public static Type[] GetTypeArgumentsIfMatch(Type closedType, Type matchingOpenType)
		{
			if (!closedType.IsGenericType)
			{
				return null;
			}
			Type genericTypeDefinition = closedType.GetGenericTypeDefinition();
			if (!(matchingOpenType == genericTypeDefinition))
			{
				return null;
			}
			return closedType.GetGenericArguments();
		}

		// Token: 0x06005110 RID: 20752 RVA: 0x00117333 File Offset: 0x00115533
		public static bool IsCompatibleObject(Type type, object value)
		{
			return (value == null && TypeHelpers.TypeAllowsNullValue(type)) || type.IsInstanceOfType(value);
		}

		// Token: 0x06005111 RID: 20753 RVA: 0x00117349 File Offset: 0x00115549
		public static bool IsNullableValueType(Type type)
		{
			return Nullable.GetUnderlyingType(type) != null;
		}

		// Token: 0x06005112 RID: 20754 RVA: 0x00117357 File Offset: 0x00115557
		public static bool TypeAllowsNullValue(Type type)
		{
			return !type.IsValueType || TypeHelpers.IsNullableValueType(type);
		}
	}
}
