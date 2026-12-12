using System;
using System.Collections;
using System.Configuration.Internal;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Represents a configuration file that is applicable to a particular computer, application, or resource. This class cannot be inherited.</summary>
	// Token: 0x0200001A RID: 26
	public sealed class Configuration
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00008F40 File Offset: 0x00007140
		internal Configuration(string locationSubPath, Type typeConfigHost, params object[] hostInitConfigurationParams)
		{
			this._typeConfigHost = typeConfigHost;
			this._hostInitConfigurationParams = hostInitConfigurationParams;
			this._configRoot = new InternalConfigRoot(this);
			IInternalConfigHost internalConfigHost = (IInternalConfigHost)TypeUtil.CreateInstanceWithReflectionPermission(typeConfigHost);
			IInternalConfigHost internalConfigHost2 = new UpdateConfigHost(internalConfigHost);
			((IInternalConfigRoot)this._configRoot).Init(internalConfigHost2, true);
			string text;
			string text2;
			internalConfigHost.InitForConfiguration(ref locationSubPath, out text, out text2, this._configRoot, hostInitConfigurationParams);
			if (!string.IsNullOrEmpty(locationSubPath) && !internalConfigHost2.SupportsLocation)
			{
				throw ExceptionUtil.UnexpectedError("Configuration::ctor");
			}
			if (string.IsNullOrEmpty(locationSubPath) != string.IsNullOrEmpty(text2))
			{
				throw ExceptionUtil.UnexpectedError("Configuration::ctor");
			}
			this._configRecord = (MgmtConfigurationRecord)this._configRoot.GetConfigRecord(text);
			if (!string.IsNullOrEmpty(locationSubPath))
			{
				this._configRecord = MgmtConfigurationRecord.Create(this._configRoot, this._configRecord, text2, locationSubPath);
			}
			this._configRecord.ThrowIfInitErrors();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00009017 File Offset: 0x00007217
		internal Configuration OpenLocationConfiguration(string locationSubPath)
		{
			return new Configuration(locationSubPath, this._typeConfigHost, this._hostInitConfigurationParams);
		}

		/// <summary>Gets the <see cref="T:System.Configuration.AppSettingsSection" /> object configuration section that applies to this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>An <see cref="T:System.Configuration.AppSettingsSection" /> object representing the <see langword="appSettings" /> configuration section that applies to this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000902B File Offset: 0x0000722B
		public AppSettingsSection AppSettings
		{
			get
			{
				return (AppSettingsSection)this.GetSection("appSettings");
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConnectionStringsSection" /> configuration-section object that applies to this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConnectionStringsSection" /> configuration-section object representing the <see langword="connectionStrings" /> configuration section that applies to this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000903D File Offset: 0x0000723D
		public ConnectionStringsSection ConnectionStrings
		{
			get
			{
				return (ConnectionStringsSection)this.GetSection("connectionStrings");
			}
		}

		/// <summary>Gets the physical path to the configuration file represented by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>The physical path to the configuration file represented by this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000904F File Offset: 0x0000724F
		public string FilePath
		{
			get
			{
				return this._configRecord.ConfigurationFilePath;
			}
		}

		/// <summary>Gets a value that indicates whether a file exists for the resource represented by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>
		///   <see langword="true" /> if there is a configuration file; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000905C File Offset: 0x0000725C
		public bool HasFile
		{
			get
			{
				return this._configRecord.HasStream;
			}
		}

		/// <summary>Gets the locations defined within this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationLocationCollection" /> containing the locations defined within this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00009069 File Offset: 0x00007269
		public ConfigurationLocationCollection Locations
		{
			get
			{
				if (this._locations == null)
				{
					this._locations = this._configRecord.GetLocationCollection(this);
				}
				return this._locations;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ContextInformation" /> object for the <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>The <see cref="T:System.Configuration.ContextInformation" /> object for the <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000908B File Offset: 0x0000728B
		public ContextInformation EvaluationContext
		{
			get
			{
				if (this._evalContext == null)
				{
					this._evalContext = new ContextInformation(this._configRecord);
				}
				return this._evalContext;
			}
		}

		/// <summary>Gets the root <see cref="T:System.Configuration.ConfigurationSectionGroup" /> for this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>The root section group for this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000090AC File Offset: 0x000072AC
		public ConfigurationSectionGroup RootSectionGroup
		{
			get
			{
				if (this._rootSectionGroup == null)
				{
					this._rootSectionGroup = new ConfigurationSectionGroup();
					this._rootSectionGroup.RootAttachToConfigurationRecord(this._configRecord);
				}
				return this._rootSectionGroup;
			}
		}

		/// <summary>Gets a collection of the sections defined by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
		/// <returns>A collection of the sections defined by this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000090D8 File Offset: 0x000072D8
		public ConfigurationSectionCollection Sections
		{
			get
			{
				return this.RootSectionGroup.Sections;
			}
		}

		/// <summary>Gets a collection of the section groups defined by this configuration.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> collection representing the collection of section groups for this <see cref="T:System.Configuration.Configuration" /> object.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000090E5 File Offset: 0x000072E5
		public ConfigurationSectionGroupCollection SectionGroups
		{
			get
			{
				return this.RootSectionGroup.SectionGroups;
			}
		}

		/// <summary>Returns the specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</summary>
		/// <param name="sectionName">The path to the section to be returned.</param>
		/// <returns>The specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
		// Token: 0x06000115 RID: 277 RVA: 0x000090F4 File Offset: 0x000072F4
		public ConfigurationSection GetSection(string sectionName)
		{
			return (ConfigurationSection)this._configRecord.GetSection(sectionName);
		}

		/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <param name="sectionGroupName">The path name of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> to return.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> specified.</returns>
		// Token: 0x06000116 RID: 278 RVA: 0x00009114 File Offset: 0x00007314
		public ConfigurationSectionGroup GetSectionGroup(string sectionGroupName)
		{
			return this._configRecord.GetSectionGroup(sectionGroupName);
		}

		/// <summary>Gets or sets a value indicating whether the configuration file has an XML namespace.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration file has an XML namespace; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000912F File Offset: 0x0000732F
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000913C File Offset: 0x0000733C
		public bool NamespaceDeclared
		{
			get
			{
				return this._configRecord.NamespacePresent;
			}
			set
			{
				this._configRecord.NamespacePresent = value;
			}
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
		/// -or-
		///  The configuration file has changed.</exception>
		// Token: 0x06000119 RID: 281 RVA: 0x0000914A File Offset: 0x0000734A
		public void Save()
		{
			this.SaveAsImpl(null, ConfigurationSaveMode.Modified, false);
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
		/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
		/// -or-
		///  The configuration file has changed.</exception>
		// Token: 0x0600011A RID: 282 RVA: 0x00009155 File Offset: 0x00007355
		public void Save(ConfigurationSaveMode saveMode)
		{
			this.SaveAsImpl(null, saveMode, false);
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
		/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
		/// <param name="forceSaveAll">
		///   <see langword="true" /> to save even if the configuration was not modified; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
		/// -or-
		///  The configuration file has changed.</exception>
		// Token: 0x0600011B RID: 283 RVA: 0x00009160 File Offset: 0x00007360
		public void Save(ConfigurationSaveMode saveMode, bool forceSaveAll)
		{
			this.SaveAsImpl(null, saveMode, forceSaveAll);
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the specified XML configuration file.</summary>
		/// <param name="filename">The path and file name to save the configuration file to.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
		/// -or-
		///  The configuration file has changed.</exception>
		// Token: 0x0600011C RID: 284 RVA: 0x0000916B File Offset: 0x0000736B
		public void SaveAs(string filename)
		{
			this.SaveAs(filename, ConfigurationSaveMode.Modified, false);
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the specified XML configuration file.</summary>
		/// <param name="filename">The path and file name to save the configuration file to.</param>
		/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
		/// -or-
		///  The configuration file has changed.</exception>
		// Token: 0x0600011D RID: 285 RVA: 0x00009176 File Offset: 0x00007376
		public void SaveAs(string filename, ConfigurationSaveMode saveMode)
		{
			this.SaveAs(filename, saveMode, false);
		}

		/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the specified XML configuration file.</summary>
		/// <param name="filename">The path and file name to save the configuration file to.</param>
		/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
		/// <param name="forceSaveAll">
		///   <see langword="true" /> to save even if the configuration was not modified; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="filename" /> is null or an empty string ("").</exception>
		// Token: 0x0600011E RID: 286 RVA: 0x00009181 File Offset: 0x00007381
		public void SaveAs(string filename, ConfigurationSaveMode saveMode, bool forceSaveAll)
		{
			if (string.IsNullOrEmpty(filename))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("filename");
			}
			this.SaveAsImpl(filename, saveMode, forceSaveAll);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000919F File Offset: 0x0000739F
		private void SaveAsImpl(string filename, ConfigurationSaveMode saveMode, bool forceSaveAll)
		{
			if (string.IsNullOrEmpty(filename))
			{
				filename = null;
			}
			else
			{
				filename = Path.GetFullPath(filename);
			}
			if (forceSaveAll)
			{
				this.ForceGroupsRecursive(this.RootSectionGroup);
			}
			this._configRecord.SaveAs(filename, saveMode, forceSaveAll);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000091D4 File Offset: 0x000073D4
		private void ForceGroupsRecursive(ConfigurationSectionGroup group)
		{
			foreach (object obj in group.Sections)
			{
				ConfigurationSection configurationSection = (ConfigurationSection)obj;
				ConfigurationSection configurationSection2 = group.Sections[configurationSection.SectionInformation.Name];
			}
			foreach (object obj2 in group.SectionGroups)
			{
				ConfigurationSectionGroup configurationSectionGroup = (ConfigurationSectionGroup)obj2;
				this.ForceGroupsRecursive(group.SectionGroups[configurationSectionGroup.Name]);
			}
		}

		/// <summary>Specifies a function delegate that is used to transform type strings in configuration files.</summary>
		/// <returns>A delegate that transforms type strings. The default value is <see langword="null" />.</returns>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000929C File Offset: 0x0000749C
		// (set) Token: 0x06000122 RID: 290 RVA: 0x000092A4 File Offset: 0x000074A4
		public Func<string, string> TypeStringTransformer
		{
			get
			{
				return this._TypeStringTransformer;
			}
			[ConfigurationPermission(SecurityAction.Demand, Unrestricted = true)]
			set
			{
				if (this._TypeStringTransformer != value)
				{
					this._TypeStringTransformerIsSet = value != null;
					this._TypeStringTransformer = value;
				}
			}
		}

		/// <summary>Specifies a function delegate that is used to transform assembly strings in configuration files.</summary>
		/// <returns>A delegate that transforms type strings. The default value is <see langword="null" />.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000123 RID: 291 RVA: 0x000092C5 File Offset: 0x000074C5
		// (set) Token: 0x06000124 RID: 292 RVA: 0x000092CD File Offset: 0x000074CD
		public Func<string, string> AssemblyStringTransformer
		{
			get
			{
				return this._AssemblyStringTransformer;
			}
			[ConfigurationPermission(SecurityAction.Demand, Unrestricted = true)]
			set
			{
				if (this._AssemblyStringTransformer != value)
				{
					this._AssemblyStringTransformerIsSet = value != null;
					this._AssemblyStringTransformer = value;
				}
			}
		}

		/// <summary>Specifies the targeted version of the .NET Framework when a version earlier than the current one is targeted.</summary>
		/// <returns>The name of the targeted version of the .NET Framework. The default value is <see langword="null" />, which indicates that the current version is targeted.</returns>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000092EE File Offset: 0x000074EE
		// (set) Token: 0x06000126 RID: 294 RVA: 0x000092F6 File Offset: 0x000074F6
		public FrameworkName TargetFramework
		{
			get
			{
				return this._TargetFramework;
			}
			[ConfigurationPermission(SecurityAction.Demand, Unrestricted = true)]
			set
			{
				this._TargetFramework = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000127 RID: 295 RVA: 0x000092FF File Offset: 0x000074FF
		internal bool TypeStringTransformerIsSet
		{
			get
			{
				return this._TypeStringTransformerIsSet;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00009307 File Offset: 0x00007507
		internal bool AssemblyStringTransformerIsSet
		{
			get
			{
				return this._AssemblyStringTransformerIsSet;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000930F File Offset: 0x0000750F
		internal Stack SectionsStack
		{
			get
			{
				if (this._SectionsStack == null)
				{
					this._SectionsStack = new Stack();
				}
				return this._SectionsStack;
			}
		}

		// Token: 0x0400016C RID: 364
		private Type _typeConfigHost;

		// Token: 0x0400016D RID: 365
		private object[] _hostInitConfigurationParams;

		// Token: 0x0400016E RID: 366
		private InternalConfigRoot _configRoot;

		// Token: 0x0400016F RID: 367
		private MgmtConfigurationRecord _configRecord;

		// Token: 0x04000170 RID: 368
		private ConfigurationSectionGroup _rootSectionGroup;

		// Token: 0x04000171 RID: 369
		private ConfigurationLocationCollection _locations;

		// Token: 0x04000172 RID: 370
		private ContextInformation _evalContext;

		// Token: 0x04000173 RID: 371
		private Func<string, string> _TypeStringTransformer;

		// Token: 0x04000174 RID: 372
		private Func<string, string> _AssemblyStringTransformer;

		// Token: 0x04000175 RID: 373
		private bool _TypeStringTransformerIsSet;

		// Token: 0x04000176 RID: 374
		private bool _AssemblyStringTransformerIsSet;

		// Token: 0x04000177 RID: 375
		private FrameworkName _TargetFramework;

		// Token: 0x04000178 RID: 376
		private Stack _SectionsStack;
	}
}
