using System;
using System.Collections.Specialized;
using System.Configuration.Internal;

namespace System.Configuration
{
	/// <summary>Provides access to configuration files for client applications. This class cannot be inherited.</summary>
	// Token: 0x0200002E RID: 46
	public static class ConfigurationManager
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00010370 File Offset: 0x0000E570
		internal static bool SetConfigurationSystemInProgress
		{
			get
			{
				return ConfigurationManager.InitState.NotStarted < ConfigurationManager.s_initState && ConfigurationManager.s_initState < ConfigurationManager.InitState.Completed;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00010388 File Offset: 0x0000E588
		internal static void SetConfigurationSystem(IInternalConfigSystem configSystem, bool initComplete)
		{
			object obj = ConfigurationManager.s_initLock;
			lock (obj)
			{
				if (ConfigurationManager.s_initState != ConfigurationManager.InitState.NotStarted)
				{
					throw new InvalidOperationException(SR.GetString("Config_system_already_set"));
				}
				ConfigurationManager.s_configSystem = configSystem;
				if (initComplete)
				{
					ConfigurationManager.s_initState = ConfigurationManager.InitState.Completed;
				}
				else
				{
					ConfigurationManager.s_initState = ConfigurationManager.InitState.Usable;
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000103F8 File Offset: 0x0000E5F8
		private static void EnsureConfigurationSystem()
		{
			object obj = ConfigurationManager.s_initLock;
			lock (obj)
			{
				if (ConfigurationManager.s_initState < ConfigurationManager.InitState.Usable)
				{
					ConfigurationManager.s_initState = ConfigurationManager.InitState.Started;
					try
					{
						try
						{
							ConfigurationManager.s_configSystem = new ClientConfigurationSystem();
							ConfigurationManager.s_initState = ConfigurationManager.InitState.Usable;
						}
						catch (Exception ex)
						{
							ConfigurationManager.s_initError = new ConfigurationErrorsException(SR.GetString("Config_client_config_init_error"), ex);
							throw ConfigurationManager.s_initError;
						}
					}
					catch
					{
						ConfigurationManager.s_initState = ConfigurationManager.InitState.Completed;
						throw;
					}
				}
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000104A0 File Offset: 0x0000E6A0
		internal static void SetInitError(Exception initError)
		{
			ConfigurationManager.s_initError = initError;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000104AC File Offset: 0x0000E6AC
		internal static void CompleteConfigInit()
		{
			object obj = ConfigurationManager.s_initLock;
			lock (obj)
			{
				ConfigurationManager.s_initState = ConfigurationManager.InitState.Completed;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000104F0 File Offset: 0x0000E6F0
		private static void PrepareConfigSystem()
		{
			if (ConfigurationManager.s_initState < ConfigurationManager.InitState.Usable)
			{
				ConfigurationManager.EnsureConfigurationSystem();
			}
			if (ConfigurationManager.s_initError != null)
			{
				throw ConfigurationManager.s_initError;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00010512 File Offset: 0x0000E712
		internal static bool SupportsUserConfig
		{
			get
			{
				ConfigurationManager.PrepareConfigSystem();
				return ConfigurationManager.s_configSystem.SupportsUserConfig;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.AppSettingsSection" /> data for the current application's default configuration.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that contains the contents of the <see cref="T:System.Configuration.AppSettingsSection" /> object for the current application's default configuration.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Could not retrieve a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object with the application settings data.</exception>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00010528 File Offset: 0x0000E728
		public static NameValueCollection AppSettings
		{
			get
			{
				object section = ConfigurationManager.GetSection("appSettings");
				if (section == null || !(section is NameValueCollection))
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_appsettings_declaration_invalid"));
				}
				return (NameValueCollection)section;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConnectionStringsSection" /> data for the current application's default configuration.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> object that contains the contents of the <see cref="T:System.Configuration.ConnectionStringsSection" /> object for the current application's default configuration.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Could not retrieve a <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> object.</exception>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00010564 File Offset: 0x0000E764
		public static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				object section = ConfigurationManager.GetSection("connectionStrings");
				if (section == null || section.GetType() != typeof(ConnectionStringsSection))
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_connectionstrings_declaration_invalid"));
				}
				ConnectionStringsSection connectionStringsSection = (ConnectionStringsSection)section;
				return connectionStringsSection.ConnectionStrings;
			}
		}

		/// <summary>Retrieves a specified configuration section for the current application's default configuration.</summary>
		/// <param name="sectionName">The configuration section path and name. Node names are separated by forward slashes, for example "system.net/mailSettings/smtp".</param>
		/// <returns>The specified <see cref="T:System.Configuration.ConfigurationSection" /> object, or <see langword="null" /> if the section does not exist.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x06000237 RID: 567 RVA: 0x000105B4 File Offset: 0x0000E7B4
		public static object GetSection(string sectionName)
		{
			if (string.IsNullOrEmpty(sectionName))
			{
				return null;
			}
			ConfigurationManager.PrepareConfigSystem();
			return ConfigurationManager.s_configSystem.GetSection(sectionName);
		}

		/// <summary>Refreshes the named section so the next time that it is retrieved it will be re-read from disk.</summary>
		/// <param name="sectionName">The configuration section name or the configuration path and section name of the section to refresh.</param>
		// Token: 0x06000238 RID: 568 RVA: 0x000105DF File Offset: 0x0000E7DF
		public static void RefreshSection(string sectionName)
		{
			if (string.IsNullOrEmpty(sectionName))
			{
				return;
			}
			ConfigurationManager.PrepareConfigSystem();
			ConfigurationManager.s_configSystem.RefreshConfig(sectionName);
		}

		/// <summary>Opens the machine configuration file on the current computer as a <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x06000239 RID: 569 RVA: 0x000105FC File Offset: 0x0000E7FC
		public static Configuration OpenMachineConfiguration()
		{
			return ConfigurationManager.OpenExeConfigurationImpl(null, true, ConfigurationUserLevel.None, null, false);
		}

		/// <summary>Opens the machine configuration file as a <see cref="T:System.Configuration.Configuration" /> object that uses the specified file mapping.</summary>
		/// <param name="fileMap">An <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object that references configuration file to use instead of the application default configuration file.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x0600023A RID: 570 RVA: 0x00010608 File Offset: 0x0000E808
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap)
		{
			return ConfigurationManager.OpenExeConfigurationImpl(fileMap, true, ConfigurationUserLevel.None, null, false);
		}

		/// <summary>Opens the configuration file for the current application as a <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <param name="userLevel">The <see cref="T:System.Configuration.ConfigurationUserLevel" /> for which you are opening the configuration.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x0600023B RID: 571 RVA: 0x00010614 File Offset: 0x0000E814
		public static Configuration OpenExeConfiguration(ConfigurationUserLevel userLevel)
		{
			return ConfigurationManager.OpenExeConfigurationImpl(null, false, userLevel, null, false);
		}

		/// <summary>Opens the specified client configuration file as a <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <param name="exePath">The path of the executable (exe) file.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x0600023C RID: 572 RVA: 0x00010620 File Offset: 0x0000E820
		public static Configuration OpenExeConfiguration(string exePath)
		{
			return ConfigurationManager.OpenExeConfigurationImpl(null, false, ConfigurationUserLevel.None, exePath, false);
		}

		/// <summary>Opens the specified client configuration file as a <see cref="T:System.Configuration.Configuration" /> object that uses the specified file mapping and user level.</summary>
		/// <param name="fileMap">An <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object that references configuration file to use instead of the application default configuration file.</param>
		/// <param name="userLevel">The <see cref="T:System.Configuration.ConfigurationUserLevel" /> object for which you are opening the configuration.</param>
		/// <returns>The configuration object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x0600023D RID: 573 RVA: 0x0001062C File Offset: 0x0000E82C
		public static Configuration OpenMappedExeConfiguration(ExeConfigurationFileMap fileMap, ConfigurationUserLevel userLevel)
		{
			return ConfigurationManager.OpenExeConfigurationImpl(fileMap, false, userLevel, null, false);
		}

		/// <summary>Opens the specified client configuration file as a <see cref="T:System.Configuration.Configuration" /> object that uses the specified file mapping, user level, and preload option.</summary>
		/// <param name="fileMap">An <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object that references the configuration file to use instead of the default application configuration file.</param>
		/// <param name="userLevel">The <see cref="T:System.Configuration.ConfigurationUserLevel" /> object for which you are opening the configuration.</param>
		/// <param name="preLoad">
		///   <see langword="true" /> to preload all section groups and sections; otherwise, <see langword="false" />.</param>
		/// <returns>The configuration object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration file could not be loaded.</exception>
		// Token: 0x0600023E RID: 574 RVA: 0x00010638 File Offset: 0x0000E838
		public static Configuration OpenMappedExeConfiguration(ExeConfigurationFileMap fileMap, ConfigurationUserLevel userLevel, bool preLoad)
		{
			return ConfigurationManager.OpenExeConfigurationImpl(fileMap, false, userLevel, null, preLoad);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00010644 File Offset: 0x0000E844
		private static Configuration OpenExeConfigurationImpl(ConfigurationFileMap fileMap, bool isMachine, ConfigurationUserLevel userLevel, string exePath, bool preLoad = false)
		{
			if (!isMachine && ((fileMap == null && exePath == null) || (fileMap != null && ((ExeConfigurationFileMap)fileMap).ExeConfigFilename == null)) && ConfigurationManager.s_configSystem != null && ConfigurationManager.s_configSystem.GetType() != typeof(ClientConfigurationSystem))
			{
				throw new ArgumentException(SR.GetString("Config_configmanager_open_noexe"));
			}
			Configuration configuration = ClientConfigurationHost.OpenExeConfiguration(fileMap, isMachine, userLevel, exePath);
			if (preLoad)
			{
				ConfigurationManager.PreloadConfiguration(configuration);
			}
			return configuration;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000106B8 File Offset: 0x0000E8B8
		private static void PreloadConfiguration(Configuration configuration)
		{
			if (configuration == null)
			{
				return;
			}
			foreach (object obj in configuration.Sections)
			{
				ConfigurationSection configurationSection = (ConfigurationSection)obj;
			}
			foreach (object obj2 in configuration.SectionGroups)
			{
				ConfigurationSectionGroup configurationSectionGroup = (ConfigurationSectionGroup)obj2;
				ConfigurationManager.PreloadConfigurationSectionGroup(configurationSectionGroup);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00010758 File Offset: 0x0000E958
		private static void PreloadConfigurationSectionGroup(ConfigurationSectionGroup sectionGroup)
		{
			if (sectionGroup == null)
			{
				return;
			}
			foreach (object obj in sectionGroup.Sections)
			{
				ConfigurationSection configurationSection = (ConfigurationSection)obj;
			}
			foreach (object obj2 in sectionGroup.SectionGroups)
			{
				ConfigurationSectionGroup configurationSectionGroup = (ConfigurationSectionGroup)obj2;
				ConfigurationManager.PreloadConfigurationSectionGroup(configurationSectionGroup);
			}
		}

		// Token: 0x040001DA RID: 474
		private static volatile IInternalConfigSystem s_configSystem;

		// Token: 0x040001DB RID: 475
		private static volatile ConfigurationManager.InitState s_initState = ConfigurationManager.InitState.NotStarted;

		// Token: 0x040001DC RID: 476
		private static object s_initLock = new object();

		// Token: 0x040001DD RID: 477
		private static volatile Exception s_initError;

		// Token: 0x020000CE RID: 206
		private enum InitState
		{
			// Token: 0x0400048F RID: 1167
			NotStarted,
			// Token: 0x04000490 RID: 1168
			Started,
			// Token: 0x04000491 RID: 1169
			Usable,
			// Token: 0x04000492 RID: 1170
			Completed
		}
	}
}
