using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web.Compilation;
using System.Web.Hosting;
using Microsoft.Win32;

namespace System.Web.Configuration
{
	// Token: 0x02000750 RID: 1872
	internal static class ServerConfig
	{
		// Token: 0x17001A36 RID: 6710
		// (get) Token: 0x06005A32 RID: 23090 RVA: 0x0013A3D3 File Offset: 0x001385D3
		// (set) Token: 0x06005A33 RID: 23091 RVA: 0x0013A3DA File Offset: 0x001385DA
		internal static string IISExpressVersion
		{
			get
			{
				return ServerConfig.s_iisExpressVersion;
			}
			set
			{
				if (Thread.GetDomain().IsDefaultAppDomain() || (ServerConfig.s_iisExpressVersion != null && ServerConfig.s_iisExpressVersion != value))
				{
					throw new InvalidOperationException();
				}
				ServerConfig.s_iisExpressVersion = value;
			}
		}

		// Token: 0x17001A37 RID: 6711
		// (get) Token: 0x06005A34 RID: 23092 RVA: 0x0013A408 File Offset: 0x00138608
		internal static bool UseMetabase
		{
			get
			{
				if (ServerConfig.IISExpressVersion != null || HostingEnvironment.IsUnderIISExpressProcess)
				{
					return false;
				}
				if (ServerConfig.s_iisMajorVersion == 0)
				{
					int num;
					try
					{
						new RegistryPermission(RegistryPermissionAccess.Read, "HKEY_LOCAL_MACHINE\\Software\\Microsoft\\InetStp").Assert();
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

		// Token: 0x06005A35 RID: 23093 RVA: 0x0013A490 File Offset: 0x00138690
		internal static IServerConfig GetInstance()
		{
			if (ServerConfig.UseMetabase)
			{
				return MetabaseServerConfig.GetInstance();
			}
			if (ServerConfig.IISExpressVersion == null)
			{
				return ProcessHostServerConfig.GetInstance();
			}
			return ExpressServerConfig.GetInstance(ServerConfig.IISExpressVersion);
		}

		// Token: 0x06005A36 RID: 23094 RVA: 0x0013A4B8 File Offset: 0x001386B8
		internal static IServerConfig GetDefaultDomainInstance(string version)
		{
			if (version == null)
			{
				return ServerConfig.GetInstance();
			}
			ExpressServerConfig expressServerConfig = null;
			object obj = ServerConfig.s_expressConfigsLock;
			lock (obj)
			{
				if (ServerConfig.s_expressConfigs == null)
				{
					if (!Thread.GetDomain().IsDefaultAppDomain())
					{
						throw new InvalidOperationException();
					}
					ServerConfig.s_expressConfigs = new Dictionary<string, ExpressServerConfig>(3);
				}
				if (!ServerConfig.s_expressConfigs.TryGetValue(version, out expressServerConfig))
				{
					expressServerConfig = new ExpressServerConfig(version);
					ServerConfig.s_expressConfigs[version] = expressServerConfig;
				}
			}
			return expressServerConfig;
		}

		// Token: 0x17001A38 RID: 6712
		// (get) Token: 0x06005A37 RID: 23095 RVA: 0x0013A544 File Offset: 0x00138744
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
					else if (HostingEnvironment.ApplicationHostInternal is ISAPIApplicationHost)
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

		// Token: 0x04002FC9 RID: 12233
		private static int s_iisMajorVersion = 0;

		// Token: 0x04002FCA RID: 12234
		private static object s_expressConfigsLock = new object();

		// Token: 0x04002FCB RID: 12235
		private static Dictionary<string, ExpressServerConfig> s_expressConfigs;

		// Token: 0x04002FCC RID: 12236
		private static string s_iisExpressVersion;

		// Token: 0x04002FCD RID: 12237
		private static int s_useServerConfig = -1;
	}
}
