using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures user credentials for ASP.NET applications that use form-based authentication.</summary>
	// Token: 0x020006DD RID: 1757
	public sealed class FormsAuthenticationCredentials : ConfigurationElement
	{
		// Token: 0x0600549B RID: 21659 RVA: 0x00128288 File Offset: 0x00126488
		static FormsAuthenticationCredentials()
		{
			FormsAuthenticationCredentials._properties.Add(FormsAuthenticationCredentials._propUsers);
			FormsAuthenticationCredentials._properties.Add(FormsAuthenticationCredentials._propPasswordFormat);
		}

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x0600549D RID: 21661 RVA: 0x001282F4 File Offset: 0x001264F4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationCredentials._properties;
			}
		}

		/// <summary>Gets the users' names and password credentials.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.FormsAuthenticationUserCollection" /> that contains the users' names and password credentials.</returns>
		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x0600549E RID: 21662 RVA: 0x001282FB File Offset: 0x001264FB
		[ConfigurationProperty("", IsDefaultCollection = true, Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public FormsAuthenticationUserCollection Users
		{
			get
			{
				return (FormsAuthenticationUserCollection)base[FormsAuthenticationCredentials._propUsers];
			}
		}

		/// <summary>Gets or sets the password format.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.FormsAuthPasswordFormat" /> values.</returns>
		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x0600549F RID: 21663 RVA: 0x0012830D File Offset: 0x0012650D
		// (set) Token: 0x060054A0 RID: 21664 RVA: 0x0012831F File Offset: 0x0012651F
		[ConfigurationProperty("passwordFormat", DefaultValue = FormsAuthPasswordFormat.SHA1)]
		public FormsAuthPasswordFormat PasswordFormat
		{
			get
			{
				return (FormsAuthPasswordFormat)base[FormsAuthenticationCredentials._propPasswordFormat];
			}
			set
			{
				base[FormsAuthenticationCredentials._propPasswordFormat] = value;
			}
		}

		// Token: 0x04002C65 RID: 11365
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C66 RID: 11366
		private static readonly ConfigurationProperty _propUsers = new ConfigurationProperty(null, typeof(FormsAuthenticationUserCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002C67 RID: 11367
		private static readonly ConfigurationProperty _propPasswordFormat = new ConfigurationProperty("passwordFormat", typeof(FormsAuthPasswordFormat), FormsAuthPasswordFormat.SHA1, ConfigurationPropertyOptions.None);
	}
}
