using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility
{
	/// <summary>
	/// Provides extension methods to the <see cref="T:System.Type" /> class due to the introduction 
	/// of <see cref="T:System.Reflection.TypeInfo" /> class in the .NET for Windows Store apps.
	/// </summary>
	// Token: 0x02000007 RID: 7
	public static class TypeReflectionExtensions
	{
		/// <summary>
		/// Returns the constructor in <paramref name="type" /> that matches the specified constructor parameter types.
		/// </summary>
		/// <param name="type">The type to inspect</param>
		/// <param name="constructorParameters">The constructor parameter types.</param>
		/// <returns>The constructor that matches the specified parameter types.</returns>
		// Token: 0x0600000C RID: 12 RVA: 0x0000237C File Offset: 0x0000057C
		public static ConstructorInfo GetConstructor(this Type type, params Type[] constructorParameters)
		{
			return type.GetTypeInfo().DeclaredConstructors.Single<ConstructorInfo>((ConstructorInfo c) => !c.IsStatic && TypeReflectionExtensions.ParametersMatch(c.GetParameters(), constructorParameters));
		}

		/// <summary>
		/// Returns the non-static declared methods of a type or its base types.
		/// </summary>
		/// <param name="type">The type to inspect</param>
		/// <returns>An enumerable of the <see cref="T:System.Reflection.MethodInfo" /> objects.</returns>
		// Token: 0x0600000D RID: 13 RVA: 0x000023C8 File Offset: 0x000005C8
		public static IEnumerable<MethodInfo> GetMethodsHierarchical(this Type type)
		{
			if (type == null)
			{
				return Enumerable.Empty<MethodInfo>();
			}
			if (type.Equals(typeof(object)))
			{
				return type.GetTypeInfo().DeclaredMethods.Where<MethodInfo>((MethodInfo m) => !m.IsStatic);
			}
			return type.GetTypeInfo().DeclaredMethods.Where<MethodInfo>((MethodInfo m) => !m.IsStatic).Concat<MethodInfo>(type.GetTypeInfo().BaseType.GetMethodsHierarchical());
		}

		/// <summary>
		/// Returns the non-static method of a type or its based type.
		/// </summary>
		/// <param name="type">The type to inspect</param>
		/// <param name="methodName">The name of the method to seek.</param>
		/// <param name="closedParameters">The (closed) parameter type signature of the method.</param>
		/// <returns>The discovered <see cref="T:System.Reflection.MethodInfo" /></returns>
		// Token: 0x0600000E RID: 14 RVA: 0x00002490 File Offset: 0x00000690
		public static MethodInfo GetMethodHierarchical(this Type type, string methodName, Type[] closedParameters)
		{
			return type.GetMethodsHierarchical().Single<MethodInfo>((MethodInfo m) => m.Name.Equals(methodName) && TypeReflectionExtensions.ParametersMatch(m.GetParameters(), closedParameters));
		}

		/// <summary>
		/// Returns the declared properties of a type or its base types.
		/// </summary>
		/// <param name="type">The type to inspect</param>
		/// <returns>An enumerable of the <see cref="T:System.Reflection.PropertyInfo" /> objects.</returns>
		// Token: 0x0600000F RID: 15 RVA: 0x000024C8 File Offset: 0x000006C8
		public static IEnumerable<PropertyInfo> GetPropertiesHierarchical(this Type type)
		{
			if (type == null)
			{
				return Enumerable.Empty<PropertyInfo>();
			}
			if (type.Equals(typeof(object)))
			{
				return type.GetTypeInfo().DeclaredProperties;
			}
			return type.GetTypeInfo().DeclaredProperties.Concat<PropertyInfo>(type.GetTypeInfo().BaseType.GetPropertiesHierarchical());
		}

		/// <summary>
		/// Determines if the types in a parameter set ordinally matches the set of supplied types.
		/// </summary>
		/// <param name="parameters"></param>
		/// <param name="closedConstructorParameterTypes"></param>
		/// <returns></returns>
		// Token: 0x06000010 RID: 16 RVA: 0x0000251C File Offset: 0x0000071C
		public static bool ParametersMatch(ParameterInfo[] parameters, Type[] closedConstructorParameterTypes)
		{
			Guard.ArgumentNotNull(parameters, "parameters");
			Guard.ArgumentNotNull(closedConstructorParameterTypes, "closedConstructorParameterTypes");
			if (parameters.Length != closedConstructorParameterTypes.Length)
			{
				return false;
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				if (!parameters[i].ParameterType.Equals(closedConstructorParameterTypes[i]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
