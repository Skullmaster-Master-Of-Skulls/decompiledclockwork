using System;
using System.Collections;
using System.Configuration.Internal;
using System.IO;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x0200007F RID: 127
	internal sealed class ClientSettingsStore
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x00020CB0 File Offset: 0x0001EEB0
		private Configuration GetUserConfig(bool isRoaming)
		{
			ConfigurationUserLevel configurationUserLevel = (isRoaming ? ConfigurationUserLevel.PerUserRoaming : ConfigurationUserLevel.PerUserRoamingAndLocal);
			return ClientSettingsStore.ClientSettingsConfigurationHost.OpenExeConfiguration(configurationUserLevel);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00020CD0 File Offset: 0x0001EED0
		private ClientSettingsSection GetConfigSection(Configuration config, string sectionName, bool declare)
		{
			string text = "userSettings/" + sectionName;
			ClientSettingsSection clientSettingsSection = null;
			if (config != null)
			{
				clientSettingsSection = config.GetSection(text) as ClientSettingsSection;
				if (clientSettingsSection == null && declare)
				{
					this.DeclareSection(config, sectionName);
					clientSettingsSection = config.GetSection(text) as ClientSettingsSection;
				}
			}
			return clientSettingsSection;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00020D1C File Offset: 0x0001EF1C
		private void DeclareSection(Configuration config, string sectionName)
		{
			if (config.GetSectionGroup("userSettings") == null)
			{
				ConfigurationSectionGroup configurationSectionGroup = new UserSettingsGroup();
				config.SectionGroups.Add("userSettings", configurationSectionGroup);
			}
			ConfigurationSectionGroup sectionGroup = config.GetSectionGroup("userSettings");
			if (sectionGroup != null && sectionGroup.Sections[sectionName] == null)
			{
				ConfigurationSection configurationSection = new ClientSettingsSection();
				configurationSection.SectionInformation.AllowExeDefinition = ConfigurationAllowExeDefinition.MachineToLocalUser;
				configurationSection.SectionInformation.RequirePermission = false;
				sectionGroup.Sections.Add(sectionName, configurationSection);
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00020DA0 File Offset: 0x0001EFA0
		internal IDictionary ReadSettings(string sectionName, bool isUserScoped)
		{
			IDictionary dictionary = new Hashtable();
			if (isUserScoped && !ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				return dictionary;
			}
			string text = (isUserScoped ? "userSettings/" : "applicationSettings/");
			ConfigurationManager.RefreshSection(text + sectionName);
			ClientSettingsSection clientSettingsSection = ConfigurationManager.GetSection(text + sectionName) as ClientSettingsSection;
			if (clientSettingsSection != null)
			{
				foreach (object obj in clientSettingsSection.Settings)
				{
					SettingElement settingElement = (SettingElement)obj;
					dictionary[settingElement.Name] = new StoredSetting(settingElement.SerializeAs, settingElement.Value.ValueXml);
				}
			}
			return dictionary;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00020E6C File Offset: 0x0001F06C
		internal static IDictionary ReadSettingsFromFile(string configFileName, string sectionName, bool isUserScoped)
		{
			IDictionary dictionary = new Hashtable();
			if (isUserScoped && !ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				return dictionary;
			}
			string text = (isUserScoped ? "userSettings/" : "applicationSettings/");
			ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
			ConfigurationUserLevel configurationUserLevel = (isUserScoped ? ConfigurationUserLevel.PerUserRoaming : ConfigurationUserLevel.None);
			if (isUserScoped)
			{
				exeConfigurationFileMap.ExeConfigFilename = ConfigurationManagerInternalFactory.Instance.ApplicationConfigUri;
				exeConfigurationFileMap.RoamingUserConfigFilename = configFileName;
			}
			else
			{
				exeConfigurationFileMap.ExeConfigFilename = configFileName;
			}
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, configurationUserLevel);
			ClientSettingsSection clientSettingsSection = configuration.GetSection(text + sectionName) as ClientSettingsSection;
			if (clientSettingsSection != null)
			{
				foreach (object obj in clientSettingsSection.Settings)
				{
					SettingElement settingElement = (SettingElement)obj;
					dictionary[settingElement.Name] = new StoredSetting(settingElement.SerializeAs, settingElement.Value.ValueXml);
				}
			}
			return dictionary;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00020F70 File Offset: 0x0001F170
		internal ConnectionStringSettingsCollection ReadConnectionStrings()
		{
			return PrivilegedConfigurationManager.ConnectionStrings;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00020F78 File Offset: 0x0001F178
		internal void RevertToParent(string sectionName, bool isRoaming)
		{
			if (!ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				throw new ConfigurationErrorsException(SR.GetString("UserSettingsNotSupported"));
			}
			Configuration userConfig = this.GetUserConfig(isRoaming);
			ClientSettingsSection configSection = this.GetConfigSection(userConfig, sectionName, false);
			if (configSection != null)
			{
				configSection.SectionInformation.RevertToParent();
				userConfig.Save();
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00020FC8 File Offset: 0x0001F1C8
		internal void WriteSettings(string sectionName, bool isRoaming, IDictionary newSettings)
		{
			if (!ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				throw new ConfigurationErrorsException(SR.GetString("UserSettingsNotSupported"));
			}
			Configuration userConfig = this.GetUserConfig(isRoaming);
			ClientSettingsSection configSection = this.GetConfigSection(userConfig, sectionName, true);
			if (configSection != null)
			{
				SettingElementCollection settings = configSection.Settings;
				foreach (object obj in newSettings)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					SettingElement settingElement = settings.Get((string)dictionaryEntry.Key);
					if (settingElement == null)
					{
						settingElement = new SettingElement();
						settingElement.Name = (string)dictionaryEntry.Key;
						settings.Add(settingElement);
					}
					StoredSetting storedSetting = (StoredSetting)dictionaryEntry.Value;
					settingElement.SerializeAs = storedSetting.SerializeAs;
					settingElement.Value.ValueXml = storedSetting.Value;
				}
				try
				{
					userConfig.Save();
					return;
				}
				catch (ConfigurationErrorsException ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("SettingsSaveFailed", new object[] { ex.Message }), ex);
				}
			}
			throw new ConfigurationErrorsException(SR.GetString("SettingsSaveFailedNoSection"));
		}

		// Token: 0x04000C0E RID: 3086
		private const string ApplicationSettingsGroupName = "applicationSettings";

		// Token: 0x04000C0F RID: 3087
		private const string UserSettingsGroupName = "userSettings";

		// Token: 0x04000C10 RID: 3088
		private const string ApplicationSettingsGroupPrefix = "applicationSettings/";

		// Token: 0x04000C11 RID: 3089
		private const string UserSettingsGroupPrefix = "userSettings/";

		// Token: 0x020006E6 RID: 1766
		private sealed class ClientSettingsConfigurationHost : DelegatingConfigHost
		{
			// Token: 0x17000ED7 RID: 3799
			// (get) Token: 0x0600401F RID: 16415 RVA: 0x0010D282 File Offset: 0x0010B482
			private IInternalConfigClientHost ClientHost
			{
				get
				{
					return (IInternalConfigClientHost)base.Host;
				}
			}

			// Token: 0x17000ED8 RID: 3800
			// (get) Token: 0x06004020 RID: 16416 RVA: 0x0010D28F File Offset: 0x0010B48F
			internal static IInternalConfigConfigurationFactory ConfigFactory
			{
				get
				{
					if (ClientSettingsStore.ClientSettingsConfigurationHost.s_configFactory == null)
					{
						ClientSettingsStore.ClientSettingsConfigurationHost.s_configFactory = (IInternalConfigConfigurationFactory)TypeUtil.CreateInstanceWithReflectionPermission("System.Configuration.Internal.InternalConfigConfigurationFactory,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
					}
					return ClientSettingsStore.ClientSettingsConfigurationHost.s_configFactory;
				}
			}

			// Token: 0x06004021 RID: 16417 RVA: 0x0010D2B7 File Offset: 0x0010B4B7
			private ClientSettingsConfigurationHost()
			{
			}

			// Token: 0x06004022 RID: 16418 RVA: 0x0010D2BF File Offset: 0x0010B4BF
			public override void Init(IInternalConfigRoot configRoot, params object[] hostInitParams)
			{
			}

			// Token: 0x06004023 RID: 16419 RVA: 0x0010D2C4 File Offset: 0x0010B4C4
			public override void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot configRoot, params object[] hostInitConfigurationParams)
			{
				ConfigurationUserLevel configurationUserLevel = (ConfigurationUserLevel)hostInitConfigurationParams[0];
				base.Host = (IInternalConfigHost)TypeUtil.CreateInstanceWithReflectionPermission("System.Configuration.ClientConfigurationHost,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				string text;
				if (configurationUserLevel != ConfigurationUserLevel.None)
				{
					if (configurationUserLevel != ConfigurationUserLevel.PerUserRoaming)
					{
						if (configurationUserLevel != ConfigurationUserLevel.PerUserRoamingAndLocal)
						{
							throw new ArgumentException(SR.GetString("UnknownUserLevel"));
						}
						text = this.ClientHost.GetLocalUserConfigPath();
					}
					else
					{
						text = this.ClientHost.GetRoamingUserConfigPath();
					}
				}
				else
				{
					text = this.ClientHost.GetExeConfigPath();
				}
				base.Host.InitForConfiguration(ref locationSubPath, out configPath, out locationConfigPath, configRoot, new object[] { null, null, text });
			}

			// Token: 0x06004024 RID: 16420 RVA: 0x0010D358 File Offset: 0x0010B558
			private bool IsKnownConfigFile(string filename)
			{
				return string.Equals(filename, ConfigurationManagerInternalFactory.Instance.MachineConfigPath, StringComparison.OrdinalIgnoreCase) || string.Equals(filename, ConfigurationManagerInternalFactory.Instance.ApplicationConfigUri, StringComparison.OrdinalIgnoreCase) || string.Equals(filename, ConfigurationManagerInternalFactory.Instance.ExeLocalConfigPath, StringComparison.OrdinalIgnoreCase) || string.Equals(filename, ConfigurationManagerInternalFactory.Instance.ExeRoamingConfigPath, StringComparison.OrdinalIgnoreCase);
			}

			// Token: 0x06004025 RID: 16421 RVA: 0x0010D3B1 File Offset: 0x0010B5B1
			internal static Configuration OpenExeConfiguration(ConfigurationUserLevel userLevel)
			{
				return ClientSettingsStore.ClientSettingsConfigurationHost.ConfigFactory.Create(typeof(ClientSettingsStore.ClientSettingsConfigurationHost), new object[] { userLevel });
			}

			// Token: 0x06004026 RID: 16422 RVA: 0x0010D3D6 File Offset: 0x0010B5D6
			public override Stream OpenStreamForRead(string streamName)
			{
				if (this.IsKnownConfigFile(streamName))
				{
					return base.Host.OpenStreamForRead(streamName, true);
				}
				return base.Host.OpenStreamForRead(streamName);
			}

			// Token: 0x06004027 RID: 16423 RVA: 0x0010D3FC File Offset: 0x0010B5FC
			public override Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext)
			{
				Stream stream;
				if (string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeLocalConfigPath, StringComparison.OrdinalIgnoreCase))
				{
					stream = new ClientSettingsStore.QuotaEnforcedStream(base.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext, true), false);
				}
				else if (string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeRoamingConfigPath, StringComparison.OrdinalIgnoreCase))
				{
					stream = new ClientSettingsStore.QuotaEnforcedStream(base.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext, true), true);
				}
				else
				{
					stream = base.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext);
				}
				return stream;
			}

			// Token: 0x06004028 RID: 16424 RVA: 0x0010D474 File Offset: 0x0010B674
			public override void WriteCompleted(string streamName, bool success, object writeContext)
			{
				if (string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeLocalConfigPath, StringComparison.OrdinalIgnoreCase) || string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeRoamingConfigPath, StringComparison.OrdinalIgnoreCase))
				{
					base.Host.WriteCompleted(streamName, success, writeContext, true);
					return;
				}
				base.Host.WriteCompleted(streamName, success, writeContext);
			}

			// Token: 0x0400304C RID: 12364
			private const string ClientConfigurationHostTypeName = "System.Configuration.ClientConfigurationHost,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x0400304D RID: 12365
			private const string InternalConfigConfigurationFactoryTypeName = "System.Configuration.Internal.InternalConfigConfigurationFactory,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x0400304E RID: 12366
			private static volatile IInternalConfigConfigurationFactory s_configFactory;
		}

		// Token: 0x020006E7 RID: 1767
		private sealed class QuotaEnforcedStream : Stream
		{
			// Token: 0x06004029 RID: 16425 RVA: 0x0010D4C5 File Offset: 0x0010B6C5
			internal QuotaEnforcedStream(Stream originalStream, bool isRoaming)
			{
				this._originalStream = originalStream;
				this._isRoaming = isRoaming;
			}

			// Token: 0x17000ED9 RID: 3801
			// (get) Token: 0x0600402A RID: 16426 RVA: 0x0010D4DB File Offset: 0x0010B6DB
			public override bool CanRead
			{
				get
				{
					return this._originalStream.CanRead;
				}
			}

			// Token: 0x17000EDA RID: 3802
			// (get) Token: 0x0600402B RID: 16427 RVA: 0x0010D4E8 File Offset: 0x0010B6E8
			public override bool CanWrite
			{
				get
				{
					return this._originalStream.CanWrite;
				}
			}

			// Token: 0x17000EDB RID: 3803
			// (get) Token: 0x0600402C RID: 16428 RVA: 0x0010D4F5 File Offset: 0x0010B6F5
			public override bool CanSeek
			{
				get
				{
					return this._originalStream.CanSeek;
				}
			}

			// Token: 0x17000EDC RID: 3804
			// (get) Token: 0x0600402D RID: 16429 RVA: 0x0010D502 File Offset: 0x0010B702
			public override long Length
			{
				get
				{
					return this._originalStream.Length;
				}
			}

			// Token: 0x17000EDD RID: 3805
			// (get) Token: 0x0600402E RID: 16430 RVA: 0x0010D50F File Offset: 0x0010B70F
			// (set) Token: 0x0600402F RID: 16431 RVA: 0x0010D51C File Offset: 0x0010B71C
			public override long Position
			{
				get
				{
					return this._originalStream.Position;
				}
				set
				{
					if (value < 0L)
					{
						throw new ArgumentOutOfRangeException("value", SR.GetString("PositionOutOfRange"));
					}
					this.Seek(value, SeekOrigin.Begin);
				}
			}

			// Token: 0x06004030 RID: 16432 RVA: 0x0010D541 File Offset: 0x0010B741
			public override void Close()
			{
				this._originalStream.Close();
			}

			// Token: 0x06004031 RID: 16433 RVA: 0x0010D54E File Offset: 0x0010B74E
			protected override void Dispose(bool disposing)
			{
				if (disposing && this._originalStream != null)
				{
					((IDisposable)this._originalStream).Dispose();
					this._originalStream = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x06004032 RID: 16434 RVA: 0x0010D574 File Offset: 0x0010B774
			public override void Flush()
			{
				this._originalStream.Flush();
			}

			// Token: 0x06004033 RID: 16435 RVA: 0x0010D584 File Offset: 0x0010B784
			public override void SetLength(long value)
			{
				long length = this._originalStream.Length;
				this.EnsureQuota(Math.Max(length, value));
				this._originalStream.SetLength(value);
			}

			// Token: 0x06004034 RID: 16436 RVA: 0x0010D5B8 File Offset: 0x0010B7B8
			public override int Read(byte[] buffer, int offset, int count)
			{
				return this._originalStream.Read(buffer, offset, count);
			}

			// Token: 0x06004035 RID: 16437 RVA: 0x0010D5C8 File Offset: 0x0010B7C8
			public override int ReadByte()
			{
				return this._originalStream.ReadByte();
			}

			// Token: 0x06004036 RID: 16438 RVA: 0x0010D5D8 File Offset: 0x0010B7D8
			public override long Seek(long offset, SeekOrigin origin)
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long num;
				switch (origin)
				{
				case SeekOrigin.Begin:
					num = offset;
					break;
				case SeekOrigin.Current:
					num = this._originalStream.Position + offset;
					break;
				case SeekOrigin.End:
					num = length + offset;
					break;
				default:
					throw new ArgumentException(SR.GetString("UnknownSeekOrigin"), "origin");
				}
				this.EnsureQuota(Math.Max(length, num));
				return this._originalStream.Seek(offset, origin);
			}

			// Token: 0x06004037 RID: 16439 RVA: 0x0010D65C File Offset: 0x0010B85C
			public override void Write(byte[] buffer, int offset, int count)
			{
				if (!this.CanWrite)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long num = (this._originalStream.CanSeek ? (this._originalStream.Position + (long)count) : (this._originalStream.Length + (long)count));
				this.EnsureQuota(Math.Max(length, num));
				this._originalStream.Write(buffer, offset, count);
			}

			// Token: 0x06004038 RID: 16440 RVA: 0x0010D6CC File Offset: 0x0010B8CC
			public override void WriteByte(byte value)
			{
				if (!this.CanWrite)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long num = (this._originalStream.CanSeek ? (this._originalStream.Position + 1L) : (this._originalStream.Length + 1L));
				this.EnsureQuota(Math.Max(length, num));
				this._originalStream.WriteByte(value);
			}

			// Token: 0x06004039 RID: 16441 RVA: 0x0010D738 File Offset: 0x0010B938
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
			{
				return this._originalStream.BeginRead(buffer, offset, numBytes, userCallback, stateObject);
			}

			// Token: 0x0600403A RID: 16442 RVA: 0x0010D74C File Offset: 0x0010B94C
			public override int EndRead(IAsyncResult asyncResult)
			{
				return this._originalStream.EndRead(asyncResult);
			}

			// Token: 0x0600403B RID: 16443 RVA: 0x0010D75C File Offset: 0x0010B95C
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
			{
				if (!this.CanWrite)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long num = (this._originalStream.CanSeek ? (this._originalStream.Position + (long)numBytes) : (this._originalStream.Length + (long)numBytes));
				this.EnsureQuota(Math.Max(length, num));
				return this._originalStream.BeginWrite(buffer, offset, numBytes, userCallback, stateObject);
			}

			// Token: 0x0600403C RID: 16444 RVA: 0x0010D7CE File Offset: 0x0010B9CE
			public override void EndWrite(IAsyncResult asyncResult)
			{
				this._originalStream.EndWrite(asyncResult);
			}

			// Token: 0x0600403D RID: 16445 RVA: 0x0010D7DC File Offset: 0x0010B9DC
			private void EnsureQuota(long size)
			{
				new IsolatedStorageFilePermission(PermissionState.None)
				{
					UserQuota = size,
					UsageAllowed = (this._isRoaming ? IsolatedStorageContainment.DomainIsolationByRoamingUser : IsolatedStorageContainment.DomainIsolationByUser)
				}.Demand();
			}

			// Token: 0x0400304F RID: 12367
			private Stream _originalStream;

			// Token: 0x04003050 RID: 12368
			private bool _isRoaming;
		}
	}
}
