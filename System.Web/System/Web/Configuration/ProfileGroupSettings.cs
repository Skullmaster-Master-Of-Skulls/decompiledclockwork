using System;
using System.Configuration;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Provides programmatic access to the <see langword="group" /> subsection of the <see langword="profiles" /> configuration file section.</summary>
	// Token: 0x0200072F RID: 1839
	public sealed class ProfileGroupSettings : ConfigurationElement
	{
		// Token: 0x060058AA RID: 22698 RVA: 0x001362A4 File Offset: 0x001344A4
		static ProfileGroupSettings()
		{
			ProfileGroupSettings._properties.Add(ProfileGroupSettings._propName);
			ProfileGroupSettings._properties.Add(ProfileGroupSettings._propProperties);
		}

		// Token: 0x060058AB RID: 22699 RVA: 0x00136311 File Offset: 0x00134511
		internal void InternalDeserialize(XmlReader reader, bool serializeCollectionKey)
		{
			this.DeserializeElement(reader, serializeCollectionKey);
		}

		// Token: 0x060058AC RID: 22700 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal ProfileGroupSettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> class using default settings.</summary>
		/// <param name="name">The name of the new group.</param>
		// Token: 0x060058AD RID: 22701 RVA: 0x0013631B File Offset: 0x0013451B
		public ProfileGroupSettings(string name)
		{
			base[ProfileGroupSettings._propName] = name;
		}

		/// <summary>Determines whether the specified <see langword="Object" /> is equal to the current <see langword="Object" />.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with the current <see langword="Object" />.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <see langword="Object" /> is equal to the current <see langword="Object" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060058AE RID: 22702 RVA: 0x00136330 File Offset: 0x00134530
		public override bool Equals(object obj)
		{
			ProfileGroupSettings profileGroupSettings = obj as ProfileGroupSettings;
			return profileGroupSettings != null && this.Name == profileGroupSettings.Name && object.Equals(this.PropertySettings, profileGroupSettings.PropertySettings);
		}

		/// <summary>Gets a unique value representing the current <see cref="T:System.Configuration.ConfigurationElement" /> instance.</summary>
		/// <returns>A unique value representing the current <see cref="T:System.Configuration.ConfigurationElement" /> instance.</returns>
		// Token: 0x060058AF RID: 22703 RVA: 0x0013636D File Offset: 0x0013456D
		public override int GetHashCode()
		{
			return this.Name.GetHashCode() ^ this.PropertySettings.GetHashCode();
		}

		// Token: 0x170019AF RID: 6575
		// (get) Token: 0x060058B0 RID: 22704 RVA: 0x00136386 File Offset: 0x00134586
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileGroupSettings._properties;
			}
		}

		/// <summary>Gets or sets name of the group of <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> objects this object contains.</summary>
		/// <returns>A string containing the name of the group of <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> objects this object contains. The default value is an empty string ("").</returns>
		// Token: 0x170019B0 RID: 6576
		// (get) Token: 0x060058B1 RID: 22705 RVA: 0x0013638D File Offset: 0x0013458D
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[ProfileGroupSettings._propName];
			}
		}

		/// <summary>Gets the collection of profile property settings this object contains.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.ProfilePropertySettingsCollection" /> collection that contains all the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> objects contained in this group.</returns>
		// Token: 0x170019B1 RID: 6577
		// (get) Token: 0x060058B2 RID: 22706 RVA: 0x0013639F File Offset: 0x0013459F
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public ProfilePropertySettingsCollection PropertySettings
		{
			get
			{
				return (ProfilePropertySettingsCollection)base[ProfileGroupSettings._propProperties];
			}
		}

		// Token: 0x060058B3 RID: 22707 RVA: 0x001363B1 File Offset: 0x001345B1
		internal void InternalReset(ProfileGroupSettings parentSettings)
		{
			base.Reset(parentSettings);
		}

		// Token: 0x060058B4 RID: 22708 RVA: 0x001363BA File Offset: 0x001345BA
		internal void InternalUnmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
		}

		// Token: 0x04002F27 RID: 12071
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F28 RID: 12072
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, ProfilePropertyNameValidator.SingletonInstance, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F29 RID: 12073
		private static readonly ConfigurationProperty _propProperties = new ConfigurationProperty(null, typeof(ProfilePropertySettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
