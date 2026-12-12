using System;
using System.Linq;
using System.Reflection;

namespace Hangfire.Common
{
	// Token: 0x020000E8 RID: 232
	internal static class MethodInfoExtensions
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x00015390 File Offset: 0x00013590
		public static string GetNormalizedName(this MethodInfo methodInfo)
		{
			if (!methodInfo.Name.Contains(".") || !methodInfo.IsFinal || !methodInfo.IsPrivate)
			{
				return methodInfo.Name;
			}
			return methodInfo.Name.Split(new char[] { '.' }).Last<string>();
		}
	}
}
