using System;
using System.Collections.Specialized;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Allows you to specify the personalization provider and set personalization authorizations. This class cannot be inherited.</summary>
	// Token: 0x02000779 RID: 1913
	public sealed class WebPartsPersonalization : ConfigurationElement
	{
		// Token: 0x06005C16 RID: 23574 RVA: 0x0013EC04 File Offset: 0x0013CE04
		static WebPartsPersonalization()
		{
			WebPartsPersonalization._properties.Add(WebPartsPersonalization._propDefaultProvider);
			WebPartsPersonalization._properties.Add(WebPartsPersonalization._propProviders);
			WebPartsPersonalization._properties.Add(WebPartsPersonalization._propAuthorization);
		}

		/// <summary>Gets an <see cref="T:System.Web.Configuration.AuthorizationSection" /> object containing the Web Parts personalization authorizations for the current Web application.</summary>
		/// <returns>An <see cref="T:System.Web.Configuration.AuthorizationSection" /> object containing the Web Parts personalization authorizations for the current Web application.</returns>
		// Token: 0x17001AF3 RID: 6899
		// (get) Token: 0x06005C18 RID: 23576 RVA: 0x0013ECA3 File Offset: 0x0013CEA3
		[ConfigurationProperty("authorization")]
		public WebPartsPersonalizationAuthorization Authorization
		{
			get
			{
				return (WebPartsPersonalizationAuthorization)base[WebPartsPersonalization._propAuthorization];
			}
		}

		/// <summary>Gets or sets the name of the default Web Parts personalization provider.</summary>
		/// <returns>The name of the default Web Parts personalization provider.</returns>
		// Token: 0x17001AF4 RID: 6900
		// (get) Token: 0x06005C19 RID: 23577 RVA: 0x0013ECB5 File Offset: 0x0013CEB5
		// (set) Token: 0x06005C1A RID: 23578 RVA: 0x0013ECC7 File Offset: 0x0013CEC7
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlPersonalizationProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[WebPartsPersonalization._propDefaultProvider];
			}
			set
			{
				base[WebPartsPersonalization._propDefaultProvider] = value;
			}
		}

		// Token: 0x17001AF5 RID: 6901
		// (get) Token: 0x06005C1B RID: 23579 RVA: 0x0013ECD5 File Offset: 0x0013CED5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebPartsPersonalization._properties;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection that contains the Web Parts personalization providers for the current Web application.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection that contains the Web Parts personalization providers for the current Web application.</returns>
		// Token: 0x17001AF6 RID: 6902
		// (get) Token: 0x06005C1C RID: 23580 RVA: 0x0013ECDC File Offset: 0x0013CEDC
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[WebPartsPersonalization._propProviders];
			}
		}

		// Token: 0x06005C1D RID: 23581 RVA: 0x0013ECF0 File Offset: 0x0013CEF0
		internal void ValidateAuthorization()
		{
			foreach (object obj in this.Authorization.Rules)
			{
				AuthorizationRule authorizationRule = (AuthorizationRule)obj;
				StringCollection verbs = authorizationRule.Verbs;
				if (verbs.Count == 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("WebPartsSection_NoVerbs"), authorizationRule.ElementInformation.Properties["verbs"].Source, authorizationRule.ElementInformation.Properties["verbs"].LineNumber);
				}
				foreach (string text in verbs)
				{
					if (text != "enterSharedScope" && text != "modifyState")
					{
						throw new ConfigurationErrorsException(SR.GetString("WebPartsSection_InvalidVerb", new object[] { text }), authorizationRule.ElementInformation.Properties["verbs"].Source, authorizationRule.ElementInformation.Properties["verbs"].LineNumber);
					}
				}
			}
		}

		// Token: 0x04003070 RID: 12400
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003071 RID: 12401
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlPersonalizationProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04003072 RID: 12402
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04003073 RID: 12403
		private static readonly ConfigurationProperty _propAuthorization = new ConfigurationProperty("authorization", typeof(WebPartsPersonalizationAuthorization), null, ConfigurationPropertyOptions.None);
	}
}
