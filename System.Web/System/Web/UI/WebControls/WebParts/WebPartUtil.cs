using System;
using System.Reflection;
using System.Web.Compilation;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B1 RID: 1457
	internal static class WebPartUtil
	{
		// Token: 0x060049B2 RID: 18866 RVA: 0x000F4B45 File Offset: 0x000F2D45
		internal static object CreateObjectFromType(Type type)
		{
			return HttpRuntime.FastCreatePublicInstance(type);
		}

		// Token: 0x060049B3 RID: 18867 RVA: 0x000F4B4D File Offset: 0x000F2D4D
		internal static Type DeserializeType(string typeName, bool throwOnError)
		{
			return BuildManager.GetType(typeName, throwOnError);
		}

		// Token: 0x060049B4 RID: 18868 RVA: 0x000F4B58 File Offset: 0x000F2D58
		internal static Type[] GetTypesForConstructor(ConstructorInfo constructor)
		{
			ParameterInfo[] parameters = constructor.GetParameters();
			Type[] array = new Type[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].ParameterType;
			}
			return array;
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x000F4B90 File Offset: 0x000F2D90
		internal static bool IsConnectionPointTypeValid(Type connectionPointType, bool isConsumer)
		{
			if (connectionPointType == null)
			{
				return true;
			}
			if (!connectionPointType.IsPublic && !connectionPointType.IsNestedPublic)
			{
				return false;
			}
			Type type = (isConsumer ? typeof(ConsumerConnectionPoint) : typeof(ProviderConnectionPoint));
			if (!connectionPointType.IsSubclassOf(type))
			{
				return false;
			}
			Type[] array = (isConsumer ? ConsumerConnectionPoint.ConstructorTypes : ProviderConnectionPoint.ConstructorTypes);
			ConstructorInfo constructor = connectionPointType.GetConstructor(array);
			return !(constructor == null);
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x000F4C03 File Offset: 0x000F2E03
		internal static string SerializeType(Type type)
		{
			if (type.Assembly.GlobalAssemblyCache)
			{
				return type.AssemblyQualifiedName;
			}
			return type.FullName;
		}
	}
}
