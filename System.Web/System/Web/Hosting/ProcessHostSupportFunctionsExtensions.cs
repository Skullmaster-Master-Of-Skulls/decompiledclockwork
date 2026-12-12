using System;
using System.Text;

namespace System.Web.Hosting
{
	// Token: 0x02000795 RID: 1941
	internal static class ProcessHostSupportFunctionsExtensions
	{
		// Token: 0x06005C92 RID: 23698 RVA: 0x0014039C File Offset: 0x0013E59C
		public static string MapPathInternal(this IProcessHostSupportFunctions supportFunctions, string appId, string appVirtualPath, string relativePath)
		{
			StringBuilder stringBuilder = new StringBuilder(appVirtualPath.Length + relativePath.Length + 2);
			if (appVirtualPath[0] != '/')
			{
				stringBuilder.Append('/');
			}
			stringBuilder.Append(appVirtualPath);
			if (stringBuilder[stringBuilder.Length - 1] != '/')
			{
				stringBuilder.Append('/');
			}
			if (relativePath.Length > 0)
			{
				if (relativePath[0] == '/')
				{
					stringBuilder.Append(relativePath, 1, relativePath.Length - 1);
				}
				else
				{
					stringBuilder.Append(relativePath);
				}
			}
			string text;
			supportFunctions.MapPath(appId, stringBuilder.ToString(), out text);
			return text;
		}
	}
}
