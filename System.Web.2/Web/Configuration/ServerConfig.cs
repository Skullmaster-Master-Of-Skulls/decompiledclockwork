using System;
using System.Threading;
using System.Web.Compilation;
using System.Web.Hosting;
using Microsoft.Win32;

namespace System.Web.Configuration
{
	// Token: 0x02000247 RID: 583
	internal static class ServerConfig
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x00089BD8 File Offset: 0x00088BD8
		internal static bool UseMetabase
		{
			get
			{
				if (ServerConfig.s_iisMajorVersion == 0)
				{
					int num;
					try
					{
						object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\InetStp", "MajorVersion", 0);
						num = ((value != null) ? ((int)value) : (-1));
					}
					catch (ArgumentException)
					{
						num = -1;
					}
					Interlocked.CompareExchange(ref ServerConfig.s_iisMajorVersion, num, 0);
				}
				return ServerConfig.s_iisMajorVersion <= 6;
			}
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x00089C40 File Offset: 0x00088C40
		internal static IServerConfig GetInstance()
		{
			if (ServerConfig.UseMetabase)
			{
				return MetabaseServerConfig.GetInstance();
			}
			return ProcessHostServerConfig.GetInstance();
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x00089C54 File Offset: 0x00088C54
		internal static bool UseServerConfig
		{
			get
			{
				if (ServerConfig.s_useServerConfig == -1)
				{
					int num = 0;
					if (!HostingEnvironment.IsHosted)
					{
						num = 1;
					}
					else if (HostingEnvironment.ApplicationHost is ISAPIApplicationHost)
					{
						num = 1;
					}
					else if (HostingEnvironment.IsUnderIISProcess && !BuildManagerHost.InClientBuildManager)
					{
						num = 1;
					}
					Interlocked.CompareExchange(ref ServerConfig.s_useServerConfig, num, -1);
				}
				return ServerConfig.s_useServerConfig == 1;
			}
		}

		// Token: 0x04001A1D RID: 6685
		private static int s_iisMajorVersion = 0;

		// Token: 0x04001A1E RID: 6686
		private static int s_useServerConfig = -1;
	}
}
