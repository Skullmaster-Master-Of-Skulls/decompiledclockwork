using System;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x0200070A RID: 1802
	internal static class IISMapPath
	{
		// Token: 0x060056F8 RID: 22264 RVA: 0x0012FDE0 File Offset: 0x0012DFE0
		internal static IConfigMapPath GetInstance()
		{
			if (ServerConfig.UseMetabase)
			{
				return (IConfigMapPath)MetabaseServerConfig.GetInstance();
			}
			if (ServerConfig.IISExpressVersion != null)
			{
				return (IConfigMapPath)ServerConfig.GetInstance();
			}
			ProcessHost defaultHost = ProcessHost.DefaultHost;
			IProcessHostSupportFunctions processHostSupportFunctions = null;
			if (defaultHost != null)
			{
				processHostSupportFunctions = defaultHost.SupportFunctions;
			}
			if (processHostSupportFunctions == null)
			{
				processHostSupportFunctions = HostingEnvironment.SupportFunctions;
			}
			return new ProcessHostMapPath(processHostSupportFunctions);
		}

		// Token: 0x060056F9 RID: 22265 RVA: 0x0012FE34 File Offset: 0x0012E034
		internal static bool IsSiteId(string siteName)
		{
			if (string.IsNullOrEmpty(siteName))
			{
				return false;
			}
			for (int i = 0; i < siteName.Length; i++)
			{
				if (!char.IsDigit(siteName[i]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
