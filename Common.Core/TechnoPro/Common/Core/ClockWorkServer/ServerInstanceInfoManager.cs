using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.ICore.ClockWorkServer;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Database;
using TechnoPro.Common.Public.Entities.InstanceInfo;
using TechnoPro.Common.Win32;

namespace TechnoPro.Common.Core.ClockWorkServer
{
	// Token: 0x0200011D RID: 285
	public class ServerInstanceInfoManager : IServerInstanceInfoManager
	{
		// Token: 0x06000C0F RID: 3087 RVA: 0x000542D8 File Offset: 0x000524D8
		public IList<ServerInstanceInfo> GetServerInstancesInfo()
		{
			List<ServerInstanceInfo> list = new List<ServerInstanceInfo>();
			RegistryHelper registryHelper = new RegistryHelper();
			string[] localMachineSubKeyNames = registryHelper.GetLocalMachineSubKeyNames(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application" });
			bool flag = localMachineSubKeyNames == null;
			IList<ServerInstanceInfo> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				foreach (string text in localMachineSubKeyNames)
				{
					ServerInstanceInfo serverInstanceInfoFromRegistry = this.GetServerInstanceInfoFromRegistry(registryHelper, text);
					bool flag2 = serverInstanceInfoFromRegistry != null;
					if (flag2)
					{
						list.Add(serverInstanceInfoFromRegistry);
					}
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00054360 File Offset: 0x00052560
		public bool IsRunningFromClockWorkServerComputer()
		{
			RegistryHelper registryHelper = new RegistryHelper();
			string[] localMachineSubKeyNames = registryHelper.GetLocalMachineSubKeyNames(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application" });
			bool flag = localMachineSubKeyNames == null || localMachineSubKeyNames.Length == 0;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				string text = registryHelper.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
				{
					"ClockWorkServer Application",
					localMachineSubKeyNames[0],
					"InstallPath"
				});
				flag2 = !string.IsNullOrEmpty(text) && Directory.Exists(text) && File.Exists(Path.Combine(text, "Web.config"));
			}
			return flag2;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000543F4 File Offset: 0x000525F4
		public ServerInstanceInfo GetServerInstanceInfoByName(string serverVirtualDir)
		{
			RegistryHelper registryHelper = new RegistryHelper();
			string[] localMachineSubKeyNames = registryHelper.GetLocalMachineSubKeyNames(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application" });
			bool flag = !localMachineSubKeyNames.Any<string>((string s) => s.Equals(serverVirtualDir, StringComparison.OrdinalIgnoreCase));
			ServerInstanceInfo serverInstanceInfo;
			if (flag)
			{
				serverInstanceInfo = null;
			}
			else
			{
				serverInstanceInfo = this.GetServerInstanceInfoFromRegistry(registryHelper, serverVirtualDir);
			}
			return serverInstanceInfo;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00054460 File Offset: 0x00052660
		public ServerInstanceInfo GetServerInstanceInfoByInstanceName(eClockWorkServerInstanceName clockWorkServerInstanceName)
		{
			string serverVirtualDirByInstanceName = clockWorkServerInstanceName.GetServerVirtualDirByInstanceName();
			return string.IsNullOrEmpty(serverVirtualDirByInstanceName) ? null : this.GetServerInstanceInfoByName(serverVirtualDirByInstanceName);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0005448C File Offset: 0x0005268C
		private ServerInstanceInfo GetServerInstanceInfoFromRegistry(RegistryHelper registryManager, string serverVirtualDir)
		{
			int num = registryManager.ReadLocalMachineRegistry<int>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "Uninstalled" });
			bool flag = num > 0;
			ServerInstanceInfo serverInstanceInfo;
			if (flag)
			{
				serverInstanceInfo = null;
			}
			else
			{
				string text = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "ClockWorkServerInstanceName" });
				string text2 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "ProgramFilesFolder" });
				bool flag2 = string.IsNullOrEmpty(text) || !Enum.IsDefined(typeof(eClockWorkServerInstanceName), text);
				if (flag2)
				{
					text = this.GetClockWorkWorkServerInstanceNameFromPath(text2);
				}
				bool flag3 = string.IsNullOrEmpty(text);
				if (flag3)
				{
					serverInstanceInfo = null;
				}
				else
				{
					eClockWorkServerInstanceName eClockWorkServerInstanceName = eClockWorkServerInstanceName.ClockWorkServer;
					bool flag4 = !string.IsNullOrEmpty(text) && Enum.IsDefined(typeof(eClockWorkServerInstanceName), text);
					if (flag4)
					{
						eClockWorkServerInstanceName = (eClockWorkServerInstanceName)Enum.Parse(typeof(eClockWorkServerInstanceName), text);
					}
					string text3 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "Version" });
					bool flag5 = string.IsNullOrEmpty(text3);
					if (flag5)
					{
						serverInstanceInfo = null;
					}
					else
					{
						string text4 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "AppPoolName" });
						string text5 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "InstallPath" });
						string text6 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "Sitename" });
						string text7 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "x509FindType" });
						string text8 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "x509FindValue" });
						string text9 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
						{
							"ClockWorkServer Application",
							serverVirtualDir,
							eDatabaseConnectionStringName.ClockWork + "_cs"
						});
						bool flag6 = string.IsNullOrEmpty(text9);
						if (flag6)
						{
							text9 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "ServerDb_cs" });
						}
						string text10 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
						{
							"ClockWorkServer Application",
							serverVirtualDir,
							eDatabaseConnectionStringName.ClockWork + "_k"
						});
						bool flag7 = string.IsNullOrEmpty(text10);
						if (flag7)
						{
							text10 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "ServerDb_k" });
						}
						string text11 = (string.IsNullOrEmpty(text9) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text9, ProtectionScope.LocalMachine));
						string text12 = (string.IsNullOrEmpty(text10) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text10, ProtectionScope.LocalMachine));
						DbConnectionInfo dbConnectionInfo = ((string.IsNullOrEmpty(text11) || string.IsNullOrEmpty(text12)) ? new DbConnectionInfo() : new DbConnectionInfo(text11, text12));
						string text13 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
						{
							"ClockWorkServer Application",
							serverVirtualDir,
							eDatabaseConnectionStringName.ClockWorkFiles + "_cs"
						});
						bool flag8 = string.IsNullOrEmpty(text13);
						if (flag8)
						{
							text13 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "ServerDbFiles_cs" });
						}
						string text14 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
						{
							"ClockWorkServer Application",
							serverVirtualDir,
							eDatabaseConnectionStringName.ClockWorkFiles + "_k"
						});
						bool flag9 = string.IsNullOrEmpty(text14);
						if (flag9)
						{
							text14 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "ServerDbFiles_k" });
						}
						string text15 = (string.IsNullOrEmpty(text13) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text13, ProtectionScope.LocalMachine));
						string text16 = (string.IsNullOrEmpty(text14) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text14, ProtectionScope.LocalMachine));
						DbConnectionInfo dbConnectionInfo2 = ((string.IsNullOrEmpty(text15) || string.IsNullOrEmpty(text16)) ? new DbConnectionInfo() : new DbConnectionInfo(text15, text16));
						string text17 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
						{
							"ClockWorkServer Application",
							serverVirtualDir,
							eDatabaseConnectionStringName.ClockWorkTracking + "_cs"
						});
						string text18 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[]
						{
							"ClockWorkServer Application",
							serverVirtualDir,
							eDatabaseConnectionStringName.ClockWorkTracking + "_k"
						});
						string text19 = (string.IsNullOrEmpty(text17) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text17, ProtectionScope.LocalMachine));
						string text20 = (string.IsNullOrEmpty(text18) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text18, ProtectionScope.LocalMachine));
						DbConnectionInfo dbConnectionInfo3 = ((string.IsNullOrEmpty(text19) || string.IsNullOrEmpty(text20)) ? new DbConnectionInfo() : new DbConnectionInfo(text19, text20));
						string text21 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "patch_username" });
						string text22 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "patch_password" });
						string text23 = (string.IsNullOrEmpty(text21) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text21, ProtectionScope.LocalMachine));
						string text24 = (string.IsNullOrEmpty(text22) ? null : DPAPIEncryptionV2.UnProtectDataBase64String(text22, ProtectionScope.LocalMachine));
						bool flag10 = string.IsNullOrEmpty(text23) || string.IsNullOrEmpty(text24);
						if (flag10)
						{
							string text25 = registryManager.ReadLocalMachineRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, new string[] { "ClockWorkServer Application", serverVirtualDir, "DbPatch_cs" });
							bool flag11 = !string.IsNullOrEmpty(text25);
							if (flag11)
							{
								DbConnectionStringBuilder dbConnectionStringBuilder = DbProviderFactories.GetFactory(ProviderNames.SqlClient).CreateConnectionStringBuilder();
								dbConnectionStringBuilder.ConnectionString = DPAPIEncryptionV2.UnProtectDataBase64String(text25, ProtectionScope.LocalMachine);
								text23 = ((dbConnectionStringBuilder["User ID"] != null) ? dbConnectionStringBuilder["User ID"].ToString() : null);
								text24 = ((dbConnectionStringBuilder["Password"] != null) ? dbConnectionStringBuilder["Password"].ToString() : null);
							}
						}
						serverInstanceInfo = new ServerInstanceInfo
						{
							ClockWorkServerInstanceName = eClockWorkServerInstanceName,
							Sitename = text6,
							AppPoolName = text4,
							InstanceName = serverVirtualDir,
							InstallationPath = text5,
							Version = (string.IsNullOrEmpty(text3) ? string.Empty : text3.FormatVersion()),
							DbConnectionInfo = dbConnectionInfo,
							ProgramFilesFolder = text2,
							X509FindType = text7,
							X509FindValue = text8,
							ClockWorkServerDbConnectionInfo = dbConnectionInfo,
							ClockWorkFilesDbConnectionInfo = dbConnectionInfo2,
							ClockWorkTrackingDbConnectionInfo = dbConnectionInfo3,
							PatchUsername = text23,
							PatchPassword = text24
						};
					}
				}
			}
			return serverInstanceInfo;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00054B68 File Offset: 0x00052D68
		private string GetClockWorkWorkServerInstanceNameFromPath(string installationPath)
		{
			bool flag = string.IsNullOrEmpty(installationPath);
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				string[] array = installationPath.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				text = ((array.Length != 0) ? array[array.Length - 1] : string.Empty);
			}
			return text;
		}
	}
}
