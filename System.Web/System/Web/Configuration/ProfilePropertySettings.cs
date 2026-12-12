using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> class provides a way to programmatically access and modify the <see langword="profiles" /> section of a configuration file. This class cannot be inherited.</summary>
	// Token: 0x02000733 RID: 1843
	public sealed class ProfilePropertySettings : ConfigurationElement
	{
		// Token: 0x060058D3 RID: 22739 RVA: 0x0013667C File Offset: 0x0013487C
		static ProfilePropertySettings()
		{
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propName);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propReadOnly);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propSerializeAs);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propProviderName);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propDefaultValue);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propType);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propAllowAnonymous);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propCustomProviderData);
		}

		// Token: 0x060058D4 RID: 22740 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal ProfilePropertySettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> class with the specified name.</summary>
		/// <param name="name">A unique name for the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object.</param>
		// Token: 0x060058D5 RID: 22741 RVA: 0x00136808 File Offset: 0x00134A08
		public ProfilePropertySettings(string name)
		{
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> class with the specified name and settings.</summary>
		/// <param name="name">A unique name for the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object.</param>
		/// <param name="readOnly">
		///       <see langword="true" /> to indicate that the associated property in the dynamically generated <see langword="ProfileCommon" /> class should be read-only; otherwise, <see langword="false" />.</param>
		/// <param name="serializeAs">One of the <see cref="T:System.Web.Configuration.SerializationMode" /> values.</param>
		/// <param name="providerName">The name of a provider from the <see cref="P:System.Web.Configuration.ProfileSection.Providers" /> property, or an empty string ("").</param>
		/// <param name="defaultValue">A string containing the default value used for the named property in the generated page Profile class.</param>
		/// <param name="profileType">A valid type reference or an empty string.</param>
		/// <param name="allowAnonymous">
		///       <see langword="true" /> to indicate associated property in the dynamically generated <see langword="ProfileCommon" /> class should support anonymous users; otherwise, <see langword="false" />, to indicate that anonymous users cannot change the named property.</param>
		/// <param name="customProviderData">A string containing provider-specific information used by the provider associated with the property.</param>
		// Token: 0x060058D6 RID: 22742 RVA: 0x00136818 File Offset: 0x00134A18
		public ProfilePropertySettings(string name, bool readOnly, SerializationMode serializeAs, string providerName, string defaultValue, string profileType, bool allowAnonymous, string customProviderData)
		{
			this.Name = name;
			this.ReadOnly = readOnly;
			this.SerializeAs = serializeAs;
			this.Provider = providerName;
			this.DefaultValue = defaultValue;
			this.Type = profileType;
			this.AllowAnonymous = allowAnonymous;
			this.CustomProviderData = customProviderData;
		}

		// Token: 0x170019B6 RID: 6582
		// (get) Token: 0x060058D7 RID: 22743 RVA: 0x00136868 File Offset: 0x00134A68
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfilePropertySettings._properties;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object and the associated property in the dynamically generated <see langword="ProfileCommon" /> class.</summary>
		/// <returns>A string containing the name of the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object. The default is <see langword="null" />.</returns>
		// Token: 0x170019B7 RID: 6583
		// (get) Token: 0x060058D8 RID: 22744 RVA: 0x0013686F File Offset: 0x00134A6F
		// (set) Token: 0x060058D9 RID: 22745 RVA: 0x00136881 File Offset: 0x00134A81
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[ProfilePropertySettings._propName];
			}
			set
			{
				base[ProfilePropertySettings._propName] = value;
			}
		}

		/// <summary>Gets or sets a value that determines whether the associated property in the dynamically generated <see langword="ProfileCommon" /> class is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the associated property in the <see langword="ProfileCommon" /> class is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170019B8 RID: 6584
		// (get) Token: 0x060058DA RID: 22746 RVA: 0x0013688F File Offset: 0x00134A8F
		// (set) Token: 0x060058DB RID: 22747 RVA: 0x001368A1 File Offset: 0x00134AA1
		[ConfigurationProperty("readOnly", DefaultValue = false)]
		public bool ReadOnly
		{
			get
			{
				return (bool)base[ProfilePropertySettings._propReadOnly];
			}
			set
			{
				base[ProfilePropertySettings._propReadOnly] = value;
			}
		}

		/// <summary>Gets or sets the serialization method used for the associated property in the dynamically generated <see langword="ProfileCommon" /> class.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.SerializationMode" /> values. The default is <see cref="F:System.Web.Configuration.SerializationMode.ProviderSpecific" />.</returns>
		// Token: 0x170019B9 RID: 6585
		// (get) Token: 0x060058DC RID: 22748 RVA: 0x001368B4 File Offset: 0x00134AB4
		// (set) Token: 0x060058DD RID: 22749 RVA: 0x001368C6 File Offset: 0x00134AC6
		[ConfigurationProperty("serializeAs", DefaultValue = SerializationMode.ProviderSpecific)]
		public SerializationMode SerializeAs
		{
			get
			{
				return (SerializationMode)base[ProfilePropertySettings._propSerializeAs];
			}
			set
			{
				base[ProfilePropertySettings._propSerializeAs] = value;
			}
		}

		/// <summary>Gets or sets the name of a provider to use when serializing the named property.</summary>
		/// <returns>The name of a provider from the <see cref="P:System.Web.Configuration.ProfileSection.Providers" /> property, or an empty string (""). The default is an empty string.</returns>
		// Token: 0x170019BA RID: 6586
		// (get) Token: 0x060058DE RID: 22750 RVA: 0x001368D9 File Offset: 0x00134AD9
		// (set) Token: 0x060058DF RID: 22751 RVA: 0x001368EB File Offset: 0x00134AEB
		[ConfigurationProperty("provider", DefaultValue = "")]
		public string Provider
		{
			get
			{
				return (string)base[ProfilePropertySettings._propProviderName];
			}
			set
			{
				base[ProfilePropertySettings._propProviderName] = value;
			}
		}

		// Token: 0x170019BB RID: 6587
		// (get) Token: 0x060058E0 RID: 22752 RVA: 0x001368F9 File Offset: 0x00134AF9
		// (set) Token: 0x060058E1 RID: 22753 RVA: 0x00136901 File Offset: 0x00134B01
		internal SettingsProvider ProviderInternal
		{
			get
			{
				return this._providerInternal;
			}
			set
			{
				this._providerInternal = value;
			}
		}

		/// <summary>Gets or sets the default value used for the associated property in the dynamically generated <see langword="ProfileCommon" /> class. </summary>
		/// <returns>A string containing the default value used for the associated property in the dynamically generated <see langword="ProfileCommon" /> class. The default is an empty string ("").</returns>
		// Token: 0x170019BC RID: 6588
		// (get) Token: 0x060058E2 RID: 22754 RVA: 0x0013690A File Offset: 0x00134B0A
		// (set) Token: 0x060058E3 RID: 22755 RVA: 0x0013691C File Offset: 0x00134B1C
		[ConfigurationProperty("defaultValue", DefaultValue = "")]
		public string DefaultValue
		{
			get
			{
				return (string)base[ProfilePropertySettings._propDefaultValue];
			}
			set
			{
				base[ProfilePropertySettings._propDefaultValue] = value;
			}
		}

		/// <summary>Gets or sets the name of the type of the associated property in the dynamically generated <see langword="ProfileCommon" /> class.</summary>
		/// <returns>A valid, fully qualified type reference, or an empty string (""). The default is an empty string.</returns>
		// Token: 0x170019BD RID: 6589
		// (get) Token: 0x060058E4 RID: 22756 RVA: 0x0013692A File Offset: 0x00134B2A
		// (set) Token: 0x060058E5 RID: 22757 RVA: 0x0013693C File Offset: 0x00134B3C
		[ConfigurationProperty("type", DefaultValue = "string")]
		public string Type
		{
			get
			{
				return (string)base[ProfilePropertySettings._propType];
			}
			set
			{
				base[ProfilePropertySettings._propType] = value;
			}
		}

		// Token: 0x170019BE RID: 6590
		// (get) Token: 0x060058E6 RID: 22758 RVA: 0x0013694A File Offset: 0x00134B4A
		// (set) Token: 0x060058E7 RID: 22759 RVA: 0x00136952 File Offset: 0x00134B52
		internal Type TypeInternal
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the associated property in the dynamically generated <see langword="ProfileCommon" /> class can be set by anonymous users.</summary>
		/// <returns>
		///     <see langword="true" /> if the associated property in the <see langword="ProfileCommon" /> class can be set by anonymous users; otherwise, <see langword="false" />, indicating that anonymous users cannot change the property value. The default is <see langword="false" />.</returns>
		// Token: 0x170019BF RID: 6591
		// (get) Token: 0x060058E8 RID: 22760 RVA: 0x0013695B File Offset: 0x00134B5B
		// (set) Token: 0x060058E9 RID: 22761 RVA: 0x0013696D File Offset: 0x00134B6D
		[ConfigurationProperty("allowAnonymous", DefaultValue = false)]
		public bool AllowAnonymous
		{
			get
			{
				return (bool)base[ProfilePropertySettings._propAllowAnonymous];
			}
			set
			{
				base[ProfilePropertySettings._propAllowAnonymous] = value;
			}
		}

		/// <summary>Gets or sets a string of custom data for the profile property provider.</summary>
		/// <returns>A string of custom data for the profile property provider. The default is <see langword="null" />.</returns>
		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x060058EA RID: 22762 RVA: 0x00136980 File Offset: 0x00134B80
		// (set) Token: 0x060058EB RID: 22763 RVA: 0x00136992 File Offset: 0x00134B92
		[ConfigurationProperty("customProviderData", DefaultValue = "")]
		public string CustomProviderData
		{
			get
			{
				return (string)base[ProfilePropertySettings._propCustomProviderData];
			}
			set
			{
				base[ProfilePropertySettings._propCustomProviderData] = value;
			}
		}

		// Token: 0x04002F30 RID: 12080
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F31 RID: 12081
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, ProfilePropertyNameValidator.SingletonInstance, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F32 RID: 12082
		private static readonly ConfigurationProperty _propReadOnly = new ConfigurationProperty("readOnly", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F33 RID: 12083
		private static readonly ConfigurationProperty _propSerializeAs = new ConfigurationProperty("serializeAs", typeof(SerializationMode), SerializationMode.ProviderSpecific, ConfigurationPropertyOptions.None);

		// Token: 0x04002F34 RID: 12084
		private static readonly ConfigurationProperty _propProviderName = new ConfigurationProperty("provider", typeof(string), "", ConfigurationPropertyOptions.None);

		// Token: 0x04002F35 RID: 12085
		private static readonly ConfigurationProperty _propDefaultValue = new ConfigurationProperty("defaultValue", typeof(string), "", ConfigurationPropertyOptions.None);

		// Token: 0x04002F36 RID: 12086
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), "string", ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002F37 RID: 12087
		private static readonly ConfigurationProperty _propAllowAnonymous = new ConfigurationProperty("allowAnonymous", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F38 RID: 12088
		private static readonly ConfigurationProperty _propCustomProviderData = new ConfigurationProperty("customProviderData", typeof(string), "", ConfigurationPropertyOptions.None);

		// Token: 0x04002F39 RID: 12089
		private Type _type;

		// Token: 0x04002F3A RID: 12090
		private SettingsProvider _providerInternal;
	}
}
