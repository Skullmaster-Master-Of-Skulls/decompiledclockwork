using System;
using System.Reflection;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000F4 RID: 244
	internal class MemberHelper
	{
		// Token: 0x06000829 RID: 2089 RVA: 0x000020FD File Offset: 0x000002FD
		private MemberHelper()
		{
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0003C411 File Offset: 0x0003A611
		internal static void SetValue(MemberInfo memberInfo, object target, object value)
		{
			if (memberInfo is FieldInfo)
			{
				((FieldInfo)memberInfo).SetValue(target, value);
				return;
			}
			((PropertyInfo)memberInfo).SetValue(target, value, MemberHelper.emptyObjectArray);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0003C43B File Offset: 0x0003A63B
		internal static object GetValue(MemberInfo memberInfo, object target)
		{
			if (memberInfo is FieldInfo)
			{
				return ((FieldInfo)memberInfo).GetValue(target);
			}
			return ((PropertyInfo)memberInfo).GetValue(target, MemberHelper.emptyObjectArray);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0003C463 File Offset: 0x0003A663
		internal static bool IsStatic(MemberInfo memberInfo)
		{
			return memberInfo is FieldInfo && ((FieldInfo)memberInfo).IsStatic;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0003C47A File Offset: 0x0003A67A
		internal static bool CanRead(MemberInfo memberInfo)
		{
			return memberInfo is FieldInfo || ((PropertyInfo)memberInfo).CanRead;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0003C491 File Offset: 0x0003A691
		internal static bool CanWrite(MemberInfo memberInfo)
		{
			return memberInfo is FieldInfo || ((PropertyInfo)memberInfo).CanWrite;
		}

		// Token: 0x04000536 RID: 1334
		private static object[] emptyObjectArray = new object[0];
	}
}
