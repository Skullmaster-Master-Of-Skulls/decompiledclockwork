using System;
using System.Reflection;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200002E RID: 46
	internal class MemberInfoHelper
	{
		// Token: 0x06000190 RID: 400 RVA: 0x0000745E File Offset: 0x0000645E
		private MemberInfoHelper()
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007468 File Offset: 0x00006468
		internal static object GetCustomAttribute(MemberInfo memberInfo, Type attributeType)
		{
			object[] customAttributes = memberInfo.GetCustomAttributes(true);
			foreach (object obj in customAttributes)
			{
				if (obj.GetType() == attributeType)
				{
					return obj;
				}
			}
			return null;
		}
	}
}
