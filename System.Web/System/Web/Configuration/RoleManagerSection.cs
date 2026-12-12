using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Security;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings that are used to support the role management infrastructure of Web applications. This class cannot be inherited.</summary>
	// Token: 0x02000743 RID: 1859
	public sealed class RoleManagerSection : ConfigurationSection
	{
		// Token: 0x06005999 RID: 22937 RVA: 0x00138FCC File Offset: 0x001371CC
		static RoleManagerSection()
		{
			RoleManagerSection._properties.Add(RoleManagerSection._propEnabled);
			RoleManagerSection._properties.Add(RoleManagerSection._propUseCookies);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieName);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieTimeout);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookiePath);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieRequireSSL);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieSlidingExpiration);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieProtection);
			RoleManagerSection._properties.Add(RoleManagerSection._propDefaultProvider);
			RoleManagerSection._properties.Add(RoleManagerSection._propProviders);
			RoleManagerSection._properties.Add(RoleManagerSection._propCreatePersistentCookie);
			RoleManagerSection._properties.Add(RoleManagerSection._propDomain);
			RoleManagerSection._properties.Add(RoleManagerSection._propMaxCachedResults);
		}

		// Token: 0x170019EA RID: 6634
		// (get) Token: 0x0600599B RID: 22939 RVA: 0x0013926B File Offset: 0x0013746B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RoleManagerSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether the ASP.NET role management feature is enabled. </summary>
		/// <returns>
		///     <see langword="true" /> if the ASP.NET role management feature is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170019EB RID: 6635
		// (get) Token: 0x0600599C RID: 22940 RVA: 0x00139272 File Offset: 0x00137472
		// (set) Token: 0x0600599D RID: 22941 RVA: 0x00139284 File Offset: 0x00137484
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[RoleManagerSection._propEnabled];
			}
			set
			{
				base[RoleManagerSection._propEnabled] = value;
			}
		}

		/// <summary>Indicates whether a session-based cookie or a persistent cookie is used to cache role names. </summary>
		/// <returns>
		///     <see langword="true" /> to make the role names cookie persistent across browser sessions; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170019EC RID: 6636
		// (get) Token: 0x0600599E RID: 22942 RVA: 0x00139297 File Offset: 0x00137497
		// (set) Token: 0x0600599F RID: 22943 RVA: 0x001392A9 File Offset: 0x001374A9
		[ConfigurationProperty("createPersistentCookie", DefaultValue = false)]
		public bool CreatePersistentCookie
		{
			get
			{
				return (bool)base[RoleManagerSection._propCreatePersistentCookie];
			}
			set
			{
				base[RoleManagerSection._propCreatePersistentCookie] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the current user's roles are cached in a cookie.</summary>
		/// <returns>
		///     <see langword="true" /> if the current user's roles are cached in a cookie; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x060059A0 RID: 22944 RVA: 0x001392BC File Offset: 0x001374BC
		// (set) Token: 0x060059A1 RID: 22945 RVA: 0x001392CE File Offset: 0x001374CE
		[ConfigurationProperty("cacheRolesInCookie", DefaultValue = false)]
		public bool CacheRolesInCookie
		{
			get
			{
				return (bool)base[RoleManagerSection._propUseCookies];
			}
			set
			{
				base[RoleManagerSection._propUseCookies] = value;
			}
		}

		/// <summary>Gets or sets the name of the cookie that is used to cache role names.</summary>
		/// <returns>The name of the cookie used to cache role names. The default is ".ASPXROLES".</returns>
		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x060059A2 RID: 22946 RVA: 0x001392E1 File Offset: 0x001374E1
		// (set) Token: 0x060059A3 RID: 22947 RVA: 0x001392F3 File Offset: 0x001374F3
		[ConfigurationProperty("cookieName", DefaultValue = ".ASPXROLES")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string CookieName
		{
			get
			{
				return (string)base[RoleManagerSection._propCookieName];
			}
			set
			{
				base[RoleManagerSection._propCookieName] = value;
			}
		}

		/// <summary>Gets or sets the number of minutes before the cookie that is used to cache role names expires.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that is the number of minutes before the cookie used to cache role names expires. The default is 30, in minutes.</returns>
		// Token: 0x170019EF RID: 6639
		// (get) Token: 0x060059A4 RID: 22948 RVA: 0x00139301 File Offset: 0x00137501
		// (set) Token: 0x060059A5 RID: 22949 RVA: 0x00139313 File Offset: 0x00137513
		[ConfigurationProperty("cookieTimeout", DefaultValue = "00:30:00")]
		[TypeConverter(typeof(TimeSpanMinutesOrInfiniteConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan CookieTimeout
		{
			get
			{
				return (TimeSpan)base[RoleManagerSection._propCookieTimeout];
			}
			set
			{
				base[RoleManagerSection._propCookieTimeout] = value;
			}
		}

		/// <summary>Gets or sets the virtual path of the cookie that is used to cache role names.</summary>
		/// <returns>The path of the cookie used to store role names. The default is "/".</returns>
		// Token: 0x170019F0 RID: 6640
		// (get) Token: 0x060059A6 RID: 22950 RVA: 0x00139326 File Offset: 0x00137526
		// (set) Token: 0x060059A7 RID: 22951 RVA: 0x00139338 File Offset: 0x00137538
		[ConfigurationProperty("cookiePath", DefaultValue = "/")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string CookiePath
		{
			get
			{
				return (string)base[RoleManagerSection._propCookiePath];
			}
			set
			{
				base[RoleManagerSection._propCookiePath] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the cookie that is used to cache role names requires a Secure Sockets Layer (SSL) connection in order to be returned to the server.</summary>
		/// <returns>
		///     <see langword="true" /> if an SSL connection is needed in order to return to the server the cookie where role names are cached; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x060059A8 RID: 22952 RVA: 0x00139346 File Offset: 0x00137546
		// (set) Token: 0x060059A9 RID: 22953 RVA: 0x00139358 File Offset: 0x00137558
		[ConfigurationProperty("cookieRequireSSL", DefaultValue = false)]
		public bool CookieRequireSSL
		{
			get
			{
				return (bool)base[RoleManagerSection._propCookieRequireSSL];
			}
			set
			{
				base[RoleManagerSection._propCookieRequireSSL] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the cookie that is used to cache role names will be reset periodically. </summary>
		/// <returns>
		///     <see langword="true" /> if the role names cookie expiration date and time will be reset periodically; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170019F2 RID: 6642
		// (get) Token: 0x060059AA RID: 22954 RVA: 0x0013936B File Offset: 0x0013756B
		// (set) Token: 0x060059AB RID: 22955 RVA: 0x0013937D File Offset: 0x0013757D
		[ConfigurationProperty("cookieSlidingExpiration", DefaultValue = true)]
		public bool CookieSlidingExpiration
		{
			get
			{
				return (bool)base[RoleManagerSection._propCookieSlidingExpiration];
			}
			set
			{
				base[RoleManagerSection._propCookieSlidingExpiration] = value;
			}
		}

		/// <summary>Gets or sets the type of security that is used to protect the cookie that caches role names.</summary>
		/// <returns>The type of security protection used within the cookie where role names are cached. The default is <see langword="All" />.</returns>
		// Token: 0x170019F3 RID: 6643
		// (get) Token: 0x060059AC RID: 22956 RVA: 0x00139390 File Offset: 0x00137590
		// (set) Token: 0x060059AD RID: 22957 RVA: 0x001393A2 File Offset: 0x001375A2
		[ConfigurationProperty("cookieProtection", DefaultValue = CookieProtection.All)]
		public CookieProtection CookieProtection
		{
			get
			{
				return (CookieProtection)base[RoleManagerSection._propCookieProtection];
			}
			set
			{
				base[RoleManagerSection._propCookieProtection] = value;
			}
		}

		/// <summary>Gets or sets the name of the default provider that is used to manage roles. </summary>
		/// <returns>The name of a provider in the <see cref="P:System.Web.Configuration.RoleManagerSection.Providers" />. The default is "AspNetSqlRoleProvider".</returns>
		// Token: 0x170019F4 RID: 6644
		// (get) Token: 0x060059AE RID: 22958 RVA: 0x001393B5 File Offset: 0x001375B5
		// (set) Token: 0x060059AF RID: 22959 RVA: 0x001393C7 File Offset: 0x001375C7
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlRoleProvider")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[RoleManagerSection._propDefaultProvider];
			}
			set
			{
				base[RoleManagerSection._propDefaultProvider] = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> object of <see cref="T:System.Configuration.ProviderSettings" /> elements.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> that contains the providers settings defined within the <see langword="providers" /> subsection of the <see langword="roleManager" /> section of the configuration file.</returns>
		// Token: 0x170019F5 RID: 6645
		// (get) Token: 0x060059B0 RID: 22960 RVA: 0x001393D5 File Offset: 0x001375D5
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[RoleManagerSection._propProviders];
			}
		}

		/// <summary>Gets or sets the name of the domain that is associated with the cookie that is used to cache role names. </summary>
		/// <returns>The <see cref="P:System.Web.HttpCookie.Domain" /> of the cookie used to cache role names. The default is an empty string (<see langword="&quot;&quot;" />).</returns>
		// Token: 0x170019F6 RID: 6646
		// (get) Token: 0x060059B1 RID: 22961 RVA: 0x001393E7 File Offset: 0x001375E7
		// (set) Token: 0x060059B2 RID: 22962 RVA: 0x001393F9 File Offset: 0x001375F9
		[ConfigurationProperty("domain")]
		public string Domain
		{
			get
			{
				return (string)base[RoleManagerSection._propDomain];
			}
			set
			{
				base[RoleManagerSection._propDomain] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of roles that ASP.NET caches in the role cookie. </summary>
		/// <returns>A value indicating the maximum number of roles ASP.NET caches in the role cookie. The default is 25.</returns>
		// Token: 0x170019F7 RID: 6647
		// (get) Token: 0x060059B3 RID: 22963 RVA: 0x00139407 File Offset: 0x00137607
		// (set) Token: 0x060059B4 RID: 22964 RVA: 0x00139419 File Offset: 0x00137619
		[ConfigurationProperty("maxCachedResults", DefaultValue = 25)]
		public int MaxCachedResults
		{
			get
			{
				return (int)base[RoleManagerSection._propMaxCachedResults];
			}
			set
			{
				base[RoleManagerSection._propMaxCachedResults] = value;
			}
		}

		// Token: 0x04002F7A RID: 12154
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F7B RID: 12155
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7C RID: 12156
		private static readonly ConfigurationProperty _propUseCookies = new ConfigurationProperty("cacheRolesInCookie", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7D RID: 12157
		private static readonly ConfigurationProperty _propCookieName = new ConfigurationProperty("cookieName", typeof(string), ".ASPXROLES", StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7E RID: 12158
		private static readonly ConfigurationProperty _propCookieTimeout = new ConfigurationProperty("cookieTimeout", typeof(TimeSpan), TimeSpan.FromMinutes(30.0), StdValidatorsAndConverters.TimeSpanMinutesOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7F RID: 12159
		private static readonly ConfigurationProperty _propCookiePath = new ConfigurationProperty("cookiePath", typeof(string), "/", StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F80 RID: 12160
		private static readonly ConfigurationProperty _propCookieRequireSSL = new ConfigurationProperty("cookieRequireSSL", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F81 RID: 12161
		private static readonly ConfigurationProperty _propCookieSlidingExpiration = new ConfigurationProperty("cookieSlidingExpiration", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002F82 RID: 12162
		private static readonly ConfigurationProperty _propCookieProtection = new ConfigurationProperty("cookieProtection", typeof(CookieProtection), CookieProtection.All, ConfigurationPropertyOptions.None);

		// Token: 0x04002F83 RID: 12163
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlRoleProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F84 RID: 12164
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F85 RID: 12165
		private static readonly ConfigurationProperty _propCreatePersistentCookie = new ConfigurationProperty("createPersistentCookie", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F86 RID: 12166
		private static readonly ConfigurationProperty _propDomain = new ConfigurationProperty("domain", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F87 RID: 12167
		private static readonly ConfigurationProperty _propMaxCachedResults = new ConfigurationProperty("maxCachedResults", typeof(int), 25, ConfigurationPropertyOptions.None);

		// Token: 0x02000A46 RID: 2630
		private enum InheritedType
		{
			// Token: 0x04003B0B RID: 15115
			inNeither,
			// Token: 0x04003B0C RID: 15116
			inParent,
			// Token: 0x04003B0D RID: 15117
			inSelf,
			// Token: 0x04003B0E RID: 15118
			inBothSame,
			// Token: 0x04003B0F RID: 15119
			inBothDiff
		}
	}
}
