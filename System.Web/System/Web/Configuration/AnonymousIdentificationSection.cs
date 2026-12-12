using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Security;

namespace System.Web.Configuration
{
	/// <summary>Configures anonymous identification for users that are not authenticated. This class cannot be inherited.</summary>
	// Token: 0x02000698 RID: 1688
	public sealed class AnonymousIdentificationSection : ConfigurationSection
	{
		// Token: 0x0600512F RID: 20783 RVA: 0x0011765C File Offset: 0x0011585C
		static AnonymousIdentificationSection()
		{
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propEnabled);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookieName);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookieTimeout);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookiePath);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookieRequireSSL);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookieSlidingExpiration);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookieProtection);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propCookieless);
			AnonymousIdentificationSection._properties.Add(AnonymousIdentificationSection._propDomain);
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06005131 RID: 20785 RVA: 0x0011783E File Offset: 0x00115A3E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AnonymousIdentificationSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether anonymous identification is enabled. </summary>
		/// <returns>
		///     <see langword="true" /> if anonymous identification is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06005132 RID: 20786 RVA: 0x00117845 File Offset: 0x00115A45
		// (set) Token: 0x06005133 RID: 20787 RVA: 0x00117857 File Offset: 0x00115A57
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[AnonymousIdentificationSection._propEnabled];
			}
			set
			{
				base[AnonymousIdentificationSection._propEnabled] = value;
			}
		}

		/// <summary>Gets or sets the cookie name.</summary>
		/// <returns>The name of the cookie. The default value is ".ASPXANONYMOUS".</returns>
		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06005134 RID: 20788 RVA: 0x0011786A File Offset: 0x00115A6A
		// (set) Token: 0x06005135 RID: 20789 RVA: 0x0011787C File Offset: 0x00115A7C
		[ConfigurationProperty("cookieName", DefaultValue = ".ASPXANONYMOUS")]
		[StringValidator(MinLength = 1)]
		public string CookieName
		{
			get
			{
				return (string)base[AnonymousIdentificationSection._propCookieName];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookieName] = value;
			}
		}

		/// <summary>Gets or sets the amount of time, in minutes, after which the authentication expires.</summary>
		/// <returns>The amount of time, in minutes, after which the authentication expires. The default value is 100000.</returns>
		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x06005136 RID: 20790 RVA: 0x0011788A File Offset: 0x00115A8A
		// (set) Token: 0x06005137 RID: 20791 RVA: 0x0011789C File Offset: 0x00115A9C
		[ConfigurationProperty("cookieTimeout", DefaultValue = "69.10:40:00")]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanMinutesOrInfiniteConverter))]
		public TimeSpan CookieTimeout
		{
			get
			{
				return (TimeSpan)base[AnonymousIdentificationSection._propCookieTimeout];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookieTimeout] = value;
			}
		}

		/// <summary>Gets or sets the path where the cookie is stored.</summary>
		/// <returns>The path of the HTTP cookie to use for the user's anonymous identification. The default value is a slash (/), which represents the Web application root.</returns>
		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x06005138 RID: 20792 RVA: 0x001178AF File Offset: 0x00115AAF
		// (set) Token: 0x06005139 RID: 20793 RVA: 0x001178C1 File Offset: 0x00115AC1
		[ConfigurationProperty("cookiePath", DefaultValue = "/")]
		[StringValidator(MinLength = 1)]
		public string CookiePath
		{
			get
			{
				return (string)base[AnonymousIdentificationSection._propCookiePath];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookiePath] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether a Secure Sockets Layer (SSL) connection is required when transmitting authentication information.</summary>
		/// <returns>
		///     <see langword="true" /> if an SSL connection is required; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x0600513A RID: 20794 RVA: 0x001178CF File Offset: 0x00115ACF
		// (set) Token: 0x0600513B RID: 20795 RVA: 0x001178E1 File Offset: 0x00115AE1
		[ConfigurationProperty("cookieRequireSSL", DefaultValue = false)]
		public bool CookieRequireSSL
		{
			get
			{
				return (bool)base[AnonymousIdentificationSection._propCookieRequireSSL];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookieRequireSSL] = value;
			}
		}

		/// <summary>Gets or sets whether the cookie time-out value is reset on each request.</summary>
		/// <returns>
		///     <see langword="true" /> if the sliding expiration is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x0600513C RID: 20796 RVA: 0x001178F4 File Offset: 0x00115AF4
		// (set) Token: 0x0600513D RID: 20797 RVA: 0x00117906 File Offset: 0x00115B06
		[ConfigurationProperty("cookieSlidingExpiration", DefaultValue = true)]
		public bool CookieSlidingExpiration
		{
			get
			{
				return (bool)base[AnonymousIdentificationSection._propCookieSlidingExpiration];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookieSlidingExpiration] = value;
			}
		}

		/// <summary>Gets or sets the encryption type used to encrypt the cookie.</summary>
		/// <returns>One of the <see cref="T:System.Web.Security.CookieProtection" /> values. The default value is <see cref="F:System.Web.Security.CookieProtection.All" />.</returns>
		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x0600513E RID: 20798 RVA: 0x00117919 File Offset: 0x00115B19
		// (set) Token: 0x0600513F RID: 20799 RVA: 0x0011792B File Offset: 0x00115B2B
		[ConfigurationProperty("cookieProtection", DefaultValue = CookieProtection.Validation)]
		public CookieProtection CookieProtection
		{
			get
			{
				return (CookieProtection)base[AnonymousIdentificationSection._propCookieProtection];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookieProtection] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use cookies.</summary>
		/// <returns>One of the <see cref="T:System.Web.HttpCookieMode" /> values. The default value is <see cref="F:System.Web.HttpCookieMode.UseDeviceProfile" />. </returns>
		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06005140 RID: 20800 RVA: 0x0011793E File Offset: 0x00115B3E
		// (set) Token: 0x06005141 RID: 20801 RVA: 0x00117950 File Offset: 0x00115B50
		[ConfigurationProperty("cookieless", DefaultValue = HttpCookieMode.UseCookies)]
		public HttpCookieMode Cookieless
		{
			get
			{
				return (HttpCookieMode)base[AnonymousIdentificationSection._propCookieless];
			}
			set
			{
				base[AnonymousIdentificationSection._propCookieless] = value;
			}
		}

		/// <summary>Gets or sets the cookie domain.</summary>
		/// <returns>The name of the cookie domain. The default is an empty string ("").</returns>
		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06005142 RID: 20802 RVA: 0x00117963 File Offset: 0x00115B63
		// (set) Token: 0x06005143 RID: 20803 RVA: 0x00117975 File Offset: 0x00115B75
		[ConfigurationProperty("domain")]
		public string Domain
		{
			get
			{
				return (string)base[AnonymousIdentificationSection._propDomain];
			}
			set
			{
				base[AnonymousIdentificationSection._propDomain] = value;
			}
		}

		// Token: 0x04002AEB RID: 10987
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002AEC RID: 10988
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002AED RID: 10989
		private static readonly ConfigurationProperty _propCookieName = new ConfigurationProperty("cookieName", typeof(string), ".ASPXANONYMOUS", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002AEE RID: 10990
		private static readonly ConfigurationProperty _propCookieTimeout = new ConfigurationProperty("cookieTimeout", typeof(TimeSpan), TimeSpan.FromMinutes(100000.0), StdValidatorsAndConverters.TimeSpanMinutesOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002AEF RID: 10991
		private static readonly ConfigurationProperty _propCookiePath = new ConfigurationProperty("cookiePath", typeof(string), "/", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002AF0 RID: 10992
		private static readonly ConfigurationProperty _propCookieRequireSSL = new ConfigurationProperty("cookieRequireSSL", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002AF1 RID: 10993
		private static readonly ConfigurationProperty _propCookieSlidingExpiration = new ConfigurationProperty("cookieSlidingExpiration", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002AF2 RID: 10994
		private static readonly ConfigurationProperty _propCookieProtection = new ConfigurationProperty("cookieProtection", typeof(CookieProtection), CookieProtection.Validation, ConfigurationPropertyOptions.None);

		// Token: 0x04002AF3 RID: 10995
		private static readonly ConfigurationProperty _propCookieless = new ConfigurationProperty("cookieless", typeof(HttpCookieMode), HttpCookieMode.UseCookies, ConfigurationPropertyOptions.None);

		// Token: 0x04002AF4 RID: 10996
		private static readonly ConfigurationProperty _propDomain = new ConfigurationProperty("domain", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
