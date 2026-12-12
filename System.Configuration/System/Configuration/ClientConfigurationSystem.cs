using System;
using System.Configuration.Internal;
using System.Threading;

namespace System.Configuration
{
	// Token: 0x02000017 RID: 23
	internal sealed class ClientConfigurationSystem : IInternalConfigSystem
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00008A1C File Offset: 0x00006C1C
		internal ClientConfigurationSystem()
		{
			this._configSystem = new ConfigSystem();
			this._configSystem.Init(typeof(ClientConfigurationHost), new object[2]);
			this._configHost = (ClientConfigurationHost)this._configSystem.Host;
			this._configRoot = this._configSystem.Root;
			this._configRoot.ConfigRemoved += this.OnConfigRemoved;
			this._isAppConfigHttp = this._configHost.IsAppConfigHttp;
			string schemeDelimiter = Uri.SchemeDelimiter;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00008AAA File Offset: 0x00006CAA
		private bool IsSectionUsedInInit(string configKey)
		{
			return configKey == "system.diagnostics" || (this._isAppConfigHttp && configKey.StartsWith("system.net/", StringComparison.Ordinal));
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00008AD1 File Offset: 0x00006CD1
		private bool DoesSectionOnlyUseMachineConfig(string configKey)
		{
			return this._isAppConfigHttp && configKey.StartsWith("system.net/", StringComparison.Ordinal);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00008AEC File Offset: 0x00006CEC
		private void EnsureInit(string configKey)
		{
			bool flag = false;
			lock (this)
			{
				if (!this._isUserConfigInited)
				{
					if (!this._isInitInProgress)
					{
						this._isInitInProgress = true;
						flag = true;
					}
					else if (!this.IsSectionUsedInInit(configKey))
					{
						Monitor.Wait(this);
					}
				}
			}
			if (flag)
			{
				try
				{
					try
					{
						this._machineConfigRecord = this._configRoot.GetConfigRecord("MACHINE");
						this._machineConfigRecord.ThrowIfInitErrors();
						this._isMachineConfigInited = true;
						if (this._isAppConfigHttp)
						{
							ConfigurationManagerHelperFactory.Instance.EnsureNetConfigLoaded();
						}
						this._configHost.RefreshConfigPaths();
						string text;
						if (this._configHost.HasLocalConfig)
						{
							text = "MACHINE/EXE/ROAMING_USER/LOCAL_USER";
						}
						else if (this._configHost.HasRoamingConfig)
						{
							text = "MACHINE/EXE/ROAMING_USER";
						}
						else
						{
							text = "MACHINE/EXE";
						}
						this._completeConfigRecord = this._configRoot.GetConfigRecord(text);
						this._completeConfigRecord.ThrowIfInitErrors();
						this._isUserConfigInited = true;
					}
					catch (Exception ex)
					{
						this._initError = new ConfigurationErrorsException(SR.GetString("Config_client_config_init_error"), ex);
						throw this._initError;
					}
				}
				catch
				{
					ConfigurationManager.SetInitError(this._initError);
					this._isMachineConfigInited = true;
					this._isUserConfigInited = true;
					throw;
				}
				finally
				{
					lock (this)
					{
						try
						{
							ConfigurationManager.CompleteConfigInit();
							this._isInitInProgress = false;
						}
						finally
						{
							Monitor.PulseAll(this);
						}
					}
				}
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00008C9C File Offset: 0x00006E9C
		private void PrepareClientConfigSystem(string sectionName)
		{
			if (!this._isUserConfigInited)
			{
				this.EnsureInit(sectionName);
			}
			if (this._initError != null)
			{
				throw this._initError;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00008CBC File Offset: 0x00006EBC
		private void OnConfigRemoved(object sender, InternalConfigEventArgs e)
		{
			try
			{
				IInternalConfigRecord configRecord = this._configRoot.GetConfigRecord(this._completeConfigRecord.ConfigPath);
				this._completeConfigRecord = configRecord;
				this._completeConfigRecord.ThrowIfInitErrors();
			}
			catch (Exception ex)
			{
				this._initError = new ConfigurationErrorsException(SR.GetString("Config_client_config_init_error"), ex);
				ConfigurationManager.SetInitError(this._initError);
				throw this._initError;
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00008D30 File Offset: 0x00006F30
		object IInternalConfigSystem.GetSection(string sectionName)
		{
			this.PrepareClientConfigSystem(sectionName);
			IInternalConfigRecord internalConfigRecord = null;
			if (this.DoesSectionOnlyUseMachineConfig(sectionName))
			{
				if (this._isMachineConfigInited)
				{
					internalConfigRecord = this._machineConfigRecord;
				}
			}
			else if (this._isUserConfigInited)
			{
				internalConfigRecord = this._completeConfigRecord;
			}
			if (internalConfigRecord != null)
			{
				return internalConfigRecord.GetSection(sectionName);
			}
			return null;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00008D7B File Offset: 0x00006F7B
		void IInternalConfigSystem.RefreshConfig(string sectionName)
		{
			this.PrepareClientConfigSystem(sectionName);
			if (this._isMachineConfigInited)
			{
				this._machineConfigRecord.RefreshSection(sectionName);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000871A File Offset: 0x0000691A
		bool IInternalConfigSystem.SupportsUserConfig
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400015E RID: 350
		private const string SystemDiagnosticsConfigKey = "system.diagnostics";

		// Token: 0x0400015F RID: 351
		private const string SystemNetGroupKey = "system.net/";

		// Token: 0x04000160 RID: 352
		private IConfigSystem _configSystem;

		// Token: 0x04000161 RID: 353
		private IInternalConfigRoot _configRoot;

		// Token: 0x04000162 RID: 354
		private ClientConfigurationHost _configHost;

		// Token: 0x04000163 RID: 355
		private IInternalConfigRecord _machineConfigRecord;

		// Token: 0x04000164 RID: 356
		private IInternalConfigRecord _completeConfigRecord;

		// Token: 0x04000165 RID: 357
		private Exception _initError;

		// Token: 0x04000166 RID: 358
		private bool _isInitInProgress;

		// Token: 0x04000167 RID: 359
		private bool _isMachineConfigInited;

		// Token: 0x04000168 RID: 360
		private bool _isUserConfigInited;

		// Token: 0x04000169 RID: 361
		private bool _isAppConfigHttp;
	}
}
