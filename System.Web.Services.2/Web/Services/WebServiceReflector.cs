using System;
using System.Web.Services.Protocols;

namespace System.Web.Services
{
	// Token: 0x0200000D RID: 13
	internal class WebServiceReflector
	{
		// Token: 0x0600003E RID: 62 RVA: 0x000020FD File Offset: 0x000002FD
		private WebServiceReflector()
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002850 File Offset: 0x00000A50
		internal static WebServiceAttribute GetAttribute(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(WebServiceAttribute), false);
			if (customAttributes.Length == 0)
			{
				return new WebServiceAttribute();
			}
			return (WebServiceAttribute)customAttributes[0];
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002884 File Offset: 0x00000A84
		internal static WebServiceAttribute GetAttribute(LogicalMethodInfo[] methodInfos)
		{
			if (methodInfos.Length == 0)
			{
				return new WebServiceAttribute();
			}
			Type mostDerivedType = WebServiceReflector.GetMostDerivedType(methodInfos);
			return WebServiceReflector.GetAttribute(mostDerivedType);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000028A8 File Offset: 0x00000AA8
		internal static Type GetMostDerivedType(LogicalMethodInfo[] methodInfos)
		{
			if (methodInfos.Length == 0)
			{
				return null;
			}
			Type type = methodInfos[0].DeclaringType;
			for (int i = 1; i < methodInfos.Length; i++)
			{
				Type declaringType = methodInfos[i].DeclaringType;
				if (declaringType.IsSubclassOf(type))
				{
					type = declaringType;
				}
			}
			return type;
		}
	}
}
