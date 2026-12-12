using System;

namespace System.Configuration
{
	/// <summary>Represents a group of configuration elements that configure the providers for the <see langword="&lt;configProtectedData&gt;" /> configuration section.</summary>
	// Token: 0x0200007F RID: 127
	public class ProtectedProviderSettings : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ProtectedProviderSettings" /> class.</summary>
		// Token: 0x060004CC RID: 1228 RVA: 0x00019867 File Offset: 0x00017A67
		public ProtectedProviderSettings()
		{
			this._properties = new ConfigurationPropertyCollection();
			this._properties.Add(this._propProviders);
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> collection that represents the properties of the providers for the protected configuration data.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> that represents the properties of the providers for the protected configuration data.</returns>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000198A3 File Offset: 0x00017AA3
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Configuration.ProviderSettings" /> objects that represent the properties of the providers for the protected configuration data.</summary>
		/// <returns>A collection of <see cref="T:System.Configuration.ProviderSettings" /> objects that represent the properties of the providers for the protected configuration data.</returns>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x000198AB File Offset: 0x00017AAB
		[ConfigurationProperty("", IsDefaultCollection = true, Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[this._propProviders];
			}
		}

		// Token: 0x040002D2 RID: 722
		private ConfigurationPropertyCollection _properties;

		// Token: 0x040002D3 RID: 723
		private readonly ConfigurationProperty _propProviders = new ConfigurationProperty(null, typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
