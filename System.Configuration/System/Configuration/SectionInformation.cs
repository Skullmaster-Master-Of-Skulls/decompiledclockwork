using System;
using System.Configuration.Internal;

namespace System.Configuration
{
	/// <summary>Contains metadata about an individual section within the configuration hierarchy. This class cannot be inherited.</summary>
	// Token: 0x02000087 RID: 135
	public sealed class SectionInformation
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x0001A690 File Offset: 0x00018890
		internal SectionInformation(ConfigurationSection associatedConfigurationSection)
		{
			this._configKey = string.Empty;
			this._group = string.Empty;
			this._name = string.Empty;
			this._configurationSection = associatedConfigurationSection;
			this._allowDefinition = ConfigurationAllowDefinition.Everywhere;
			this._allowExeDefinition = ConfigurationAllowExeDefinition.MachineToApplication;
			this._overrideModeDefault = OverrideModeSetting.SectionDefault;
			this._overrideMode = OverrideModeSetting.LocationDefault;
			this._flags[8] = true;
			this._flags[16] = true;
			this._flags[32] = true;
			this._flags[256] = true;
			this._flags[4096] = false;
			this._modifiedFlags = default(SimpleBitVector32);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001A74B File Offset: 0x0001894B
		internal void ResetModifiedFlags()
		{
			this._modifiedFlags = default(SimpleBitVector32);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001A759 File Offset: 0x00018959
		internal bool IsModifiedFlags()
		{
			return this._modifiedFlags.Data != 0;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001A769 File Offset: 0x00018969
		internal void AttachToConfigurationRecord(MgmtConfigurationRecord configRecord, FactoryRecord factoryRecord, SectionRecord sectionRecord)
		{
			this.SetRuntimeConfigurationInformation(configRecord, factoryRecord, sectionRecord);
			this._configRecord = configRecord;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001A77C File Offset: 0x0001897C
		internal void SetRuntimeConfigurationInformation(BaseConfigurationRecord configRecord, FactoryRecord factoryRecord, SectionRecord sectionRecord)
		{
			this._flags[1] = true;
			this._configKey = factoryRecord.ConfigKey;
			this._group = factoryRecord.Group;
			this._name = factoryRecord.Name;
			this._typeName = factoryRecord.FactoryTypeName;
			this._allowDefinition = factoryRecord.AllowDefinition;
			this._allowExeDefinition = factoryRecord.AllowExeDefinition;
			this._flags[8] = factoryRecord.AllowLocation;
			this._flags[16] = factoryRecord.RestartOnExternalChanges;
			this._flags[32] = factoryRecord.RequirePermission;
			this._overrideModeDefault = factoryRecord.OverrideModeDefault;
			if (factoryRecord.IsUndeclared)
			{
				this._flags[8192] = true;
				this._flags[2] = false;
				this._flags[4] = false;
			}
			else
			{
				this._flags[8192] = false;
				this._flags[2] = configRecord.GetFactoryRecord(factoryRecord.ConfigKey, false) != null;
				this._flags[4] = configRecord.IsRootDeclaration(factoryRecord.ConfigKey, false);
			}
			this._flags[64] = sectionRecord.Locked;
			this._flags[128] = sectionRecord.LockChildren;
			this._flags[16384] = sectionRecord.LockChildrenWithoutFileInput;
			if (sectionRecord.HasFileInput)
			{
				SectionInput fileInput = sectionRecord.FileInput;
				this._flags[4194304] = fileInput.IsConfigBuilderDetermined;
				this._configBuilder = fileInput.ConfigBuilder;
				this._flags[2048] = fileInput.IsProtectionProviderDetermined;
				this._protectionProvider = fileInput.ProtectionProvider;
				SectionXmlInfo sectionXmlInfo = fileInput.SectionXmlInfo;
				this._configSource = sectionXmlInfo.ConfigSource;
				this._configSourceStreamName = sectionXmlInfo.ConfigSourceStreamName;
				this._overrideMode = sectionXmlInfo.OverrideModeSetting;
				this._flags[256] = !sectionXmlInfo.SkipInChildApps;
				this._configBuilderName = sectionXmlInfo.ConfigBuilderName;
				this._protectionProviderName = sectionXmlInfo.ProtectionProviderName;
			}
			else
			{
				this._flags[4194304] = false;
				this._configBuilder = null;
				this._flags[2048] = false;
				this._protectionProvider = null;
			}
			this._configurationSection.AssociateContext(configRecord);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001A9CC File Offset: 0x00018BCC
		internal void DetachFromConfigurationRecord()
		{
			this.RevertToParent();
			this._flags[1] = false;
			this._configRecord = null;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0001A9E8 File Offset: 0x00018BE8
		private bool IsRuntime
		{
			get
			{
				return this._flags[1] && this._configRecord == null;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001AA03 File Offset: 0x00018C03
		internal bool Attached
		{
			get
			{
				return this._flags[1];
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001AA11 File Offset: 0x00018C11
		private void VerifyDesigntime()
		{
			if (this.IsRuntime)
			{
				throw new InvalidOperationException(SR.GetString("Config_operation_not_runtime"));
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001AA2B File Offset: 0x00018C2B
		private void VerifyIsAttachedToConfigRecord()
		{
			if (this._configRecord == null)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_when_not_attached"));
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001AA48 File Offset: 0x00018C48
		internal void VerifyIsEditable()
		{
			this.VerifyDesigntime();
			if (this.IsLocked)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_when_locked"));
			}
			if (this._flags[512])
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_parentsection"));
			}
			if (!this._flags[8] && this._configRecord != null && this._configRecord.IsLocationConfig)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_when_location_locked"));
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001AAC8 File Offset: 0x00018CC8
		private void VerifyNotParentSection()
		{
			if (this._flags[512])
			{
				throw new InvalidOperationException(SR.GetString("Config_configsection_parentnotvalid"));
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001AAEC File Offset: 0x00018CEC
		private void VerifySupportsLocation()
		{
			if (this._configRecord != null && !this._configRecord.RecordSupportsLocation)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_locationattriubtes"));
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001AB14 File Offset: 0x00018D14
		internal void VerifyIsEditableFactory()
		{
			if (this._configRecord != null && this._configRecord.IsLocationConfig)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_in_location_config"));
			}
			if (BaseConfigurationRecord.IsImplicitSection(this.ConfigKey))
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_when_it_is_implicit"));
			}
			if (this._flags[8192])
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsection_when_it_is_undeclared"));
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0001AB85 File Offset: 0x00018D85
		internal string ConfigKey
		{
			get
			{
				return this._configKey;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001AB8D File Offset: 0x00018D8D
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001AB9F File Offset: 0x00018D9F
		internal bool Removed
		{
			get
			{
				return this._flags[1024];
			}
			set
			{
				this._flags[1024] = value;
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001ABB4 File Offset: 0x00018DB4
		private FactoryRecord FindParentFactoryRecord(bool permitErrors)
		{
			FactoryRecord factoryRecord = null;
			if (this._configRecord != null && !this._configRecord.Parent.IsRootConfig)
			{
				factoryRecord = this._configRecord.Parent.FindFactoryRecord(this._configKey, permitErrors);
			}
			return factoryRecord;
		}

		/// <summary>Gets the name of the associated configuration section.</summary>
		/// <returns>The name of the associated <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001AB85 File Offset: 0x00018D85
		public string SectionName
		{
			get
			{
				return this._configKey;
			}
		}

		/// <summary>Gets the name of the associated configuration section.</summary>
		/// <returns>The complete name of the configuration section.</returns>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001ABF6 File Offset: 0x00018DF6
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets or sets a value that indicates where in the configuration file hierarchy the associated configuration section can be defined.</summary>
		/// <returns>A value that indicates where in the configuration file hierarchy the associated <see cref="T:System.Configuration.ConfigurationSection" /> object can be declared.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001ABFE File Offset: 0x00018DFE
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001AC08 File Offset: 0x00018E08
		public ConfigurationAllowDefinition AllowDefinition
		{
			get
			{
				return this._allowDefinition;
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null && factoryRecord.AllowDefinition != value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
				}
				this._allowDefinition = value;
				this._modifiedFlags[131072] = true;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001AC6C File Offset: 0x00018E6C
		internal bool AllowDefinitionModified
		{
			get
			{
				return this._modifiedFlags[131072];
			}
		}

		/// <summary>Gets or sets a value that indicates where in the configuration file hierarchy the associated configuration section can be declared.</summary>
		/// <returns>A value that indicates where in the configuration file hierarchy the associated <see cref="T:System.Configuration.ConfigurationSection" /> object can be declared for .exe files.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001AC7E File Offset: 0x00018E7E
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001AC88 File Offset: 0x00018E88
		public ConfigurationAllowExeDefinition AllowExeDefinition
		{
			get
			{
				return this._allowExeDefinition;
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null && factoryRecord.AllowExeDefinition != value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
				}
				this._allowExeDefinition = value;
				this._modifiedFlags[65536] = true;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001ACEC File Offset: 0x00018EEC
		internal bool AllowExeDefinitionModified
		{
			get
			{
				return this._modifiedFlags[65536];
			}
		}

		/// <summary>Gets or sets a value that specifies the default override behavior of a configuration section by child configuration files.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.OverrideMode" /> enumeration values.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The override behavior is specified in a parent configuration section.</exception>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0001ACFE File Offset: 0x00018EFE
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x0001AD0C File Offset: 0x00018F0C
		public OverrideMode OverrideModeDefault
		{
			get
			{
				return this._overrideModeDefault.OverrideMode;
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null && factoryRecord.OverrideModeDefault.OverrideMode != value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
				}
				if (value == OverrideMode.Inherit)
				{
					value = OverrideMode.Allow;
				}
				this._overrideModeDefault.OverrideMode = value;
				this._modifiedFlags[1048576] = true;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001AD83 File Offset: 0x00018F83
		internal OverrideModeSetting OverrideModeDefaultSetting
		{
			get
			{
				return this._overrideModeDefault;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001AD8B File Offset: 0x00018F8B
		internal bool OverrideModeDefaultModified
		{
			get
			{
				return this._modifiedFlags[1048576];
			}
		}

		/// <summary>Gets or sets a value that indicates whether the configuration section allows the <see langword="location" /> attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="location" /> attribute is allowed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0001AD9D File Offset: 0x00018F9D
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0001ADAC File Offset: 0x00018FAC
		public bool AllowLocation
		{
			get
			{
				return this._flags[8];
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null && factoryRecord.AllowLocation != value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
				}
				this._flags[8] = value;
				this._modifiedFlags[8] = true;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001AE12 File Offset: 0x00019012
		internal bool AllowLocationModified
		{
			get
			{
				return this._modifiedFlags[8];
			}
		}

		/// <summary>Gets or sets a value that indicates whether the associated configuration section can be overridden by lower-level configuration files.</summary>
		/// <returns>
		///   <see langword="true" /> if the section can be overridden; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001AE20 File Offset: 0x00019020
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x0001AE2D File Offset: 0x0001902D
		public bool AllowOverride
		{
			get
			{
				return this._overrideMode.AllowOverride;
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifySupportsLocation();
				this._overrideMode.AllowOverride = value;
				this._modifiedFlags[2097152] = true;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.OverrideMode" /> enumeration value that specifies whether the associated configuration section can be overridden by child configuration files.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.OverrideMode" /> enumeration values.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">An attempt was made to change both the <see cref="P:System.Configuration.SectionInformation.AllowOverride" /> and <see cref="P:System.Configuration.SectionInformation.OverrideMode" /> properties, which is not supported for compatibility reasons.</exception>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001AE58 File Offset: 0x00019058
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0001AE68 File Offset: 0x00019068
		public OverrideMode OverrideMode
		{
			get
			{
				return this._overrideMode.OverrideMode;
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifySupportsLocation();
				this._overrideMode.OverrideMode = value;
				this._modifiedFlags[2097152] = true;
				switch (value)
				{
				case OverrideMode.Inherit:
					this._flags[128] = this._flags[16384];
					return;
				case OverrideMode.Allow:
					this._flags[128] = false;
					return;
				case OverrideMode.Deny:
					this._flags[128] = true;
					return;
				default:
					return;
				}
			}
		}

		/// <summary>Gets the override behavior of a configuration section that is in turn based on whether child configuration files can lock the configuration section.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.OverrideMode" /> enumeration values.</returns>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001AEF5 File Offset: 0x000190F5
		public OverrideMode OverrideModeEffective
		{
			get
			{
				if (!this._flags[128])
				{
					return OverrideMode.Allow;
				}
				return OverrideMode.Deny;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001AF0C File Offset: 0x0001910C
		internal OverrideModeSetting OverrideModeSetting
		{
			get
			{
				return this._overrideMode;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001AF14 File Offset: 0x00019114
		internal bool LocationAttributesAreDefault
		{
			get
			{
				return this._overrideMode.IsDefaultForLocationTag && this._flags[256];
			}
		}

		/// <summary>Gets or sets the name of the include file in which the associated configuration section is defined, if such a file exists.</summary>
		/// <returns>The name of the include file in which the associated <see cref="T:System.Configuration.ConfigurationSection" /> is defined, if such a file exists; otherwise, an empty string ("").</returns>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0001AF35 File Offset: 0x00019135
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0001AF4C File Offset: 0x0001914C
		public string ConfigSource
		{
			get
			{
				if (this._configSource != null)
				{
					return this._configSource;
				}
				return string.Empty;
			}
			set
			{
				this.VerifyIsEditable();
				string text;
				if (!string.IsNullOrEmpty(value))
				{
					text = BaseConfigurationRecord.NormalizeConfigSource(value, null);
				}
				else
				{
					text = null;
				}
				if (text == this._configSource)
				{
					return;
				}
				if (this._configRecord != null)
				{
					this._configRecord.ChangeConfigSource(this, this._configSource, this._configSourceStreamName, text);
				}
				this._configSource = text;
				this._modifiedFlags[262144] = true;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001AFBB File Offset: 0x000191BB
		internal bool ConfigSourceModified
		{
			get
			{
				return this._modifiedFlags[262144];
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001AFCD File Offset: 0x000191CD
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001AFD5 File Offset: 0x000191D5
		internal string ConfigSourceStreamName
		{
			get
			{
				return this._configSourceStreamName;
			}
			set
			{
				this._configSourceStreamName = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the settings that are specified in the associated configuration section are inherited by applications that reside in a subdirectory of the relevant application.</summary>
		/// <returns>
		///   <see langword="true" /> if the settings specified in this <see cref="T:System.Configuration.ConfigurationSection" /> object are inherited by child applications; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001AFDE File Offset: 0x000191DE
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0001AFF0 File Offset: 0x000191F0
		public bool InheritInChildApplications
		{
			get
			{
				return this._flags[256];
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifySupportsLocation();
				this._flags[256] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the associated configuration section is declared in the configuration file.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationSection" /> is declared in the configuration file; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001B00F File Offset: 0x0001920F
		public bool IsDeclared
		{
			get
			{
				this.VerifyNotParentSection();
				return this._flags[2];
			}
		}

		/// <summary>Gets a value that indicates whether the configuration section must be declared in the configuration file.</summary>
		/// <returns>
		///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationSection" /> object must be declared in the configuration file; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001B023 File Offset: 0x00019223
		public bool IsDeclarationRequired
		{
			get
			{
				this.VerifyNotParentSection();
				return this._flags[4];
			}
		}

		/// <summary>Forces the associated configuration section to appear in the configuration file.</summary>
		// Token: 0x06000541 RID: 1345 RVA: 0x0001B037 File Offset: 0x00019237
		public void ForceDeclaration()
		{
			this.ForceDeclaration(true);
		}

		/// <summary>Forces the associated configuration section to appear in the configuration file, or removes an existing section from the configuration file.</summary>
		/// <param name="force">
		///   <see langword="true" /> if the associated section should be written in the configuration file; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="force" /> is <see langword="true" /> and the associated section cannot be exported to the child configuration file, or it is undeclared.</exception>
		// Token: 0x06000542 RID: 1346 RVA: 0x0001B040 File Offset: 0x00019240
		public void ForceDeclaration(bool force)
		{
			this.VerifyIsEditable();
			if (force || !this._flags[4])
			{
				if (force && BaseConfigurationRecord.IsImplicitSection(this.SectionName))
				{
					throw new ConfigurationErrorsException(SR.GetString("Cannot_declare_or_remove_implicit_section"));
				}
				if (force && this._flags[8192])
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_cannot_edit_configurationsection_when_it_is_undeclared"));
				}
				this._flags[2] = force;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001B0B6 File Offset: 0x000192B6
		private bool IsDefinitionAllowed
		{
			get
			{
				return this._configRecord == null || this._configRecord.IsDefinitionAllowed(this._allowDefinition, this._allowExeDefinition);
			}
		}

		/// <summary>Gets a value that indicates whether the associated configuration section is locked.</summary>
		/// <returns>
		///   <see langword="true" /> if the section is locked; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001B0D9 File Offset: 0x000192D9
		public bool IsLocked
		{
			get
			{
				return this._flags[64] || !this.IsDefinitionAllowed || this._configurationSection.ElementInformation.IsLocked;
			}
		}

		/// <summary>Gets a value that indicates whether the associated configuration section is protected.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationSection" /> is protected; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001B104 File Offset: 0x00019304
		public bool IsProtected
		{
			get
			{
				return this.ProtectionProvider != null;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001B10F File Offset: 0x0001930F
		internal string ConfigBuilderName
		{
			get
			{
				return this._configBuilderName;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationBuilder" /> object for this configuration section.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationBuilder" /> object for this configuration section.</returns>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001B118 File Offset: 0x00019318
		public ConfigurationBuilder ConfigurationBuilder
		{
			get
			{
				if (!this._flags[4194304] && this._configRecord != null)
				{
					this._configBuilder = this._configRecord.GetConfigBuilderFromName(this._configBuilderName);
					this._flags[4194304] = true;
				}
				return this._configBuilder;
			}
		}

		/// <summary>Gets the protected configuration provider for the associated configuration section.</summary>
		/// <returns>The protected configuration provider for this <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001B170 File Offset: 0x00019370
		public ProtectedConfigurationProvider ProtectionProvider
		{
			get
			{
				if (!this._flags[2048] && this._configRecord != null)
				{
					this._protectionProvider = this._configRecord.GetProtectionProviderFromName(this._protectionProviderName, false);
					this._flags[2048] = true;
				}
				return this._protectionProvider;
			}
		}

		/// <summary>Marks a configuration section for protection.</summary>
		/// <param name="protectionProvider">The name of the protection provider to use.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Configuration.SectionInformation.AllowLocation" /> property is set to <see langword="false" />.  
		/// -or-
		///  The target section is already a protected data section.</exception>
		// Token: 0x06000549 RID: 1353 RVA: 0x0001B1C8 File Offset: 0x000193C8
		public void ProtectSection(string protectionProvider)
		{
			this.VerifyIsEditable();
			if (!this.AllowLocation || this._configKey == "configProtectedData")
			{
				throw new InvalidOperationException(SR.GetString("Config_not_allowed_to_encrypt_this_section"));
			}
			if (this._configRecord != null)
			{
				if (string.IsNullOrEmpty(protectionProvider))
				{
					protectionProvider = this._configRecord.DefaultProviderName;
				}
				ProtectedConfigurationProvider protectionProviderFromName = this._configRecord.GetProtectionProviderFromName(protectionProvider, true);
				this._protectionProviderName = protectionProvider;
				this._protectionProvider = protectionProviderFromName;
				this._flags[2048] = true;
				this._modifiedFlags[524288] = true;
				return;
			}
			throw new InvalidOperationException(SR.GetString("Must_add_to_config_before_protecting_it"));
		}

		/// <summary>Removes the protected configuration encryption from the associated configuration section.</summary>
		// Token: 0x0600054A RID: 1354 RVA: 0x0001B274 File Offset: 0x00019474
		public void UnprotectSection()
		{
			this.VerifyIsEditable();
			this._protectionProvider = null;
			this._protectionProviderName = null;
			this._flags[2048] = true;
			this._modifiedFlags[524288] = true;
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001B2AC File Offset: 0x000194AC
		internal string ProtectionProviderName
		{
			get
			{
				return this._protectionProviderName;
			}
		}

		/// <summary>Gets or sets a value that specifies whether a change in an external configuration include file requires an application restart.</summary>
		/// <returns>
		///   <see langword="true" /> if a change in an external configuration include file requires an application restart; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0001B2B4 File Offset: 0x000194B4
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0001B2C4 File Offset: 0x000194C4
		public bool RestartOnExternalChanges
		{
			get
			{
				return this._flags[16];
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null && factoryRecord.RestartOnExternalChanges != value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
				}
				this._flags[16] = value;
				this._modifiedFlags[16] = true;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001B32C File Offset: 0x0001952C
		internal bool RestartOnExternalChangesModified
		{
			get
			{
				return this._modifiedFlags[16];
			}
		}

		/// <summary>Gets a value that indicates whether the associated configuration section requires access permissions.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="requirePermission" /> attribute is set to <see langword="true" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001B33B File Offset: 0x0001953B
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001B34C File Offset: 0x0001954C
		public bool RequirePermission
		{
			get
			{
				return this._flags[32];
			}
			set
			{
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null && factoryRecord.RequirePermission != value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
				}
				this._flags[32] = value;
				this._modifiedFlags[32] = true;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001B3B4 File Offset: 0x000195B4
		internal bool RequirePermissionModified
		{
			get
			{
				return this._modifiedFlags[32];
			}
		}

		/// <summary>Gets or sets the section class name.</summary>
		/// <returns>The name of the class that is associated with this <see cref="T:System.Configuration.ConfigurationSection" /> section.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value is <see langword="null" /> or an empty string ("").</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001B3C3 File Offset: 0x000195C3
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x0001B3CC File Offset: 0x000195CC
		public string Type
		{
			get
			{
				return this._typeName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw ExceptionUtil.PropertyNullOrEmpty("Type");
				}
				this.VerifyIsEditable();
				this.VerifyIsEditableFactory();
				FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
				if (factoryRecord != null)
				{
					IInternalConfigHost internalConfigHost = null;
					if (this._configRecord != null)
					{
						internalConfigHost = this._configRecord.Host;
					}
					if (!factoryRecord.IsEquivalentType(internalConfigHost, value))
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
					}
				}
				this._typeName = value;
			}
		}

		/// <summary>Gets the configuration section that contains the configuration section associated with this object.</summary>
		/// <returns>The configuration section that contains the <see cref="T:System.Configuration.ConfigurationSection" /> that is associated with this <see cref="T:System.Configuration.SectionInformation" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The method is invoked from a parent section.</exception>
		// Token: 0x06000554 RID: 1364 RVA: 0x0001B44C File Offset: 0x0001964C
		public ConfigurationSection GetParentSection()
		{
			this.VerifyDesigntime();
			if (this._flags[512])
			{
				throw new InvalidOperationException(SR.GetString("Config_getparentconfigurationsection_first_instance"));
			}
			ConfigurationSection configurationSection = null;
			if (this._configRecord != null)
			{
				configurationSection = this._configRecord.FindAndCloneImmediateParentSection(this._configurationSection);
				if (configurationSection != null)
				{
					configurationSection.SectionInformation._flags[512] = true;
					configurationSection.SetReadOnly();
				}
			}
			return configurationSection;
		}

		/// <summary>Returns an XML node object that represents the associated configuration-section object.</summary>
		/// <returns>The XML representation for this configuration section.</returns>
		/// <exception cref="T:System.InvalidOperationException">This configuration object is locked and cannot be edited.</exception>
		// Token: 0x06000555 RID: 1365 RVA: 0x0001B4BD File Offset: 0x000196BD
		public string GetRawXml()
		{
			this.VerifyDesigntime();
			this.VerifyNotParentSection();
			if (this.RawXml != null)
			{
				return this.RawXml;
			}
			if (this._configRecord != null)
			{
				return this._configRecord.GetRawXml(this._configKey);
			}
			return null;
		}

		/// <summary>Sets the object to an XML representation of the associated configuration section within the configuration file.</summary>
		/// <param name="rawXml">The XML to use.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="rawXml" /> is <see langword="null" />.</exception>
		// Token: 0x06000556 RID: 1366 RVA: 0x0001B4F5 File Offset: 0x000196F5
		public void SetRawXml(string rawXml)
		{
			this.VerifyIsEditable();
			if (this._configRecord != null)
			{
				this._configRecord.SetRawXml(this._configurationSection, rawXml);
				return;
			}
			this.RawXml = (string.IsNullOrEmpty(rawXml) ? null : rawXml);
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0001B52A File Offset: 0x0001972A
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x0001B532 File Offset: 0x00019732
		internal string RawXml
		{
			get
			{
				return this._rawXml;
			}
			set
			{
				this._rawXml = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the associated configuration section will be saved even if it has not been modified.</summary>
		/// <returns>
		///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationSection" /> object will be saved even if it has not been modified; otherwise, <see langword="false" />. The default is <see langword="false" />.  
		///
		///  If the configuration file is saved (even if there are no modifications), ASP.NET restarts the application.</returns>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001B53B File Offset: 0x0001973B
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x0001B54D File Offset: 0x0001974D
		public bool ForceSave
		{
			get
			{
				return this._flags[4096];
			}
			set
			{
				this.VerifyIsEditable();
				this._flags[4096] = value;
			}
		}

		/// <summary>Causes the associated configuration section to inherit all its values from the parent section.</summary>
		/// <exception cref="T:System.InvalidOperationException">This method cannot be called outside editing mode.</exception>
		// Token: 0x0600055B RID: 1371 RVA: 0x0001B566 File Offset: 0x00019766
		public void RevertToParent()
		{
			this.VerifyIsEditable();
			this.VerifyIsAttachedToConfigRecord();
			this._configRecord.RevertToParent(this._configurationSection);
		}

		// Token: 0x040002E7 RID: 743
		private const int Flag_Attached = 1;

		// Token: 0x040002E8 RID: 744
		private const int Flag_Declared = 2;

		// Token: 0x040002E9 RID: 745
		private const int Flag_DeclarationRequired = 4;

		// Token: 0x040002EA RID: 746
		private const int Flag_AllowLocation = 8;

		// Token: 0x040002EB RID: 747
		private const int Flag_RestartOnExternalChanges = 16;

		// Token: 0x040002EC RID: 748
		private const int Flag_RequirePermission = 32;

		// Token: 0x040002ED RID: 749
		private const int Flag_LocationLocked = 64;

		// Token: 0x040002EE RID: 750
		private const int Flag_ChildrenLocked = 128;

		// Token: 0x040002EF RID: 751
		private const int Flag_InheritInChildApps = 256;

		// Token: 0x040002F0 RID: 752
		private const int Flag_IsParentSection = 512;

		// Token: 0x040002F1 RID: 753
		private const int Flag_Removed = 1024;

		// Token: 0x040002F2 RID: 754
		private const int Flag_ProtectionProviderDetermined = 2048;

		// Token: 0x040002F3 RID: 755
		private const int Flag_ForceSave = 4096;

		// Token: 0x040002F4 RID: 756
		private const int Flag_IsUndeclared = 8192;

		// Token: 0x040002F5 RID: 757
		private const int Flag_ChildrenLockWithoutFileInput = 16384;

		// Token: 0x040002F6 RID: 758
		private const int Flag_AllowExeDefinitionModified = 65536;

		// Token: 0x040002F7 RID: 759
		private const int Flag_AllowDefinitionModified = 131072;

		// Token: 0x040002F8 RID: 760
		private const int Flag_ConfigSourceModified = 262144;

		// Token: 0x040002F9 RID: 761
		private const int Flag_ProtectionProviderModified = 524288;

		// Token: 0x040002FA RID: 762
		private const int Flag_OverrideModeDefaultModified = 1048576;

		// Token: 0x040002FB RID: 763
		private const int Flag_OverrideModeModified = 2097152;

		// Token: 0x040002FC RID: 764
		private const int Flag_ConfigBuilderDetermined = 4194304;

		// Token: 0x040002FD RID: 765
		private const int Flag_ConfigBuilderModified = 8388608;

		// Token: 0x040002FE RID: 766
		private ConfigurationSection _configurationSection;

		// Token: 0x040002FF RID: 767
		private SafeBitVector32 _flags;

		// Token: 0x04000300 RID: 768
		private SimpleBitVector32 _modifiedFlags;

		// Token: 0x04000301 RID: 769
		private ConfigurationAllowDefinition _allowDefinition;

		// Token: 0x04000302 RID: 770
		private ConfigurationAllowExeDefinition _allowExeDefinition;

		// Token: 0x04000303 RID: 771
		private MgmtConfigurationRecord _configRecord;

		// Token: 0x04000304 RID: 772
		private string _configKey;

		// Token: 0x04000305 RID: 773
		private string _group;

		// Token: 0x04000306 RID: 774
		private string _name;

		// Token: 0x04000307 RID: 775
		private string _typeName;

		// Token: 0x04000308 RID: 776
		private string _rawXml;

		// Token: 0x04000309 RID: 777
		private string _configSource;

		// Token: 0x0400030A RID: 778
		private string _configSourceStreamName;

		// Token: 0x0400030B RID: 779
		private ProtectedConfigurationProvider _protectionProvider;

		// Token: 0x0400030C RID: 780
		private string _protectionProviderName;

		// Token: 0x0400030D RID: 781
		private ConfigurationBuilder _configBuilder;

		// Token: 0x0400030E RID: 782
		private string _configBuilderName;

		// Token: 0x0400030F RID: 783
		private OverrideModeSetting _overrideModeDefault;

		// Token: 0x04000310 RID: 784
		private OverrideModeSetting _overrideMode;
	}
}
