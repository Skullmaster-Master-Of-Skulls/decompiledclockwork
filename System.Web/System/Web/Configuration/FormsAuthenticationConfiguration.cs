using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures an ASP.NET application to use the <see cref="T:System.Web.Configuration.AuthenticationMode" /> forms modality. </summary>
	// Token: 0x020006DC RID: 1756
	public sealed class FormsAuthenticationConfiguration : ConfigurationElement
	{
		// Token: 0x0600547B RID: 21627 RVA: 0x00127C14 File Offset: 0x00125E14
		static FormsAuthenticationConfiguration()
		{
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propCredentials);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propName);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propLoginUrl);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propDefaultUrl);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propProtection);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propTimeout);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propPath);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propRequireSSL);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propSlidingExpiration);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propCookieless);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propDomain);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propEnableCrossAppRedirects);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propTicketCompatibilityMode);
			FormsAuthenticationConfiguration._properties.Add(FormsAuthenticationConfiguration._propCookieSameSite);
		}

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x0600547D RID: 21629 RVA: 0x00127F1C File Offset: 0x0012611C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationConfiguration._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FormsAuthenticationCredentials" /> collection of user names and passwords.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.FormsAuthenticationCredentials" /> collection that contains the user names and passwords.</returns>
		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x0600547E RID: 21630 RVA: 0x00127F23 File Offset: 0x00126123
		[ConfigurationProperty("credentials")]
		public FormsAuthenticationCredentials Credentials
		{
			get
			{
				return (FormsAuthenticationCredentials)base[FormsAuthenticationConfiguration._propCredentials];
			}
		}

		/// <summary>Gets or sets the cookie name.</summary>
		/// <returns>The name of the HTTP cookie to use for request authentication.</returns>
		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x0600547F RID: 21631 RVA: 0x00127F35 File Offset: 0x00126135
		// (set) Token: 0x06005480 RID: 21632 RVA: 0x00127F47 File Offset: 0x00126147
		[ConfigurationProperty("name", DefaultValue = ".ASPXAUTH")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[FormsAuthenticationConfiguration._propName];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					base[FormsAuthenticationConfiguration._propName] = FormsAuthenticationConfiguration._propName.DefaultValue;
					return;
				}
				base[FormsAuthenticationConfiguration._propName] = value;
			}
		}

		/// <summary>Gets or sets the redirection URL for the request.</summary>
		/// <returns>The URL the request is redirected to when the user is not authenticated. The default value is login.aspx.</returns>
		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x06005481 RID: 21633 RVA: 0x00127F73 File Offset: 0x00126173
		// (set) Token: 0x06005482 RID: 21634 RVA: 0x00127F85 File Offset: 0x00126185
		[ConfigurationProperty("loginUrl", DefaultValue = "login.aspx")]
		[StringValidator(MinLength = 1)]
		public string LoginUrl
		{
			get
			{
				return (string)base[FormsAuthenticationConfiguration._propLoginUrl];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					base[FormsAuthenticationConfiguration._propLoginUrl] = FormsAuthenticationConfiguration._propLoginUrl.DefaultValue;
					return;
				}
				base[FormsAuthenticationConfiguration._propLoginUrl] = value;
			}
		}

		/// <summary>Gets or sets the default URL.</summary>
		/// <returns>The URL to which to redirect the request after authentication. The default value is default.aspx.</returns>
		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x06005483 RID: 21635 RVA: 0x00127FB1 File Offset: 0x001261B1
		// (set) Token: 0x06005484 RID: 21636 RVA: 0x00127FC3 File Offset: 0x001261C3
		[ConfigurationProperty("defaultUrl", DefaultValue = "default.aspx")]
		[StringValidator(MinLength = 1)]
		public string DefaultUrl
		{
			get
			{
				return (string)base[FormsAuthenticationConfiguration._propDefaultUrl];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					base[FormsAuthenticationConfiguration._propDefaultUrl] = FormsAuthenticationConfiguration._propDefaultUrl.DefaultValue;
					return;
				}
				base[FormsAuthenticationConfiguration._propDefaultUrl] = value;
			}
		}

		/// <summary>Gets or sets the encryption type used to encrypt the cookie.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.FormsProtectionEnum" /> enumeration values. The default value is <see langword="All" />.
		///     Note   Be sure to use the default value for this property if you want both data validation and encryption to help protect the cookie. This option uses the configured data-validation algorithm based on the <see langword="machineKey" />. Triple-DES (3DES) is used for encryption, if available and if the key is long enough (48 bytes or more). To improve the protection of your cookie, you may also want to set the <see cref="P:System.Web.Configuration.FormsAuthenticationConfiguration.RequireSSL" /> to <see langword="true" />.</returns>
		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x06005485 RID: 21637 RVA: 0x00127FEF File Offset: 0x001261EF
		// (set) Token: 0x06005486 RID: 21638 RVA: 0x00128001 File Offset: 0x00126201
		[ConfigurationProperty("protection", DefaultValue = FormsProtectionEnum.All)]
		public FormsProtectionEnum Protection
		{
			get
			{
				return (FormsProtectionEnum)base[FormsAuthenticationConfiguration._propProtection];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propProtection] = value;
			}
		}

		/// <summary>Gets or sets the authentication time-out.</summary>
		/// <returns>The amount of time in minutes after which the authentication expires. The default value is 30 minutes.</returns>
		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x06005487 RID: 21639 RVA: 0x00128014 File Offset: 0x00126214
		// (set) Token: 0x06005488 RID: 21640 RVA: 0x00128026 File Offset: 0x00126226
		[ConfigurationProperty("timeout", DefaultValue = "00:30:00")]
		[TimeSpanValidator(MinValueString = "00:01:00", MaxValueString = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanMinutesConverter))]
		public TimeSpan Timeout
		{
			get
			{
				return (TimeSpan)base[FormsAuthenticationConfiguration._propTimeout];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propTimeout] = value;
			}
		}

		/// <summary>Gets or sets the cookie path.</summary>
		/// <returns>The path of the HTTP cookie to use for authentication. The default value is a slash (/), which represents the Web-application root.</returns>
		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06005489 RID: 21641 RVA: 0x00128039 File Offset: 0x00126239
		// (set) Token: 0x0600548A RID: 21642 RVA: 0x0012804B File Offset: 0x0012624B
		[ConfigurationProperty("path", DefaultValue = "/")]
		[StringValidator(MinLength = 1)]
		public string Path
		{
			get
			{
				return (string)base[FormsAuthenticationConfiguration._propPath];
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					base[FormsAuthenticationConfiguration._propPath] = FormsAuthenticationConfiguration._propPath.DefaultValue;
					return;
				}
				base[FormsAuthenticationConfiguration._propPath] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether a Secure Sockets Layer (SSL) connection is required when transmitting authentication information.</summary>
		/// <returns>
		///     <see langword="true" /> if an SSL connection is required; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x0600548B RID: 21643 RVA: 0x00128077 File Offset: 0x00126277
		// (set) Token: 0x0600548C RID: 21644 RVA: 0x00128089 File Offset: 0x00126289
		[ConfigurationProperty("requireSSL", DefaultValue = false)]
		public bool RequireSSL
		{
			get
			{
				return (bool)base[FormsAuthenticationConfiguration._propRequireSSL];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propRequireSSL] = value;
			}
		}

		/// <summary>Gets or sets the authentication sliding expiration.</summary>
		/// <returns>
		///     <see langword="true" /> if the sliding expiration is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x0600548D RID: 21645 RVA: 0x0012809C File Offset: 0x0012629C
		// (set) Token: 0x0600548E RID: 21646 RVA: 0x001280AE File Offset: 0x001262AE
		[ConfigurationProperty("slidingExpiration", DefaultValue = true)]
		public bool SlidingExpiration
		{
			get
			{
				return (bool)base[FormsAuthenticationConfiguration._propSlidingExpiration];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propSlidingExpiration] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether authenticated users can be redirected to URLS in other applications.</summary>
		/// <returns>true if authenticated users can be redirected to URLs in other applications; otherwise false. The default is false.</returns>
		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x0600548F RID: 21647 RVA: 0x001280C1 File Offset: 0x001262C1
		// (set) Token: 0x06005490 RID: 21648 RVA: 0x001280D3 File Offset: 0x001262D3
		[ConfigurationProperty("enableCrossAppRedirects", DefaultValue = false)]
		public bool EnableCrossAppRedirects
		{
			get
			{
				return (bool)base[FormsAuthenticationConfiguration._propEnableCrossAppRedirects];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propEnableCrossAppRedirects] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether forms-based authentication should use cookies.</summary>
		/// <returns>One of the <see cref="T:System.Web.HttpCookieMode" /> values. The default value is <see cref="F:System.Web.HttpCookieMode.UseDeviceProfile" />.</returns>
		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06005491 RID: 21649 RVA: 0x001280E6 File Offset: 0x001262E6
		// (set) Token: 0x06005492 RID: 21650 RVA: 0x001280F8 File Offset: 0x001262F8
		[ConfigurationProperty("cookieless", DefaultValue = HttpCookieMode.UseDeviceProfile)]
		public HttpCookieMode Cookieless
		{
			get
			{
				return (HttpCookieMode)base[FormsAuthenticationConfiguration._propCookieless];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propCookieless] = value;
			}
		}

		/// <summary>Gets or sets the domain name to be sent with forms authentication cookies.</summary>
		/// <returns>The name of the domain for the outgoing forms authentication cookies. Default is an empty string.</returns>
		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06005493 RID: 21651 RVA: 0x0012810B File Offset: 0x0012630B
		// (set) Token: 0x06005494 RID: 21652 RVA: 0x0012811D File Offset: 0x0012631D
		[ConfigurationProperty("domain", DefaultValue = "")]
		public string Domain
		{
			get
			{
				return (string)base[FormsAuthenticationConfiguration._propDomain];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propDomain] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to use Coordinated Universal Time (UTC) or local time for the ticket expiration date.</summary>
		/// <returns>The ticket expiration-date compatibility mode.</returns>
		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06005495 RID: 21653 RVA: 0x0012812B File Offset: 0x0012632B
		// (set) Token: 0x06005496 RID: 21654 RVA: 0x0012813D File Offset: 0x0012633D
		[ConfigurationProperty("ticketCompatibilityMode", DefaultValue = TicketCompatibilityMode.Framework20)]
		public TicketCompatibilityMode TicketCompatibilityMode
		{
			get
			{
				return (TicketCompatibilityMode)base[FormsAuthenticationConfiguration._propTicketCompatibilityMode];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propTicketCompatibilityMode] = value;
			}
		}

		/// <summary>Gets or sets the value for the SameSite attribute of the cookie.</summary>
		/// <returns>One of the enumeration values that represents the enforcement mode of the cookie. If the application targets the .NET Framework 4.7.2 or later versions, the default value is <see cref="F:System.Web.SameSiteMode.Lax" />; otherwise, the default value is <see cref="F:System.Web.SameSiteMode.None" />.</returns>
		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06005497 RID: 21655 RVA: 0x00128150 File Offset: 0x00126350
		// (set) Token: 0x06005498 RID: 21656 RVA: 0x00128162 File Offset: 0x00126362
		[ConfigurationProperty("cookieSameSite")]
		public SameSiteMode CookieSameSite
		{
			get
			{
				return (SameSiteMode)base[FormsAuthenticationConfiguration._propCookieSameSite];
			}
			set
			{
				base[FormsAuthenticationConfiguration._propCookieSameSite] = value;
			}
		}

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x06005499 RID: 21657 RVA: 0x00128175 File Offset: 0x00126375
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return FormsAuthenticationConfiguration.s_elemProperty;
			}
		}

		// Token: 0x0600549A RID: 21658 RVA: 0x0012817C File Offset: 0x0012637C
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("forms");
			}
			FormsAuthenticationConfiguration formsAuthenticationConfiguration = (FormsAuthenticationConfiguration)value;
			if (StringUtil.StringStartsWith(formsAuthenticationConfiguration.LoginUrl, "\\\\") || (formsAuthenticationConfiguration.LoginUrl.Length > 1 && formsAuthenticationConfiguration.LoginUrl[1] == ':'))
			{
				throw new ConfigurationErrorsException(SR.GetString("Auth_bad_url"), formsAuthenticationConfiguration.ElementInformation.Properties["loginUrl"].Source, formsAuthenticationConfiguration.ElementInformation.Properties["loginUrl"].LineNumber);
			}
			if (StringUtil.StringStartsWith(formsAuthenticationConfiguration.DefaultUrl, "\\\\") || (formsAuthenticationConfiguration.DefaultUrl.Length > 1 && formsAuthenticationConfiguration.DefaultUrl[1] == ':'))
			{
				throw new ConfigurationErrorsException(SR.GetString("Auth_bad_url"), formsAuthenticationConfiguration.ElementInformation.Properties["defaultUrl"].Source, formsAuthenticationConfiguration.ElementInformation.Properties["defaultUrl"].LineNumber);
			}
		}

		// Token: 0x04002C55 RID: 11349
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(FormsAuthenticationConfiguration), new ValidatorCallback(FormsAuthenticationConfiguration.Validate)));

		// Token: 0x04002C56 RID: 11350
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C57 RID: 11351
		private static readonly ConfigurationProperty _propCredentials = new ConfigurationProperty("credentials", typeof(FormsAuthenticationCredentials), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002C58 RID: 11352
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), ".ASPXAUTH", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C59 RID: 11353
		private static readonly ConfigurationProperty _propLoginUrl = new ConfigurationProperty("loginUrl", typeof(string), "login.aspx", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C5A RID: 11354
		private static readonly ConfigurationProperty _propDefaultUrl = new ConfigurationProperty("defaultUrl", typeof(string), "default.aspx", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C5B RID: 11355
		private static readonly ConfigurationProperty _propProtection = new ConfigurationProperty("protection", typeof(FormsProtectionEnum), FormsProtectionEnum.All, ConfigurationPropertyOptions.None);

		// Token: 0x04002C5C RID: 11356
		private static readonly ConfigurationProperty _propTimeout = new ConfigurationProperty("timeout", typeof(TimeSpan), TimeSpan.FromMinutes(30.0), StdValidatorsAndConverters.TimeSpanMinutesConverter, new TimeSpanValidator(TimeSpan.FromMinutes(1.0), TimeSpan.MaxValue), ConfigurationPropertyOptions.None);

		// Token: 0x04002C5D RID: 11357
		private static readonly ConfigurationProperty _propPath = new ConfigurationProperty("path", typeof(string), "/", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C5E RID: 11358
		private static readonly ConfigurationProperty _propRequireSSL = new ConfigurationProperty("requireSSL", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C5F RID: 11359
		private static readonly ConfigurationProperty _propSlidingExpiration = new ConfigurationProperty("slidingExpiration", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002C60 RID: 11360
		private static readonly ConfigurationProperty _propCookieless = new ConfigurationProperty("cookieless", typeof(HttpCookieMode), HttpCookieMode.UseDeviceProfile, ConfigurationPropertyOptions.None);

		// Token: 0x04002C61 RID: 11361
		private static readonly ConfigurationProperty _propDomain = new ConfigurationProperty("domain", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002C62 RID: 11362
		private static readonly ConfigurationProperty _propEnableCrossAppRedirects = new ConfigurationProperty("enableCrossAppRedirects", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C63 RID: 11363
		private static readonly ConfigurationProperty _propTicketCompatibilityMode = new ConfigurationProperty("ticketCompatibilityMode", typeof(TicketCompatibilityMode), TicketCompatibilityMode.Framework20, ConfigurationPropertyOptions.None);

		// Token: 0x04002C64 RID: 11364
		private static readonly ConfigurationProperty _propCookieSameSite = new ConfigurationProperty("cookieSameSite", typeof(SameSiteMode), SameSiteMode.Lax, new SameSiteConverter(), null, ConfigurationPropertyOptions.None);
	}
}
