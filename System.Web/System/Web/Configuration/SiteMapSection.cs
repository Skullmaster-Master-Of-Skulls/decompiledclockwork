using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings that are used to support the infrastructure for configuring, storing, and rendering site navigation. This class cannot be inherited.</summary>
	// Token: 0x02000753 RID: 1875
	public sealed class SiteMapSection : ConfigurationSection
	{
		// Token: 0x06005A68 RID: 23144 RVA: 0x0013AE94 File Offset: 0x00139094
		static SiteMapSection()
		{
			SiteMapSection._properties.Add(SiteMapSection._propDefaultProvider);
			SiteMapSection._properties.Add(SiteMapSection._propEnabled);
			SiteMapSection._properties.Add(SiteMapSection._propProviders);
		}

		// Token: 0x17001A4F RID: 6735
		// (get) Token: 0x06005A6A RID: 23146 RVA: 0x0013AF38 File Offset: 0x00139138
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SiteMapSection._properties;
			}
		}

		/// <summary>Gets or sets the name of the default navigation provider. </summary>
		/// <returns>The name of a provider in the <see cref="P:System.Web.Configuration.SiteMapSection.Providers" /> property or a <see cref="F:System.String.Empty" /> field. The default is <see langword="&quot;AspNetXmlSiteMapProvider&quot;" />.</returns>
		// Token: 0x17001A50 RID: 6736
		// (get) Token: 0x06005A6B RID: 23147 RVA: 0x0013AF3F File Offset: 0x0013913F
		// (set) Token: 0x06005A6C RID: 23148 RVA: 0x0013AF51 File Offset: 0x00139151
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetXmlSiteMapProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[SiteMapSection._propDefaultProvider];
			}
			set
			{
				base[SiteMapSection._propDefaultProvider] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the ASP.NET site map feature is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the ASP.NET site map feature is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001A51 RID: 6737
		// (get) Token: 0x06005A6D RID: 23149 RVA: 0x0013AF5F File Offset: 0x0013915F
		// (set) Token: 0x06005A6E RID: 23150 RVA: 0x0013AF71 File Offset: 0x00139171
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[SiteMapSection._propEnabled];
			}
			set
			{
				base[SiteMapSection._propEnabled] = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection of <see cref="T:System.Configuration.ProviderSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> that contains the providers settings defined within the <see langword="providers" /> subsection of the <see langword="siteMap" /> section of the configuration file.</returns>
		// Token: 0x17001A52 RID: 6738
		// (get) Token: 0x06005A6F RID: 23151 RVA: 0x0013AF84 File Offset: 0x00139184
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[SiteMapSection._propProviders];
			}
		}

		// Token: 0x17001A53 RID: 6739
		// (get) Token: 0x06005A70 RID: 23152 RVA: 0x0013AF98 File Offset: 0x00139198
		internal SiteMapProviderCollection ProvidersInternal
		{
			get
			{
				if (this._siteMapProviders == null)
				{
					lock (this)
					{
						if (this._siteMapProviders == null)
						{
							SiteMapProviderCollection siteMapProviderCollection = new SiteMapProviderCollection();
							ProvidersHelper.InstantiateProviders(this.Providers, siteMapProviderCollection, typeof(SiteMapProvider));
							this._siteMapProviders = siteMapProviderCollection;
						}
					}
				}
				return this._siteMapProviders;
			}
		}

		// Token: 0x06005A71 RID: 23153 RVA: 0x0013B008 File Offset: 0x00139208
		internal void ValidateDefaultProvider()
		{
			if (!string.IsNullOrEmpty(this.DefaultProvider) && this.Providers[this.DefaultProvider] == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_provider_must_exist", new object[] { this.DefaultProvider }), base.ElementInformation.Properties[SiteMapSection._propDefaultProvider.Name].Source, base.ElementInformation.Properties[SiteMapSection._propDefaultProvider.Name].LineNumber);
			}
		}

		// Token: 0x04002FE9 RID: 12265
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FEA RID: 12266
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetXmlSiteMapProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FEB RID: 12267
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002FEC RID: 12268
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FED RID: 12269
		private SiteMapProviderCollection _siteMapProviders;
	}
}
