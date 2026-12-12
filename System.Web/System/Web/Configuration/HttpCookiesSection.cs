using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures properties for cookies used by a Web application.</summary>
	// Token: 0x020006F7 RID: 1783
	public sealed class HttpCookiesSection : ConfigurationSection
	{
		// Token: 0x06005611 RID: 22033 RVA: 0x0012DBA4 File Offset: 0x0012BDA4
		static HttpCookiesSection()
		{
			HttpCookiesSection._properties.Add(HttpCookiesSection._propHttpOnlyCookies);
			HttpCookiesSection._properties.Add(HttpCookiesSection._propRequireSSL);
			HttpCookiesSection._properties.Add(HttpCookiesSection._propDomain);
			HttpCookiesSection._properties.Add(HttpCookiesSection._propSameSite);
		}

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x06005613 RID: 22035 RVA: 0x0012DC7C File Offset: 0x0012BE7C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpCookiesSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether the support for the browser's <see langword="HttpOnly" /> cookie is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if support for the <see langword="HttpOnly" /> cookie is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x06005614 RID: 22036 RVA: 0x0012DC83 File Offset: 0x0012BE83
		// (set) Token: 0x06005615 RID: 22037 RVA: 0x0012DC95 File Offset: 0x0012BE95
		[ConfigurationProperty("httpOnlyCookies", DefaultValue = false)]
		public bool HttpOnlyCookies
		{
			get
			{
				return (bool)base[HttpCookiesSection._propHttpOnlyCookies];
			}
			set
			{
				base[HttpCookiesSection._propHttpOnlyCookies] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether Secure Sockets Layer (SSL) communication is required.</summary>
		/// <returns>
		///     <see langword="true" /> if SSL is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x06005616 RID: 22038 RVA: 0x0012DCA8 File Offset: 0x0012BEA8
		// (set) Token: 0x06005617 RID: 22039 RVA: 0x0012DCBA File Offset: 0x0012BEBA
		[ConfigurationProperty("requireSSL", DefaultValue = false)]
		public bool RequireSSL
		{
			get
			{
				return (bool)base[HttpCookiesSection._propRequireSSL];
			}
			set
			{
				base[HttpCookiesSection._propRequireSSL] = value;
			}
		}

		/// <summary>Gets or sets the cookie domain name.</summary>
		/// <returns>The cookie domain name. </returns>
		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x06005618 RID: 22040 RVA: 0x0012DCCD File Offset: 0x0012BECD
		// (set) Token: 0x06005619 RID: 22041 RVA: 0x0012DCDF File Offset: 0x0012BEDF
		[ConfigurationProperty("domain", DefaultValue = "")]
		public string Domain
		{
			get
			{
				return (string)base[HttpCookiesSection._propDomain];
			}
			set
			{
				base[HttpCookiesSection._propDomain] = value;
			}
		}

		/// <summary>Gets or sets the value for the SameSite attribute of the cookie.</summary>
		/// <returns>One of the enumeration values that represents the enforcement mode of the cookie. If the application targets the .NET Framework 4.7.2 or later versions, the default value is <see cref="F:System.Web.SameSiteMode.Lax" />; otherwise, the default value is <see cref="F:System.Web.SameSiteMode.None" />.</returns>
		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x0600561A RID: 22042 RVA: 0x0012DCED File Offset: 0x0012BEED
		// (set) Token: 0x0600561B RID: 22043 RVA: 0x0012DCFF File Offset: 0x0012BEFF
		[ConfigurationProperty("sameSite", DefaultValue = (SameSiteMode)(-1))]
		public SameSiteMode SameSite
		{
			get
			{
				return (SameSiteMode)base[HttpCookiesSection._propSameSite];
			}
			set
			{
				base[HttpCookiesSection._propSameSite] = value;
			}
		}

		// Token: 0x04002DBF RID: 11711
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002DC0 RID: 11712
		private static readonly ConfigurationProperty _propHttpOnlyCookies = new ConfigurationProperty("httpOnlyCookies", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC1 RID: 11713
		private static readonly ConfigurationProperty _propRequireSSL = new ConfigurationProperty("requireSSL", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC2 RID: 11714
		private static readonly ConfigurationProperty _propDomain = new ConfigurationProperty("domain", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC3 RID: 11715
		private static readonly ConfigurationProperty _propSameSite = new ConfigurationProperty("sameSite", typeof(SameSiteMode), (SameSiteMode)(-1), new SameSiteConverter(), null, ConfigurationPropertyOptions.None);
	}
}
