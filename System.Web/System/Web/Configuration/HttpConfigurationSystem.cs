using System;
using System.Configuration.Internal;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x020006F6 RID: 1782
	internal class HttpConfigurationSystem : IInternalConfigSystem
	{
		// Token: 0x060055FC RID: 22012 RVA: 0x000030B5 File Offset: 0x000012B5
		private HttpConfigurationSystem()
		{
		}

		// Token: 0x060055FD RID: 22013 RVA: 0x0012D828 File Offset: 0x0012BA28
		internal static void EnsureInit(IConfigMapPath configMapPath, bool listenToFileChanges, bool initComplete)
		{
			if (!HttpConfigurationSystem.s_inited)
			{
				object obj = HttpConfigurationSystem.s_initLock;
				lock (obj)
				{
					if (!HttpConfigurationSystem.s_inited)
					{
						HttpConfigurationSystem.s_initComplete = initComplete;
						if (configMapPath == null)
						{
							configMapPath = IISMapPath.GetInstance();
						}
						HttpConfigurationSystem.s_configMapPath = configMapPath;
						Type type = Type.GetType("System.Configuration.Internal.ConfigSystem, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
						HttpConfigurationSystem.s_configSystem = (IConfigSystem)Activator.CreateInstance(type, true);
						HttpConfigurationSystem.s_configSystem.Init(typeof(WebConfigurationHost), new object[]
						{
							true,
							HttpConfigurationSystem.s_configMapPath,
							null,
							HostingEnvironment.ApplicationVirtualPath,
							HostingEnvironment.SiteNameNoDemand,
							HostingEnvironment.SiteID
						});
						HttpConfigurationSystem.s_configRoot = HttpConfigurationSystem.s_configSystem.Root;
						HttpConfigurationSystem.s_configHost = (WebConfigurationHost)HttpConfigurationSystem.s_configSystem.Host;
						HttpConfigurationSystem httpConfigurationSystem = new HttpConfigurationSystem();
						if (listenToFileChanges)
						{
							HttpConfigurationSystem.s_configRoot.ConfigChanged += httpConfigurationSystem.OnConfigurationChanged;
						}
						Type type2 = Type.GetType("System.Configuration.Internal.InternalConfigSettingsFactory, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
						HttpConfigurationSystem.s_configSettingsFactory = (IInternalConfigSettingsFactory)Activator.CreateInstance(type2, true);
						HttpConfigurationSystem.s_configSettingsFactory.SetConfigurationSystem(httpConfigurationSystem, initComplete);
						HttpConfigurationSystem.s_httpConfigSystem = httpConfigurationSystem;
						HttpConfigurationSystem.s_inited = true;
					}
				}
			}
		}

		// Token: 0x060055FE RID: 22014 RVA: 0x0012D978 File Offset: 0x0012BB78
		internal static void CompleteInit()
		{
			HttpConfigurationSystem.s_configSettingsFactory.CompleteInit();
			HttpConfigurationSystem.s_configSettingsFactory = null;
		}

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x060055FF RID: 22015 RVA: 0x0012D98C File Offset: 0x0012BB8C
		internal static bool UseHttpConfigurationSystem
		{
			get
			{
				if (!HttpConfigurationSystem.s_inited)
				{
					object obj = HttpConfigurationSystem.s_initLock;
					lock (obj)
					{
						if (!HttpConfigurationSystem.s_inited)
						{
							HttpConfigurationSystem.s_inited = true;
						}
					}
				}
				return HttpConfigurationSystem.s_httpConfigSystem != null;
			}
		}

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x06005600 RID: 22016 RVA: 0x0012D9E8 File Offset: 0x0012BBE8
		internal static bool IsSet
		{
			get
			{
				return HttpConfigurationSystem.s_httpConfigSystem != null;
			}
		}

		// Token: 0x06005601 RID: 22017 RVA: 0x0012D9F2 File Offset: 0x0012BBF2
		object IInternalConfigSystem.GetSection(string configKey)
		{
			return HttpConfigurationSystem.GetSection(configKey);
		}

		// Token: 0x06005602 RID: 22018 RVA: 0x00006164 File Offset: 0x00004364
		void IInternalConfigSystem.RefreshConfig(string sectionName)
		{
		}

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x06005603 RID: 22019 RVA: 0x00007722 File Offset: 0x00005922
		bool IInternalConfigSystem.SupportsUserConfig
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005604 RID: 22020 RVA: 0x0012D9FC File Offset: 0x0012BBFC
		internal static object GetSection(string sectionName)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				return httpContext.GetSection(sectionName);
			}
			return HttpConfigurationSystem.GetApplicationSection(sectionName);
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x0012DA20 File Offset: 0x0012BC20
		internal static object GetSection(string sectionName, VirtualPath path)
		{
			CachedPathData virtualPathData = CachedPathData.GetVirtualPathData(path, true);
			return virtualPathData.ConfigRecord.GetSection(sectionName);
		}

		// Token: 0x06005606 RID: 22022 RVA: 0x0012DA41 File Offset: 0x0012BC41
		internal static object GetSection(string sectionName, string path)
		{
			return HttpConfigurationSystem.GetSection(sectionName, VirtualPath.CreateNonRelativeAllowNull(path));
		}

		// Token: 0x06005607 RID: 22023 RVA: 0x0012DA50 File Offset: 0x0012BC50
		internal static object GetApplicationSection(string sectionName)
		{
			CachedPathData applicationPathData = CachedPathData.GetApplicationPathData();
			return applicationPathData.ConfigRecord.GetSection(sectionName);
		}

		// Token: 0x06005608 RID: 22024 RVA: 0x0012DA70 File Offset: 0x0012BC70
		internal static IInternalConfigRecord GetUniqueConfigRecord(string configPath)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return null;
			}
			return HttpConfigurationSystem.s_configRoot.GetUniqueConfigRecord(configPath);
		}

		// Token: 0x06005609 RID: 22025 RVA: 0x0012DA93 File Offset: 0x0012BC93
		internal static void AddFileDependency(string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				return;
			}
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				if (HttpConfigurationSystem.s_fileChangeEventHandler == null)
				{
					HttpConfigurationSystem.s_fileChangeEventHandler = new FileChangeEventHandler(HttpConfigurationSystem.s_httpConfigSystem.OnConfigFileChanged);
				}
				HttpRuntime.FileChangesMonitor.StartMonitoringFile(file, HttpConfigurationSystem.s_fileChangeEventHandler);
			}
		}

		// Token: 0x0600560A RID: 22026 RVA: 0x0012DAD2 File Offset: 0x0012BCD2
		internal void OnConfigurationChanged(object sender, InternalConfigEventArgs e)
		{
			HttpRuntime.OnConfigChange(null);
		}

		// Token: 0x0600560B RID: 22027 RVA: 0x0012DADC File Offset: 0x0012BCDC
		internal void OnConfigFileChanged(object sender, FileChangeEvent e)
		{
			string text = FileChangesMonitor.GenerateErrorMessage(e.Action, e.FileName);
			HttpRuntime.OnConfigChange(text);
		}

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x0600560C RID: 22028 RVA: 0x0012DB01 File Offset: 0x0012BD01
		internal static string MsCorLibDirectory
		{
			[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
			get
			{
				if (HttpConfigurationSystem.s_MsCorLibDirectory == null)
				{
					HttpConfigurationSystem.s_MsCorLibDirectory = RuntimeEnvironment.GetRuntimeDirectory();
				}
				return HttpConfigurationSystem.s_MsCorLibDirectory;
			}
		}

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x0600560D RID: 22029 RVA: 0x0012DB19 File Offset: 0x0012BD19
		internal static string MachineConfigurationDirectory
		{
			get
			{
				if (HttpConfigurationSystem.s_MachineConfigurationDirectory == null)
				{
					HttpConfigurationSystem.s_MachineConfigurationDirectory = Path.Combine(HttpConfigurationSystem.MsCorLibDirectory, "Config");
				}
				return HttpConfigurationSystem.s_MachineConfigurationDirectory;
			}
		}

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x0600560E RID: 22030 RVA: 0x0012DB3B File Offset: 0x0012BD3B
		internal static string MachineConfigurationFilePath
		{
			get
			{
				if (HttpConfigurationSystem.s_MachineConfigurationFilePath == null)
				{
					HttpConfigurationSystem.s_MachineConfigurationFilePath = Path.Combine(HttpConfigurationSystem.MachineConfigurationDirectory, "machine.config");
				}
				return HttpConfigurationSystem.s_MachineConfigurationFilePath;
			}
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x0600560F RID: 22031 RVA: 0x0012DB5D File Offset: 0x0012BD5D
		// (set) Token: 0x06005610 RID: 22032 RVA: 0x0012DB7F File Offset: 0x0012BD7F
		internal static string RootWebConfigurationFilePath
		{
			get
			{
				if (HttpConfigurationSystem.s_RootWebConfigurationFilePath == null)
				{
					HttpConfigurationSystem.s_RootWebConfigurationFilePath = Path.Combine(HttpConfigurationSystem.MachineConfigurationDirectory, "web.config");
				}
				return HttpConfigurationSystem.s_RootWebConfigurationFilePath;
			}
			set
			{
				HttpConfigurationSystem.s_RootWebConfigurationFilePath = value;
				if (HttpConfigurationSystem.s_RootWebConfigurationFilePath == null)
				{
					HttpConfigurationSystem.s_RootWebConfigurationFilePath = Path.Combine(HttpConfigurationSystem.MachineConfigurationDirectory, "web.config");
				}
			}
		}

		// Token: 0x04002DA9 RID: 11689
		private const string InternalConfigSettingsFactoryTypeString = "System.Configuration.Internal.InternalConfigSettingsFactory, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04002DAA RID: 11690
		internal const string ConfigSystemTypeString = "System.Configuration.Internal.ConfigSystem, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04002DAB RID: 11691
		internal const string MachineConfigSubdirectory = "Config";

		// Token: 0x04002DAC RID: 11692
		internal const string MachineConfigFilename = "machine.config";

		// Token: 0x04002DAD RID: 11693
		internal const string RootWebConfigFilename = "web.config";

		// Token: 0x04002DAE RID: 11694
		internal const string WebConfigFileName = "web.config";

		// Token: 0x04002DAF RID: 11695
		internal const string InetsrvDirectoryName = "inetsrv";

		// Token: 0x04002DB0 RID: 11696
		internal const string ApplicationHostConfigFileName = "applicationHost.config";

		// Token: 0x04002DB1 RID: 11697
		private static object s_initLock = new object();

		// Token: 0x04002DB2 RID: 11698
		private static volatile bool s_inited;

		// Token: 0x04002DB3 RID: 11699
		private static HttpConfigurationSystem s_httpConfigSystem;

		// Token: 0x04002DB4 RID: 11700
		private static IConfigSystem s_configSystem;

		// Token: 0x04002DB5 RID: 11701
		private static IConfigMapPath s_configMapPath;

		// Token: 0x04002DB6 RID: 11702
		private static WebConfigurationHost s_configHost;

		// Token: 0x04002DB7 RID: 11703
		private static FileChangeEventHandler s_fileChangeEventHandler;

		// Token: 0x04002DB8 RID: 11704
		private static string s_MsCorLibDirectory;

		// Token: 0x04002DB9 RID: 11705
		private static string s_MachineConfigurationDirectory;

		// Token: 0x04002DBA RID: 11706
		private static string s_MachineConfigurationFilePath;

		// Token: 0x04002DBB RID: 11707
		private static string s_RootWebConfigurationFilePath;

		// Token: 0x04002DBC RID: 11708
		private static IInternalConfigRoot s_configRoot;

		// Token: 0x04002DBD RID: 11709
		private static IInternalConfigSettingsFactory s_configSettingsFactory;

		// Token: 0x04002DBE RID: 11710
		private static bool s_initComplete;
	}
}
