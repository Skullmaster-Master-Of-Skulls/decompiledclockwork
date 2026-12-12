using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>The <see cref="T:System.Web.Configuration.ProfileSection" /> class provides a way to programmatically access and modify the <see langword="profile" /> section of a configuration file. This class cannot be inherited.</summary>
	// Token: 0x02000735 RID: 1845
	public sealed class ProfileSection : ConfigurationSection
	{
		// Token: 0x06005901 RID: 22785 RVA: 0x00136A40 File Offset: 0x00134C40
		static ProfileSection()
		{
			ProfileSection._properties.Add(ProfileSection._propEnabled);
			ProfileSection._properties.Add(ProfileSection._propDefaultProvider);
			ProfileSection._properties.Add(ProfileSection._propProviders);
			ProfileSection._properties.Add(ProfileSection._propProfile);
			ProfileSection._properties.Add(ProfileSection._propInherits);
			ProfileSection._properties.Add(ProfileSection._propAutomaticSaveEnabled);
		}

		// Token: 0x170019C7 RID: 6599
		// (get) Token: 0x06005902 RID: 22786 RVA: 0x00136B6B File Offset: 0x00134D6B
		internal long RecompilationHash
		{
			get
			{
				if (!this._recompilationHashCached)
				{
					this._recompilationHash = this.CalculateHash();
					this._recompilationHashCached = true;
				}
				return this._recompilationHash;
			}
		}

		// Token: 0x06005903 RID: 22787 RVA: 0x00136B90 File Offset: 0x00134D90
		private long CalculateHash()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			this.CalculateProfilePropertySettingsHash(this.PropertySettings, hashCodeCombiner);
			if (this.PropertySettings != null)
			{
				foreach (object obj in this.PropertySettings.GroupSettings)
				{
					ProfileGroupSettings profileGroupSettings = (ProfileGroupSettings)obj;
					hashCodeCombiner.AddObject(profileGroupSettings.Name);
					this.CalculateProfilePropertySettingsHash(profileGroupSettings.PropertySettings, hashCodeCombiner);
				}
			}
			return hashCodeCombiner.CombinedHash;
		}

		// Token: 0x06005904 RID: 22788 RVA: 0x00136C24 File Offset: 0x00134E24
		private void CalculateProfilePropertySettingsHash(ProfilePropertySettingsCollection settings, HashCodeCombiner hashCombiner)
		{
			foreach (object obj in settings)
			{
				ProfilePropertySettings profilePropertySettings = (ProfilePropertySettings)obj;
				hashCombiner.AddObject(profilePropertySettings.Name);
				hashCombiner.AddObject(profilePropertySettings.Type);
			}
		}

		// Token: 0x170019C8 RID: 6600
		// (get) Token: 0x06005906 RID: 22790 RVA: 0x00136C8C File Offset: 0x00134E8C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileSection._properties;
			}
		}

		/// <summary>Gets or sets a value that determines whether changes to user-profile information are automatically saved on page exit.</summary>
		/// <returns>
		///     <see langword="true" /> if profile information is automatically saved on page exit; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170019C9 RID: 6601
		// (get) Token: 0x06005907 RID: 22791 RVA: 0x00136C93 File Offset: 0x00134E93
		// (set) Token: 0x06005908 RID: 22792 RVA: 0x00136CA5 File Offset: 0x00134EA5
		[ConfigurationProperty("automaticSaveEnabled", DefaultValue = true)]
		public bool AutomaticSaveEnabled
		{
			get
			{
				return (bool)base[ProfileSection._propAutomaticSaveEnabled];
			}
			set
			{
				base[ProfileSection._propAutomaticSaveEnabled] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the ASP.NET profile feature is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the ASP.NET compilation system should generate a <see langword="ProfileCommon" /> class that can be used to access information about individual user profiles; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170019CA RID: 6602
		// (get) Token: 0x06005909 RID: 22793 RVA: 0x00136CB8 File Offset: 0x00134EB8
		// (set) Token: 0x0600590A RID: 22794 RVA: 0x00136CCA File Offset: 0x00134ECA
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[ProfileSection._propEnabled];
			}
			set
			{
				base[ProfileSection._propEnabled] = value;
			}
		}

		/// <summary>Gets or sets the name of the default profile provider. </summary>
		/// <returns>The name of a provider in the <see cref="P:System.Web.Configuration.ProfileSection.Providers" /> collection, or an empty string (""). The default is "AspNetSqlProfileProvider."</returns>
		// Token: 0x170019CB RID: 6603
		// (get) Token: 0x0600590B RID: 22795 RVA: 0x00136CDD File Offset: 0x00134EDD
		// (set) Token: 0x0600590C RID: 22796 RVA: 0x00136CEF File Offset: 0x00134EEF
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlProfileProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[ProfileSection._propDefaultProvider];
			}
			set
			{
				base[ProfileSection._propDefaultProvider] = value;
			}
		}

		/// <summary>Gets or sets a type reference for a custom type derived from <see cref="T:System.Web.Profile.ProfileBase" />.</summary>
		/// <returns>A valid type reference, or an empty string (""). The default is an empty string.</returns>
		// Token: 0x170019CC RID: 6604
		// (get) Token: 0x0600590D RID: 22797 RVA: 0x00136CFD File Offset: 0x00134EFD
		// (set) Token: 0x0600590E RID: 22798 RVA: 0x00136D0F File Offset: 0x00134F0F
		[ConfigurationProperty("inherits", DefaultValue = "")]
		public string Inherits
		{
			get
			{
				return (string)base[ProfileSection._propInherits];
			}
			set
			{
				base[ProfileSection._propInherits] = value;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Configuration.ProviderSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> that contains the providers defined within the <see langword="providers" /> subsection of the <see langword="profile" /> section of the configuration file.</returns>
		// Token: 0x170019CD RID: 6605
		// (get) Token: 0x0600590F RID: 22799 RVA: 0x00136D1D File Offset: 0x00134F1D
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[ProfileSection._propProviders];
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.RootProfilePropertySettingsCollection" /> collection of <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.RootProfilePropertySettingsCollection" /> object that contains all the properties defined within the <see langword="properties" /> subsection of the <see langword="profile" /> section of the configuration file.</returns>
		// Token: 0x170019CE RID: 6606
		// (get) Token: 0x06005910 RID: 22800 RVA: 0x00136D2F File Offset: 0x00134F2F
		[ConfigurationProperty("properties")]
		public RootProfilePropertySettingsCollection PropertySettings
		{
			get
			{
				return (RootProfilePropertySettingsCollection)base[ProfileSection._propProfile];
			}
		}

		// Token: 0x04002F3C RID: 12092
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F3D RID: 12093
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002F3E RID: 12094
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlProfileProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F3F RID: 12095
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F40 RID: 12096
		private static readonly ConfigurationProperty _propProfile = new ConfigurationProperty("properties", typeof(RootProfilePropertySettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002F41 RID: 12097
		private static readonly ConfigurationProperty _propInherits = new ConfigurationProperty("inherits", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002F42 RID: 12098
		private static readonly ConfigurationProperty _propAutomaticSaveEnabled = new ConfigurationProperty("automaticSaveEnabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002F43 RID: 12099
		private long _recompilationHash;

		// Token: 0x04002F44 RID: 12100
		private bool _recompilationHashCached;
	}
}
