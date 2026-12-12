using System;

namespace System.Configuration
{
	/// <summary>Represents a group of configuration elements that configure the providers for the <see langword="&lt;configBuilders&gt;" /> configuration section.</summary>
	// Token: 0x02000021 RID: 33
	public class ConfigurationBuilderSettings : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationBuilderSettings" /> class.</summary>
		// Token: 0x0600013D RID: 317 RVA: 0x00009811 File Offset: 0x00007A11
		public ConfigurationBuilderSettings()
		{
			this._properties = new ConfigurationPropertyCollection();
			this._properties.Add(this._propBuilders);
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> of a <see cref="T:System.Configuration.ConfigurationElement" />.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> of a <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000984D File Offset: 0x00007A4D
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Configuration.ConfigurationBuilderSettings" /> objects that represent the properties of configuration builders.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationBuilder" /> objects.</returns>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00009855 File Offset: 0x00007A55
		[ConfigurationProperty("", IsDefaultCollection = true, Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public ProviderSettingsCollection Builders
		{
			get
			{
				return (ProviderSettingsCollection)base[this._propBuilders];
			}
		}

		// Token: 0x04000187 RID: 391
		private ConfigurationPropertyCollection _properties;

		// Token: 0x04000188 RID: 392
		private readonly ConfigurationProperty _propBuilders = new ConfigurationProperty(null, typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
