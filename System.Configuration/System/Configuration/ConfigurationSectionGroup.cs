using System;
using System.Runtime.Versioning;

namespace System.Configuration
{
	/// <summary>Represents a group of related sections within a configuration file.</summary>
	// Token: 0x0200003A RID: 58
	public class ConfigurationSectionGroup
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x00011AF8 File Offset: 0x0000FCF8
		internal void AttachToConfigurationRecord(MgmtConfigurationRecord configRecord, FactoryRecord factoryRecord)
		{
			this._configRecord = configRecord;
			this._configKey = factoryRecord.ConfigKey;
			this._group = factoryRecord.Group;
			this._name = factoryRecord.Name;
			this._typeName = factoryRecord.FactoryTypeName;
			if (this._typeName != null)
			{
				FactoryRecord factoryRecord2 = null;
				if (!configRecord.Parent.IsRootConfig)
				{
					factoryRecord2 = configRecord.Parent.FindFactoryRecord(factoryRecord.ConfigKey, true);
				}
				this._declarationRequired = factoryRecord2 == null || factoryRecord2.FactoryTypeName == null;
				this._declared = configRecord.GetFactoryRecord(factoryRecord.ConfigKey, true) != null;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00011B91 File Offset: 0x0000FD91
		internal void RootAttachToConfigurationRecord(MgmtConfigurationRecord configRecord)
		{
			this._configRecord = configRecord;
			this._isRoot = true;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00011BA1 File Offset: 0x0000FDA1
		internal void DetachFromConfigurationRecord()
		{
			if (this._configSections != null)
			{
				this._configSections.DetachFromConfigurationRecord();
			}
			if (this._configSectionGroups != null)
			{
				this._configSectionGroups.DetachFromConfigurationRecord();
			}
			this._configRecord = null;
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00011BD0 File Offset: 0x0000FDD0
		internal bool Attached
		{
			get
			{
				return this._configRecord != null;
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00011BDC File Offset: 0x0000FDDC
		private FactoryRecord FindParentFactoryRecord(bool permitErrors)
		{
			FactoryRecord factoryRecord = null;
			if (this._configRecord != null && !this._configRecord.Parent.IsRootConfig)
			{
				factoryRecord = this._configRecord.Parent.FindFactoryRecord(this._configKey, permitErrors);
			}
			return factoryRecord;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00011C1E File Offset: 0x0000FE1E
		private void VerifyIsAttachedToConfigRecord()
		{
			if (this._configRecord == null)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsectiongroup_when_not_attached"));
			}
		}

		/// <summary>Gets a value that indicates whether this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object is declared.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> is declared; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00011C38 File Offset: 0x0000FE38
		public bool IsDeclared
		{
			get
			{
				return this._declared;
			}
		}

		/// <summary>Gets a value that indicates whether this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object declaration is required.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> declaration is required; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00011C40 File Offset: 0x0000FE40
		public bool IsDeclarationRequired
		{
			get
			{
				return this._declarationRequired;
			}
		}

		/// <summary>Forces the declaration for this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		// Token: 0x060002B8 RID: 696 RVA: 0x00011C48 File Offset: 0x0000FE48
		public void ForceDeclaration()
		{
			this.ForceDeclaration(true);
		}

		/// <summary>Forces the declaration for this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <param name="force">
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object must be written to the file; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object is the root section group.  
		/// -or-
		///  The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object has a location.</exception>
		// Token: 0x060002B9 RID: 697 RVA: 0x00011C54 File Offset: 0x0000FE54
		public void ForceDeclaration(bool force)
		{
			if (this._isRoot)
			{
				throw new InvalidOperationException(SR.GetString("Config_root_section_group_cannot_be_edited"));
			}
			if (this._configRecord != null && this._configRecord.IsLocationConfig)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsectiongroup_in_location_config"));
			}
			if (force || !this._declarationRequired)
			{
				this._declared = force;
			}
		}

		/// <summary>Gets the section group name associated with this <see cref="T:System.Configuration.ConfigurationSectionGroup" />.</summary>
		/// <returns>The section group name of this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</returns>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00011CB0 File Offset: 0x0000FEB0
		public string SectionGroupName
		{
			get
			{
				return this._configKey;
			}
		}

		/// <summary>Gets the name property of this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <returns>The name property of this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</returns>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00011CB8 File Offset: 0x0000FEB8
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets or sets the type for this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <returns>The type of this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object is the root section group.  
		/// -or-
		///  The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object has a location.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The section or group is already defined at another level.</exception>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00011CC0 File Offset: 0x0000FEC0
		// (set) Token: 0x060002BD RID: 701 RVA: 0x00011CC8 File Offset: 0x0000FEC8
		public string Type
		{
			get
			{
				return this._typeName;
			}
			set
			{
				if (this._isRoot)
				{
					throw new InvalidOperationException(SR.GetString("Config_root_section_group_cannot_be_edited"));
				}
				string text = value;
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				if (this._configRecord != null)
				{
					if (this._configRecord.IsLocationConfig)
					{
						throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsectiongroup_in_location_config"));
					}
					if (text != null)
					{
						FactoryRecord factoryRecord = this.FindParentFactoryRecord(false);
						if (factoryRecord != null && !factoryRecord.IsEquivalentType(this._configRecord.Host, text))
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_tag_name_already_defined", new object[] { this._configKey }));
						}
					}
				}
				this._typeName = text;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object that contains all of <see cref="T:System.Configuration.ConfigurationSection" /> objects within this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationSectionCollection" /> object that contains all the <see cref="T:System.Configuration.ConfigurationSection" /> objects within this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</returns>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00011D66 File Offset: 0x0000FF66
		public ConfigurationSectionCollection Sections
		{
			get
			{
				if (this._configSections == null)
				{
					this.VerifyIsAttachedToConfigRecord();
					this._configSections = new ConfigurationSectionCollection(this._configRecord, this);
				}
				return this._configSections;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object that contains all the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> objects that are children of this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object that contains all the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> objects that are children of this <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</returns>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00011D8E File Offset: 0x0000FF8E
		public ConfigurationSectionGroupCollection SectionGroups
		{
			get
			{
				if (this._configSectionGroups == null)
				{
					this.VerifyIsAttachedToConfigRecord();
					this._configSectionGroups = new ConfigurationSectionGroupCollection(this._configRecord, this);
				}
				return this._configSectionGroups;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00011DB6 File Offset: 0x0000FFB6
		internal bool IsRoot
		{
			get
			{
				return this._isRoot;
			}
		}

		/// <summary>Indicates whether the current <see cref="T:System.Configuration.ConfigurationSectionGroup" /> instance should be serialized when the configuration object hierarchy is serialized for the specified target version of the .NET Framework.</summary>
		/// <param name="targetFramework">The target version of the .NET Framework.</param>
		/// <returns>
		///   <see langword="true" /> if the current section group should be serialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002C1 RID: 705 RVA: 0x0000871A File Offset: 0x0000691A
		protected internal virtual bool ShouldSerializeSectionGroupInTargetVersion(FrameworkName targetFramework)
		{
			return true;
		}

		// Token: 0x04000208 RID: 520
		private string _configKey = string.Empty;

		// Token: 0x04000209 RID: 521
		private string _group = string.Empty;

		// Token: 0x0400020A RID: 522
		private string _name = string.Empty;

		// Token: 0x0400020B RID: 523
		private ConfigurationSectionCollection _configSections;

		// Token: 0x0400020C RID: 524
		private ConfigurationSectionGroupCollection _configSectionGroups;

		// Token: 0x0400020D RID: 525
		private MgmtConfigurationRecord _configRecord;

		// Token: 0x0400020E RID: 526
		private string _typeName;

		// Token: 0x0400020F RID: 527
		private bool _declared;

		// Token: 0x04000210 RID: 528
		private bool _declarationRequired;

		// Token: 0x04000211 RID: 529
		private bool _isRoot;
	}
}
