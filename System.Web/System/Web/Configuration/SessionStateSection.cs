using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.SessionState;

namespace System.Web.Configuration
{
	/// <summary>Configures the session state for a Web application.</summary>
	// Token: 0x02000752 RID: 1874
	public sealed class SessionStateSection : ConfigurationSection
	{
		// Token: 0x06005A3E RID: 23102 RVA: 0x0013A630 File Offset: 0x00138830
		static SessionStateSection()
		{
			SessionStateSection._properties.Add(SessionStateSection._propMode);
			SessionStateSection._properties.Add(SessionStateSection._propStateConnectionString);
			SessionStateSection._properties.Add(SessionStateSection._propStateNetworkTimeout);
			SessionStateSection._properties.Add(SessionStateSection._propSqlConnectionString);
			SessionStateSection._properties.Add(SessionStateSection._propSqlCommandTimeout);
			SessionStateSection._properties.Add(SessionStateSection._propSqlConnectionRetryInterval);
			SessionStateSection._properties.Add(SessionStateSection._propCustomProvider);
			SessionStateSection._properties.Add(SessionStateSection._propCookieless);
			SessionStateSection._properties.Add(SessionStateSection._propCookieName);
			SessionStateSection._properties.Add(SessionStateSection._propTimeout);
			SessionStateSection._properties.Add(SessionStateSection._propAllowCustomSqlDatabase);
			SessionStateSection._properties.Add(SessionStateSection._propCompressionEnabled);
			SessionStateSection._properties.Add(SessionStateSection._propProviders);
			SessionStateSection._properties.Add(SessionStateSection._propRegenerateExpiredSessionId);
			SessionStateSection._properties.Add(SessionStateSection._propPartitionResolverType);
			SessionStateSection._properties.Add(SessionStateSection._propUseHostingIdentity);
			SessionStateSection._properties.Add(SessionStateSection._propSessionIDManagerType);
			SessionStateSection._properties.Add(SessionStateSection._propCookieSameSite);
		}

		// Token: 0x17001A3B RID: 6715
		// (get) Token: 0x06005A40 RID: 23104 RVA: 0x0013AA34 File Offset: 0x00138C34
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SessionStateSection._properties;
			}
		}

		/// <summary>Gets or sets a value specifying where to store the session state.</summary>
		/// <returns>One of the <see cref="T:System.Web.SessionState.SessionStateMode" /> values. The default value is <see cref="F:System.Web.SessionState.SessionStateMode.InProc" />.</returns>
		// Token: 0x17001A3C RID: 6716
		// (get) Token: 0x06005A41 RID: 23105 RVA: 0x0013AA3B File Offset: 0x00138C3B
		// (set) Token: 0x06005A42 RID: 23106 RVA: 0x0013AA4D File Offset: 0x00138C4D
		[ConfigurationProperty("mode", DefaultValue = SessionStateMode.InProc)]
		public SessionStateMode Mode
		{
			get
			{
				return (SessionStateMode)base[SessionStateSection._propMode];
			}
			set
			{
				base[SessionStateSection._propMode] = value;
			}
		}

		/// <summary>Gets or sets the state server connection string.</summary>
		/// <returns>The state server connection string.</returns>
		// Token: 0x17001A3D RID: 6717
		// (get) Token: 0x06005A43 RID: 23107 RVA: 0x0013AA60 File Offset: 0x00138C60
		// (set) Token: 0x06005A44 RID: 23108 RVA: 0x0013AA72 File Offset: 0x00138C72
		[ConfigurationProperty("stateConnectionString", DefaultValue = "tcpip=loopback:42424")]
		public string StateConnectionString
		{
			get
			{
				return (string)base[SessionStateSection._propStateConnectionString];
			}
			set
			{
				base[SessionStateSection._propStateConnectionString] = value;
			}
		}

		/// <summary>Gets or sets the amount of time the network connection between the Web server and the state server can remain idle. </summary>
		/// <returns>The time, in seconds, that the network connection between the Web server and the state server can remain idle before the session is abandoned. The default value is 10 seconds.</returns>
		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x06005A45 RID: 23109 RVA: 0x0013AA80 File Offset: 0x00138C80
		// (set) Token: 0x06005A46 RID: 23110 RVA: 0x0013AA92 File Offset: 0x00138C92
		[ConfigurationProperty("stateNetworkTimeout", DefaultValue = "00:00:10")]
		[TypeConverter(typeof(TimeSpanSecondsOrInfiniteConverter))]
		public TimeSpan StateNetworkTimeout
		{
			get
			{
				return (TimeSpan)base[SessionStateSection._propStateNetworkTimeout];
			}
			set
			{
				base[SessionStateSection._propStateNetworkTimeout] = value;
			}
		}

		/// <summary>Gets or sets the SQL connection string.</summary>
		/// <returns>The SQL connection string. Its default value is the generic string: "data source=127.0.0.1;Integrated Security=SSPI"</returns>
		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x06005A47 RID: 23111 RVA: 0x0013AAA5 File Offset: 0x00138CA5
		// (set) Token: 0x06005A48 RID: 23112 RVA: 0x0013AAB7 File Offset: 0x00138CB7
		[ConfigurationProperty("sqlConnectionString", DefaultValue = "data source=localhost;Integrated Security=SSPI")]
		public string SqlConnectionString
		{
			get
			{
				return (string)base[SessionStateSection._propSqlConnectionString];
			}
			set
			{
				base[SessionStateSection._propSqlConnectionString] = value;
			}
		}

		/// <summary>Gets or sets the duration time-out for the SQL commands using the SQL Server session state mode.</summary>
		/// <returns>The amount of time, in seconds, after which a SQL command will time out. The default is 30 seconds.</returns>
		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x06005A49 RID: 23113 RVA: 0x0013AAC5 File Offset: 0x00138CC5
		// (set) Token: 0x06005A4A RID: 23114 RVA: 0x0013AAD7 File Offset: 0x00138CD7
		[ConfigurationProperty("sqlCommandTimeout", DefaultValue = "00:00:30")]
		[TypeConverter(typeof(TimeSpanSecondsOrInfiniteConverter))]
		public TimeSpan SqlCommandTimeout
		{
			get
			{
				return (TimeSpan)base[SessionStateSection._propSqlCommandTimeout];
			}
			set
			{
				base[SessionStateSection._propSqlCommandTimeout] = value;
			}
		}

		/// <summary>Gets or sets the time interval that should elapse before ASP.NET reconnects to the database.</summary>
		/// <returns>The time interval that should elapse before ASP.NET reconnects to the database.</returns>
		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x06005A4B RID: 23115 RVA: 0x0013AAEA File Offset: 0x00138CEA
		// (set) Token: 0x06005A4C RID: 23116 RVA: 0x0013AAFC File Offset: 0x00138CFC
		[ConfigurationProperty("sqlConnectionRetryInterval", DefaultValue = "00:00:00")]
		[TypeConverter(typeof(TimeSpanSecondsOrInfiniteConverter))]
		public TimeSpan SqlConnectionRetryInterval
		{
			get
			{
				return (TimeSpan)base[SessionStateSection._propSqlConnectionRetryInterval];
			}
			set
			{
				base[SessionStateSection._propSqlConnectionRetryInterval] = value;
			}
		}

		/// <summary>Gets or sets the name of the custom provider from the <see cref="P:System.Web.Configuration.SessionStateSection.Providers" /> collection.</summary>
		/// <returns>The custom provider name.</returns>
		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x06005A4D RID: 23117 RVA: 0x0013AB0F File Offset: 0x00138D0F
		// (set) Token: 0x06005A4E RID: 23118 RVA: 0x0013AB21 File Offset: 0x00138D21
		[ConfigurationProperty("customProvider", DefaultValue = "")]
		public string CustomProvider
		{
			get
			{
				return (string)base[SessionStateSection._propCustomProvider];
			}
			set
			{
				base[SessionStateSection._propCustomProvider] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether cookies are used to identify client sessions.</summary>
		/// <returns>
		///     <see langword="true" /> if all requests are treated as cookieless, or <see langword="false" /> if no requests are treated as cookieless, or one of the <see cref="T:System.Web.HttpCookieMode" /> values. The default value in ASP.NET version 2.0 is <see cref="F:System.Web.HttpCookieMode.AutoDetect" />. In earlier versions, the default value was <see langword="false" />.</returns>
		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x06005A4F RID: 23119 RVA: 0x0013AB2F File Offset: 0x00138D2F
		// (set) Token: 0x06005A50 RID: 23120 RVA: 0x0013AB62 File Offset: 0x00138D62
		[ConfigurationProperty("cookieless")]
		public HttpCookieMode Cookieless
		{
			get
			{
				if (!this.cookielessCached)
				{
					this.cookielessCache = this.ConvertToCookieMode((string)base[SessionStateSection._propCookieless]);
					this.cookielessCached = true;
				}
				return this.cookielessCache;
			}
			set
			{
				base[SessionStateSection._propCookieless] = value.ToString();
				this.cookielessCache = value;
			}
		}

		/// <summary>Gets or sets the cookie name.</summary>
		/// <returns>The name of the HTTP cookie to use for session identification.</returns>
		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x06005A51 RID: 23121 RVA: 0x0013AB83 File Offset: 0x00138D83
		// (set) Token: 0x06005A52 RID: 23122 RVA: 0x0013AB95 File Offset: 0x00138D95
		[ConfigurationProperty("cookieName", DefaultValue = "ASP.NET_SessionId")]
		public string CookieName
		{
			get
			{
				return (string)base[SessionStateSection._propCookieName];
			}
			set
			{
				base[SessionStateSection._propCookieName] = value;
			}
		}

		/// <summary>Gets or sets the session time-out</summary>
		/// <returns>The session time-out, in minutes. The default value is 20 minutes.</returns>
		// Token: 0x17001A45 RID: 6725
		// (get) Token: 0x06005A53 RID: 23123 RVA: 0x0013ABA3 File Offset: 0x00138DA3
		// (set) Token: 0x06005A54 RID: 23124 RVA: 0x0013ABB5 File Offset: 0x00138DB5
		[ConfigurationProperty("timeout", DefaultValue = "00:20:00")]
		[TypeConverter(typeof(TimeSpanMinutesOrInfiniteConverter))]
		[TimeSpanValidator(MinValueString = "00:01:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan Timeout
		{
			get
			{
				return (TimeSpan)base[SessionStateSection._propTimeout];
			}
			set
			{
				base[SessionStateSection._propTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the user can specify the initial catalog value in the <see cref="P:System.Web.Configuration.SessionStateSection.SqlConnectionString" /> property.</summary>
		/// <returns>
		///     <see langword="true" /> if the user is allowed to specify the catalog; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001A46 RID: 6726
		// (get) Token: 0x06005A55 RID: 23125 RVA: 0x0013ABC8 File Offset: 0x00138DC8
		// (set) Token: 0x06005A56 RID: 23126 RVA: 0x0013ABDA File Offset: 0x00138DDA
		[ConfigurationProperty("allowCustomSqlDatabase", DefaultValue = false)]
		public bool AllowCustomSqlDatabase
		{
			get
			{
				return (bool)base[SessionStateSection._propAllowCustomSqlDatabase];
			}
			set
			{
				base[SessionStateSection._propAllowCustomSqlDatabase] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether compression is enabled for session-state data.</summary>
		/// <returns>
		///     <see langword="true" /> if compression is enabled; otherwise <see langword="false" />. The default is <see langword="false" />. </returns>
		// Token: 0x17001A47 RID: 6727
		// (get) Token: 0x06005A57 RID: 23127 RVA: 0x0013ABED File Offset: 0x00138DED
		// (set) Token: 0x06005A58 RID: 23128 RVA: 0x0013ABFF File Offset: 0x00138DFF
		[ConfigurationProperty("compressionEnabled", DefaultValue = false)]
		public bool CompressionEnabled
		{
			get
			{
				return (bool)base[SessionStateSection._propCompressionEnabled];
			}
			set
			{
				base[SessionStateSection._propCompressionEnabled] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the session Id will be re-issued when an expired session ID is specified by the client.</summary>
		/// <returns>
		///     <see langword="true" /> if the session ID must be regenerated; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17001A48 RID: 6728
		// (get) Token: 0x06005A59 RID: 23129 RVA: 0x0013AC12 File Offset: 0x00138E12
		// (set) Token: 0x06005A5A RID: 23130 RVA: 0x0013AC3F File Offset: 0x00138E3F
		[ConfigurationProperty("regenerateExpiredSessionId", DefaultValue = true)]
		public bool RegenerateExpiredSessionId
		{
			get
			{
				if (!this.regenerateExpiredSessionIdCached)
				{
					this.regenerateExpiredSessionIdCache = (bool)base[SessionStateSection._propRegenerateExpiredSessionId];
					this.regenerateExpiredSessionIdCached = true;
				}
				return this.regenerateExpiredSessionIdCache;
			}
			set
			{
				base[SessionStateSection._propRegenerateExpiredSessionId] = value;
				this.regenerateExpiredSessionIdCache = value;
			}
		}

		/// <summary>Gets the current <see cref="T:System.Configuration.ProviderSettingsCollection" /> providers.</summary>
		/// <returns>The collection containing the <see cref="T:System.Web.Configuration.SessionStateSection" /> providers.</returns>
		// Token: 0x17001A49 RID: 6729
		// (get) Token: 0x06005A5B RID: 23131 RVA: 0x0013AC59 File Offset: 0x00138E59
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[SessionStateSection._propProviders];
			}
		}

		/// <summary>Gets or sets a value specifying where to store the session state.</summary>
		/// <returns>A value specifying where to store the session state, or an empty string ("").</returns>
		// Token: 0x17001A4A RID: 6730
		// (get) Token: 0x06005A5C RID: 23132 RVA: 0x0013AC6B File Offset: 0x00138E6B
		// (set) Token: 0x06005A5D RID: 23133 RVA: 0x0013AC7D File Offset: 0x00138E7D
		[ConfigurationProperty("partitionResolverType", DefaultValue = "")]
		public string PartitionResolverType
		{
			get
			{
				return (string)base[SessionStateSection._propPartitionResolverType];
			}
			set
			{
				base[SessionStateSection._propPartitionResolverType] = value;
			}
		}

		/// <summary>Gets or sets a value specifying the whether the session state will use client impersonation when available, or will always revert to the hosting identity.</summary>
		/// <returns>
		///     <see langword="true" /> if Web application should revert to hosting identity; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17001A4B RID: 6731
		// (get) Token: 0x06005A5E RID: 23134 RVA: 0x0013AC8B File Offset: 0x00138E8B
		// (set) Token: 0x06005A5F RID: 23135 RVA: 0x0013AC9D File Offset: 0x00138E9D
		[ConfigurationProperty("useHostingIdentity", DefaultValue = true)]
		public bool UseHostingIdentity
		{
			get
			{
				return (bool)base[SessionStateSection._propUseHostingIdentity];
			}
			set
			{
				base[SessionStateSection._propUseHostingIdentity] = value;
			}
		}

		/// <summary>Gets or sets a value specifying the fully qualified type of session ID Manager.</summary>
		/// <returns>A fully qualified type of session ID Manager.</returns>
		// Token: 0x17001A4C RID: 6732
		// (get) Token: 0x06005A60 RID: 23136 RVA: 0x0013ACB0 File Offset: 0x00138EB0
		// (set) Token: 0x06005A61 RID: 23137 RVA: 0x0013ACC2 File Offset: 0x00138EC2
		[ConfigurationProperty("sessionIDManagerType", DefaultValue = "")]
		public string SessionIDManagerType
		{
			get
			{
				return (string)base[SessionStateSection._propSessionIDManagerType];
			}
			set
			{
				base[SessionStateSection._propSessionIDManagerType] = value;
			}
		}

		/// <summary>Gets or sets the value for the SameSite attribute of the cookie.</summary>
		/// <returns>One of the enumeration values that represents the enforcement mode of the cookie. If the application targets the .NET Framework 4.7.2 or later versions, the default value is <see cref="F:System.Web.SameSiteMode.Lax" />; otherwise, the default value is <see cref="F:System.Web.SameSiteMode.None" />.</returns>
		// Token: 0x17001A4D RID: 6733
		// (get) Token: 0x06005A62 RID: 23138 RVA: 0x0013ACD0 File Offset: 0x00138ED0
		// (set) Token: 0x06005A63 RID: 23139 RVA: 0x0013ACE2 File Offset: 0x00138EE2
		[ConfigurationProperty("cookieSameSite")]
		public SameSiteMode CookieSameSite
		{
			get
			{
				return (SameSiteMode)base[SessionStateSection._propCookieSameSite];
			}
			set
			{
				base[SessionStateSection._propCookieSameSite] = value;
			}
		}

		// Token: 0x06005A64 RID: 23140 RVA: 0x0013ACF8 File Offset: 0x00138EF8
		private HttpCookieMode ConvertToCookieMode(string s)
		{
			if (s == "true")
			{
				return HttpCookieMode.UseUri;
			}
			if (s == "false")
			{
				return HttpCookieMode.UseCookies;
			}
			Type typeFromHandle = typeof(HttpCookieMode);
			if (Enum.IsDefined(typeFromHandle, s))
			{
				return (HttpCookieMode)((int)Enum.Parse(typeFromHandle, s));
			}
			string text = "true, false";
			foreach (string text2 in Enum.GetNames(typeFromHandle))
			{
				if (text == null)
				{
					text = text2;
				}
				else
				{
					text = text + ", " + text2;
				}
			}
			throw new ConfigurationErrorsException(SR.GetString("Invalid_enum_attribute", new object[] { "cookieless", text }), base.ElementInformation.Properties["cookieless"].Source, base.ElementInformation.Properties["cookieless"].LineNumber);
		}

		// Token: 0x06005A65 RID: 23141 RVA: 0x0013ADDD File Offset: 0x00138FDD
		protected override void PostDeserialize()
		{
			this.ConvertToCookieMode((string)base[SessionStateSection._propCookieless]);
		}

		// Token: 0x17001A4E RID: 6734
		// (get) Token: 0x06005A66 RID: 23142 RVA: 0x0013ADF6 File Offset: 0x00138FF6
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return SessionStateSection.s_elemProperty;
			}
		}

		// Token: 0x06005A67 RID: 23143 RVA: 0x0013AE00 File Offset: 0x00139000
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("sessionState");
			}
			SessionStateSection sessionStateSection = (SessionStateSection)value;
			if (sessionStateSection.Timeout.TotalMinutes > 525600.0 && (sessionStateSection.Mode == SessionStateMode.InProc || sessionStateSection.Mode == SessionStateMode.StateServer))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_cache_based_session_timeout"), sessionStateSection.ElementInformation.Properties["timeout"].Source, sessionStateSection.ElementInformation.Properties["timeout"].LineNumber);
			}
		}

		// Token: 0x04002FD1 RID: 12241
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(SessionStateSection), new ValidatorCallback(SessionStateSection.Validate)));

		// Token: 0x04002FD2 RID: 12242
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FD3 RID: 12243
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(SessionStateMode), SessionStateMode.InProc, ConfigurationPropertyOptions.None);

		// Token: 0x04002FD4 RID: 12244
		private static readonly ConfigurationProperty _propStateConnectionString = new ConfigurationProperty("stateConnectionString", typeof(string), "tcpip=loopback:42424", ConfigurationPropertyOptions.None);

		// Token: 0x04002FD5 RID: 12245
		private static readonly ConfigurationProperty _propStateNetworkTimeout = new ConfigurationProperty("stateNetworkTimeout", typeof(TimeSpan), TimeSpan.FromSeconds(10.0), StdValidatorsAndConverters.TimeSpanSecondsOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FD6 RID: 12246
		private static readonly ConfigurationProperty _propSqlConnectionString = new ConfigurationProperty("sqlConnectionString", typeof(string), "data source=localhost;Integrated Security=SSPI", ConfigurationPropertyOptions.None);

		// Token: 0x04002FD7 RID: 12247
		private static readonly ConfigurationProperty _propSqlCommandTimeout = new ConfigurationProperty("sqlCommandTimeout", typeof(TimeSpan), TimeSpan.FromSeconds(30.0), StdValidatorsAndConverters.TimeSpanSecondsOrInfiniteConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FD8 RID: 12248
		private static readonly ConfigurationProperty _propSqlConnectionRetryInterval = new ConfigurationProperty("sqlConnectionRetryInterval", typeof(TimeSpan), TimeSpan.FromSeconds(0.0), StdValidatorsAndConverters.TimeSpanSecondsOrInfiniteConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FD9 RID: 12249
		private static readonly ConfigurationProperty _propCustomProvider = new ConfigurationProperty("customProvider", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FDA RID: 12250
		private static readonly ConfigurationProperty _propCookieless = new ConfigurationProperty("cookieless", typeof(string), HttpCookieMode.UseCookies.ToString(), ConfigurationPropertyOptions.None);

		// Token: 0x04002FDB RID: 12251
		private static readonly ConfigurationProperty _propCookieName = new ConfigurationProperty("cookieName", typeof(string), "ASP.NET_SessionId", ConfigurationPropertyOptions.None);

		// Token: 0x04002FDC RID: 12252
		private static readonly ConfigurationProperty _propTimeout = new ConfigurationProperty("timeout", typeof(TimeSpan), TimeSpan.FromMinutes(20.0), StdValidatorsAndConverters.TimeSpanMinutesOrInfiniteConverter, new TimeSpanValidator(TimeSpan.FromMinutes(1.0), TimeSpan.MaxValue), ConfigurationPropertyOptions.None);

		// Token: 0x04002FDD RID: 12253
		private static readonly ConfigurationProperty _propAllowCustomSqlDatabase = new ConfigurationProperty("allowCustomSqlDatabase", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002FDE RID: 12254
		private static readonly ConfigurationProperty _propCompressionEnabled = new ConfigurationProperty("compressionEnabled", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002FDF RID: 12255
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FE0 RID: 12256
		private static readonly ConfigurationProperty _propRegenerateExpiredSessionId = new ConfigurationProperty("regenerateExpiredSessionId", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002FE1 RID: 12257
		private static readonly ConfigurationProperty _propPartitionResolverType = new ConfigurationProperty("partitionResolverType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FE2 RID: 12258
		private static readonly ConfigurationProperty _propUseHostingIdentity = new ConfigurationProperty("useHostingIdentity", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002FE3 RID: 12259
		private static readonly ConfigurationProperty _propSessionIDManagerType = new ConfigurationProperty("sessionIDManagerType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FE4 RID: 12260
		private static readonly ConfigurationProperty _propCookieSameSite = new ConfigurationProperty("cookieSameSite", typeof(SameSiteMode), SameSiteMode.Lax, new SameSiteConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FE5 RID: 12261
		private HttpCookieMode cookielessCache = HttpCookieMode.UseCookies;

		// Token: 0x04002FE6 RID: 12262
		private bool cookielessCached;

		// Token: 0x04002FE7 RID: 12263
		private bool regenerateExpiredSessionIdCache;

		// Token: 0x04002FE8 RID: 12264
		private bool regenerateExpiredSessionIdCached;
	}
}
