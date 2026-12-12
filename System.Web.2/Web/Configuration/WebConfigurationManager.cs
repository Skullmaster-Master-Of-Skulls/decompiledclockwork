using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x0200026A RID: 618
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public static class WebConfigurationManager
	{
		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x0008DD5B File Offset: 0x0008CD5B
		public static NameValueCollection AppSettings
		{
			get
			{
				return ConfigurationManager.AppSettings;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x0008DD62 File Offset: 0x0008CD62
		public static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x0008DD69 File Offset: 0x0008CD69
		public static object GetSection(string sectionName)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetSection(sectionName);
			}
			return ConfigurationManager.GetSection(sectionName);
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x0008DD7F File Offset: 0x0008CD7F
		public static object GetSection(string sectionName, string path)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetSection(sectionName, path);
			}
			throw new InvalidOperationException(SR.GetString("Config_GetSectionWithPathArgInvalid"));
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x0008DD9F File Offset: 0x0008CD9F
		public static object GetWebApplicationSection(string sectionName)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetApplicationSection(sectionName);
			}
			return ConfigurationManager.GetSection(sectionName);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x0008DDB8 File Offset: 0x0008CDB8
		private static Configuration OpenWebConfigurationImpl(WebLevel webLevel, ConfigurationFileMap fileMap, string path, string site, string locationSubPath, string server, string userName, string password, IntPtr userToken)
		{
			VirtualPath virtualPath;
			if (HostingEnvironment.IsHosted)
			{
				virtualPath = VirtualPath.CreateNonRelativeAllowNull(path);
			}
			else
			{
				virtualPath = VirtualPath.CreateAbsoluteAllowNull(path);
			}
			return WebConfigurationHost.OpenConfiguration(webLevel, fileMap, virtualPath, site, locationSubPath, server, userName, password, userToken);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x0008DDF0 File Offset: 0x0008CDF0
		public static Configuration OpenMachineConfiguration()
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x0008DE10 File Offset: 0x0008CE10
		public static Configuration OpenMachineConfiguration(string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x0008DE30 File Offset: 0x0008CE30
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, null, null, IntPtr.Zero);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0008DE50 File Offset: 0x0008CE50
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server, string userName, string password)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, userName, password, IntPtr.Zero);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x0008DE70 File Offset: 0x0008CE70
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server, IntPtr userToken)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, null, null, userToken);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x0008DE8C File Offset: 0x0008CE8C
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, fileMap, null, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x0008DEAC File Offset: 0x0008CEAC
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, fileMap, null, null, locationSubPath, null, null, null, IntPtr.Zero);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x0008DECC File Offset: 0x0008CECC
		public static Configuration OpenWebConfiguration(string path)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x0008DEEC File Offset: 0x0008CEEC
		public static Configuration OpenWebConfiguration(string path, string site)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x0008DF0C File Offset: 0x0008CF0C
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x0008DF2C File Offset: 0x0008CF2C
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, null, null, IntPtr.Zero);
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x0008DF4C File Offset: 0x0008CF4C
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server, string userName, string password)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, userName, password, IntPtr.Zero);
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x0008DF70 File Offset: 0x0008CF70
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server, IntPtr userToken)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, null, null, userToken);
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x0008DF8C File Offset: 0x0008CF8C
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x0008DFAC File Offset: 0x0008CFAC
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path, string site)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, site, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x0008DFCC File Offset: 0x0008CFCC
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path, string site, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, site, locationSubPath, null, null, null, IntPtr.Zero);
		}
	}
}
