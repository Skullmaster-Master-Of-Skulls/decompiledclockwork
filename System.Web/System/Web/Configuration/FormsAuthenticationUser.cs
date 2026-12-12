using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	/// <summary>Configures the user's credentials for Web applications that use forms-based authentication. </summary>
	// Token: 0x020006DE RID: 1758
	public sealed class FormsAuthenticationUser : ConfigurationElement
	{
		// Token: 0x060054A1 RID: 21665 RVA: 0x00128334 File Offset: 0x00126534
		static FormsAuthenticationUser()
		{
			FormsAuthenticationUser._properties.Add(FormsAuthenticationUser._propName);
			FormsAuthenticationUser._properties.Add(FormsAuthenticationUser._propPassword);
		}

		// Token: 0x060054A2 RID: 21666 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal FormsAuthenticationUser()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> class using the passed parameters.</summary>
		/// <param name="name">User's name.</param>
		/// <param name="password">User's password.</param>
		// Token: 0x060054A3 RID: 21667 RVA: 0x001283AD File Offset: 0x001265AD
		public FormsAuthenticationUser(string name, string password)
			: this()
		{
			this.Name = name.ToLower(CultureInfo.InvariantCulture);
			this.Password = password;
		}

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x060054A4 RID: 21668 RVA: 0x001283CD File Offset: 0x001265CD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationUser._properties;
			}
		}

		/// <summary>Gets or sets the logon user name.</summary>
		/// <returns>The logon user name required by the application.</returns>
		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x060054A5 RID: 21669 RVA: 0x001283D4 File Offset: 0x001265D4
		// (set) Token: 0x060054A6 RID: 21670 RVA: 0x001283E6 File Offset: 0x001265E6
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[TypeConverter(typeof(LowerCaseStringConverter))]
		[StringValidator]
		public string Name
		{
			get
			{
				return (string)base[FormsAuthenticationUser._propName];
			}
			set
			{
				base[FormsAuthenticationUser._propName] = value;
			}
		}

		/// <summary>Gets or sets the user's password.</summary>
		/// <returns>The user's password required by the application.</returns>
		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x060054A7 RID: 21671 RVA: 0x001283F4 File Offset: 0x001265F4
		// (set) Token: 0x060054A8 RID: 21672 RVA: 0x00128406 File Offset: 0x00126606
		[ConfigurationProperty("password", IsRequired = true, DefaultValue = "")]
		[StringValidator]
		public string Password
		{
			get
			{
				return (string)base[FormsAuthenticationUser._propPassword];
			}
			set
			{
				base[FormsAuthenticationUser._propPassword] = value;
			}
		}

		// Token: 0x04002C68 RID: 11368
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C69 RID: 11369
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "", new LowerCaseStringConverter(), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C6A RID: 11370
		private static readonly ConfigurationProperty _propPassword = new ConfigurationProperty("password", typeof(string), "", ConfigurationPropertyOptions.IsRequired);
	}
}
