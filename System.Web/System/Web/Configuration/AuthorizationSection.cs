using System;
using System.Configuration;
using System.Security.Principal;

namespace System.Web.Configuration
{
	/// <summary>Configures a Web application authorization. This class cannot be inherited.</summary>
	// Token: 0x020006A2 RID: 1698
	public sealed class AuthorizationSection : ConfigurationSection
	{
		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x0600519C RID: 20892 RVA: 0x00118A98 File Offset: 0x00116C98
		internal bool EveryoneAllowed
		{
			get
			{
				return this._EveryoneAllowed;
			}
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x00118AA0 File Offset: 0x00116CA0
		static AuthorizationSection()
		{
			AuthorizationSection._properties.Add(AuthorizationSection._propRules);
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x0600519F RID: 20895 RVA: 0x00118AD2 File Offset: 0x00116CD2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthorizationSection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.AuthorizationRuleCollection" /> of <see cref="T:System.Web.Configuration.AuthorizationRule" /> rules.</summary>
		/// <returns>Gets the <see cref="T:System.Web.Configuration.AuthorizationRuleCollection" /> of <see cref="T:System.Web.Configuration.AuthorizationRule" /> rules defined by the <see cref="T:System.Web.Configuration.AuthorizationSection" />.</returns>
		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x060051A0 RID: 20896 RVA: 0x00118AD9 File Offset: 0x00116CD9
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public AuthorizationRuleCollection Rules
		{
			get
			{
				return (AuthorizationRuleCollection)base[AuthorizationSection._propRules];
			}
		}

		// Token: 0x060051A1 RID: 20897 RVA: 0x00118AEB File Offset: 0x00116CEB
		protected override void PostDeserialize()
		{
			if (this.Rules.Count > 0)
			{
				this._EveryoneAllowed = this.Rules[0].Action == AuthorizationRuleAction.Allow && this.Rules[0].Everyone;
			}
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x00118B29 File Offset: 0x00116D29
		internal bool IsUserAllowed(IPrincipal user, string verb)
		{
			return this.Rules.IsUserAllowed(user, verb);
		}

		// Token: 0x04002B2A RID: 11050
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002B2B RID: 11051
		private static readonly ConfigurationProperty _propRules = new ConfigurationProperty(null, typeof(AuthorizationRuleCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002B2C RID: 11052
		private bool _EveryoneAllowed;
	}
}
