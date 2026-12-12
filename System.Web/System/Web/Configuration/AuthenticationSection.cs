using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the authentication for a Web application. This class cannot be inherited.</summary>
	// Token: 0x0200069E RID: 1694
	public sealed class AuthenticationSection : ConfigurationSection
	{
		// Token: 0x0600515E RID: 20830 RVA: 0x00117BC8 File Offset: 0x00115DC8
		static AuthenticationSection()
		{
			AuthenticationSection._properties.Add(AuthenticationSection._propForms);
			AuthenticationSection._properties.Add(AuthenticationSection._propPassport);
			AuthenticationSection._properties.Add(AuthenticationSection._propMode);
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x06005160 RID: 20832 RVA: 0x00117C62 File Offset: 0x00115E62
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthenticationSection._properties;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.Configuration.AuthenticationSection.Forms" /> element property.</summary>
		/// <returns>A <see cref="P:System.Web.Configuration.AuthenticationSection.Forms" /> element property that contains information used during forms-based authentication.</returns>
		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x06005161 RID: 20833 RVA: 0x00117C69 File Offset: 0x00115E69
		[ConfigurationProperty("forms")]
		public FormsAuthenticationConfiguration Forms
		{
			get
			{
				return (FormsAuthenticationConfiguration)base[AuthenticationSection._propForms];
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.Configuration.AuthenticationSection.Passport" /> element property.</summary>
		/// <returns>A <see cref="P:System.Web.Configuration.AuthenticationSection.Passport" /> element property that contains information used during passport-based authentication.</returns>
		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x06005162 RID: 20834 RVA: 0x00117C7B File Offset: 0x00115E7B
		[ConfigurationProperty("passport")]
		[Obsolete("This property is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
		public PassportAuthentication Passport
		{
			get
			{
				return (PassportAuthentication)base[AuthenticationSection._propPassport];
			}
		}

		/// <summary>Gets or sets the authentication modality.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.AuthenticationMode" /> values.</returns>
		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x06005163 RID: 20835 RVA: 0x00117C8D File Offset: 0x00115E8D
		// (set) Token: 0x06005164 RID: 20836 RVA: 0x00117CBA File Offset: 0x00115EBA
		[ConfigurationProperty("mode", DefaultValue = AuthenticationMode.Windows)]
		public AuthenticationMode Mode
		{
			get
			{
				if (!this.authenticationModeCached)
				{
					this.authenticationModeCache = (AuthenticationMode)base[AuthenticationSection._propMode];
					this.authenticationModeCached = true;
				}
				return this.authenticationModeCache;
			}
			set
			{
				base[AuthenticationSection._propMode] = value;
				this.authenticationModeCache = value;
			}
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x00117CD4 File Offset: 0x00115ED4
		protected override void Reset(ConfigurationElement parentElement)
		{
			base.Reset(parentElement);
			this.authenticationModeCached = false;
		}

		// Token: 0x06005166 RID: 20838 RVA: 0x00117CE4 File Offset: 0x00115EE4
		internal void ValidateAuthenticationMode()
		{
			if (this.Mode == AuthenticationMode.Passport && UnsafeNativeMethods.PassportVersion() < 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Passport_not_installed"));
			}
		}

		// Token: 0x04002B07 RID: 11015
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002B08 RID: 11016
		private static readonly ConfigurationProperty _propForms = new ConfigurationProperty("forms", typeof(FormsAuthenticationConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B09 RID: 11017
		private static readonly ConfigurationProperty _propPassport = new ConfigurationProperty("passport", typeof(PassportAuthentication), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B0A RID: 11018
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(AuthenticationMode), AuthenticationMode.Windows, ConfigurationPropertyOptions.None);

		// Token: 0x04002B0B RID: 11019
		private bool authenticationModeCached;

		// Token: 0x04002B0C RID: 11020
		private AuthenticationMode authenticationModeCache;
	}
}
