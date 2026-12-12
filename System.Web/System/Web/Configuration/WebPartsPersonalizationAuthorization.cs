using System;
using System.Configuration;
using System.Security.Principal;

namespace System.Web.Configuration
{
	/// <summary>Provides programmatic access to the <see langword="authorization" /> section contained in the <see langword="webParts" /> section of the configuration. This class cannot be inherited.</summary>
	// Token: 0x0200077A RID: 1914
	public sealed class WebPartsPersonalizationAuthorization : ConfigurationElement
	{
		// Token: 0x06005C1E RID: 23582 RVA: 0x0013EE64 File Offset: 0x0013D064
		static WebPartsPersonalizationAuthorization()
		{
			WebPartsPersonalizationAuthorization._properties.Add(WebPartsPersonalizationAuthorization._propRules);
		}

		// Token: 0x17001AF7 RID: 6903
		// (get) Token: 0x06005C1F RID: 23583 RVA: 0x0013EE96 File Offset: 0x0013D096
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebPartsPersonalizationAuthorization._properties;
			}
		}

		/// <summary>Gets a collection of rules used for personalization authorization related to Web Parts.</summary>
		/// <returns>An <see cref="T:System.Web.Configuration.AuthorizationRuleCollection" /> object.</returns>
		// Token: 0x17001AF8 RID: 6904
		// (get) Token: 0x06005C20 RID: 23584 RVA: 0x0013EE9D File Offset: 0x0013D09D
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public AuthorizationRuleCollection Rules
		{
			get
			{
				return (AuthorizationRuleCollection)base[WebPartsPersonalizationAuthorization._propRules];
			}
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x0013EEAF File Offset: 0x0013D0AF
		internal bool IsUserAllowed(IPrincipal user, string verb)
		{
			return this.Rules.IsUserAllowed(user, verb);
		}

		// Token: 0x04003074 RID: 12404
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003075 RID: 12405
		private static readonly ConfigurationProperty _propRules = new ConfigurationProperty(null, typeof(AuthorizationRuleCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
