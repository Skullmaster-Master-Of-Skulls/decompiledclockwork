using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Hangfire.Annotations;

namespace Hangfire.Common
{
	// Token: 0x020000EA RID: 234
	internal static class TypeExtensions
	{
		// Token: 0x0600064C RID: 1612 RVA: 0x00015B74 File Offset: 0x00013D74
		public static string ToGenericTypeString(this Type type)
		{
			if (!type.GetTypeInfo().IsGenericType)
			{
				return type.GetFullNameWithoutNamespace().ReplacePlusWithDotInNestedTypeName();
			}
			return type.GetGenericTypeDefinition().GetFullNameWithoutNamespace().ReplacePlusWithDotInNestedTypeName()
				.ReplaceGenericParametersInGenericTypeName(type);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00015BA8 File Offset: 0x00013DA8
		public static MethodInfo GetNonOpenMatchingMethod([NotNull] this Type type, [NotNull] string name, [CanBeNull] Type[] parameterTypes)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			parameterTypes = parameterTypes ?? new Type[0];
			List<MethodInfo> list = new List<MethodInfo>(type.GetRuntimeMethods());
			if (type.GetTypeInfo().IsInterface)
			{
				list.AddRange(type.GetTypeInfo().ImplementedInterfaces.SelectMany<Type, MethodInfo>((Type x) => x.GetRuntimeMethods()));
			}
			foreach (MethodInfo methodInfo in list)
			{
				if (methodInfo.GetNormalizedName().Equals(name, StringComparison.Ordinal))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == parameterTypes.Length)
					{
						bool flag = true;
						Type[] array = (methodInfo.ContainsGenericParameters ? new Type[methodInfo.GetGenericArguments().Length] : null);
						for (int i = 0; i < parameters.Length; i++)
						{
							TypeInfo typeInfo = parameters[i].ParameterType.GetTypeInfo();
							TypeInfo typeInfo2 = parameterTypes[i].GetTypeInfo();
							if (!TypeExtensions.TypesMatchRecursive(typeInfo, typeInfo2, array))
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							return (array != null) ? methodInfo.MakeGenericMethod(array) : methodInfo;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00015D40 File Offset: 0x00013F40
		public static Type[] GetAllGenericArguments(this TypeInfo type)
		{
			if (type.GenericTypeArguments.Length == 0)
			{
				return type.GenericTypeParameters;
			}
			return type.GenericTypeArguments;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00015D5C File Offset: 0x00013F5C
		private static bool TypesMatchRecursive(TypeInfo parameterType, TypeInfo actualType, IList<Type> genericArguments)
		{
			if (parameterType.IsGenericParameter)
			{
				int genericParameterPosition = parameterType.GenericParameterPosition;
				if (genericArguments[genericParameterPosition] != null && genericArguments[genericParameterPosition].GetTypeInfo() != actualType)
				{
					return false;
				}
				genericArguments[genericParameterPosition] = actualType.AsType();
				return true;
			}
			else
			{
				if (!parameterType.ContainsGenericParameters)
				{
					return parameterType == actualType;
				}
				if (parameterType.IsArray)
				{
					if (!actualType.IsArray)
					{
						return false;
					}
					Type elementType = parameterType.GetElementType();
					Type elementType2 = actualType.GetElementType();
					return TypeExtensions.TypesMatchRecursive(elementType.GetTypeInfo(), elementType2.GetTypeInfo(), genericArguments);
				}
				else
				{
					if (!actualType.IsGenericType || parameterType.GetGenericTypeDefinition() != actualType.GetGenericTypeDefinition())
					{
						return false;
					}
					for (int i = 0; i < parameterType.GenericTypeArguments.Length; i++)
					{
						Type type = parameterType.GenericTypeArguments[i];
						Type type2 = actualType.GenericTypeArguments[i];
						if (!TypeExtensions.TypesMatchRecursive(type.GetTypeInfo(), type2.GetTypeInfo(), genericArguments))
						{
							return false;
						}
					}
					return true;
				}
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00015E70 File Offset: 0x00014070
		private static string GetFullNameWithoutNamespace(this Type type)
		{
			if (type.IsGenericParameter)
			{
				return type.Name;
			}
			if (string.IsNullOrEmpty(type.Namespace))
			{
				return type.FullName;
			}
			return type.FullName.Substring(type.Namespace.Length + 1);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00015EC4 File Offset: 0x000140C4
		private static string ReplacePlusWithDotInNestedTypeName(this string typeName)
		{
			return typeName.Replace('+', '.');
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00015ED0 File Offset: 0x000140D0
		private static string ReplaceGenericParametersInGenericTypeName(this string typeName, Type type)
		{
			Type[] genericArguments = type.GetTypeInfo().GetAllGenericArguments();
			typeName = new Regex("`[1-9]\\d*").Replace(typeName, delegate(Match match)
			{
				int num = int.Parse(match.Value.Substring(1));
				string text = string.Join(",", genericArguments.Take<Type>(num).Select<Type, string>(new Func<Type, string>(TypeExtensions.ToGenericTypeString)));
				genericArguments = genericArguments.Skip<Type>(num).ToArray<Type>();
				return "<" + text + ">";
			});
			return typeName;
		}
	}
}
