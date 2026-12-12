using System;
using System.Collections.Specialized;
using System.Text;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Provides a type-safe way to create and manipulate individual HTTP cookies.</summary>
	// Token: 0x02000091 RID: 145
	public sealed class HttpCookie
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x00015C67 File Offset: 0x00013E67
		internal HttpCookie()
		{
			this._changed = true;
		}

		/// <summary>Creates and names a new cookie.</summary>
		/// <param name="name">The name of the new cookie. </param>
		// Token: 0x06000984 RID: 2436 RVA: 0x00015C81 File Offset: 0x00013E81
		public HttpCookie(string name)
		{
			this._name = name;
			this.SetDefaultsFromConfig();
			this._changed = true;
		}

		/// <summary>Creates, names, and assigns a value to a new cookie.</summary>
		/// <param name="name">The name of the new cookie. </param>
		/// <param name="value">The value of the new cookie. </param>
		// Token: 0x06000985 RID: 2437 RVA: 0x00015CA8 File Offset: 0x00013EA8
		public HttpCookie(string name, string value)
		{
			this._name = name;
			this._stringValue = value;
			this.SetDefaultsFromConfig();
			this._changed = true;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00015CD8 File Offset: 0x00013ED8
		internal void SetDefaultsFromConfig()
		{
			HttpCookiesSection httpCookiesSection = ((HttpContext.Current != null) ? RuntimeConfig.GetLKGConfig(HttpContext.Current).HttpCookies : RuntimeConfig.GetAppLKGConfig().HttpCookies);
			this._secure = httpCookiesSection.RequireSSL;
			this._httpOnly = httpCookiesSection.HttpOnlyCookies;
			this._sameSite = httpCookiesSection.SameSite;
			if (httpCookiesSection.Domain != null && httpCookiesSection.Domain.Length > 0)
			{
				this._domain = httpCookiesSection.Domain;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00015D4E File Offset: 0x00013F4E
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x00015D56 File Offset: 0x00013F56
		internal bool Changed
		{
			get
			{
				return this._changed;
			}
			set
			{
				this._changed = value;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00015D5F File Offset: 0x00013F5F
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x00015D67 File Offset: 0x00013F67
		internal bool Added
		{
			get
			{
				return this._added;
			}
			set
			{
				this._added = value;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00015D70 File Offset: 0x00013F70
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x00015D78 File Offset: 0x00013F78
		internal bool IsInResponseHeader { get; set; }

		/// <summary>Gets or sets the name of a cookie.</summary>
		/// <returns>The default value is a null reference (<see langword="Nothing" /> in Visual Basic) unless the constructor specifies otherwise.</returns>
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00015D81 File Offset: 0x00013F81
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x00015D89 File Offset: 0x00013F89
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
				this._changed = true;
			}
		}

		/// <summary>Gets or sets the virtual path to transmit with the current cookie.</summary>
		/// <returns>The virtual path to transmit with the cookie. The default is <see langword="/" />, which is the server root.</returns>
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x00015D99 File Offset: 0x00013F99
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x00015DA1 File Offset: 0x00013FA1
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
				this._changed = true;
			}
		}

		/// <summary>Gets or sets a value indicating whether to transmit the cookie using Secure Sockets Layer (SSL)--that is, over HTTPS only.</summary>
		/// <returns>
		///     <see langword="true" /> to transmit the cookie over an SSL connection (HTTPS); otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00015DB1 File Offset: 0x00013FB1
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x00015DB9 File Offset: 0x00013FB9
		public bool Secure
		{
			get
			{
				return this._secure;
			}
			set
			{
				this._secure = value;
				this._changed = true;
			}
		}

		/// <summary>Determines whether the cookie is allowed to participate in output caching.</summary>
		/// <returns>
		///     <see langword="true" /> to specify that output caching will not be suppressed for a give <see cref="T:System.Web.HttpResponse" /> containing one or more outbound cookies; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00015DC9 File Offset: 0x00013FC9
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00015DD1 File Offset: 0x00013FD1
		public bool Shareable { get; set; }

		/// <summary>Gets or sets a value that specifies whether a cookie is accessible by client-side script.</summary>
		/// <returns>
		///     <see langword="true" /> if the cookie has the <see langword="HttpOnly" /> attribute and cannot be accessed through a client-side script; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x00015DDA File Offset: 0x00013FDA
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x00015DE2 File Offset: 0x00013FE2
		public bool HttpOnly
		{
			get
			{
				return this._httpOnly;
			}
			set
			{
				this._httpOnly = value;
				this._changed = true;
			}
		}

		/// <summary>Gets or sets the domain to associate the cookie with.</summary>
		/// <returns>The name of the domain to associate the cookie with. The default value is the current domain.</returns>
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x00015DF2 File Offset: 0x00013FF2
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x00015DFA File Offset: 0x00013FFA
		public string Domain
		{
			get
			{
				return this._domain;
			}
			set
			{
				this._domain = value;
				this._changed = true;
			}
		}

		/// <summary>Gets or sets the expiration date and time for the cookie.</summary>
		/// <returns>The time of day (on the client) at which the cookie expires.</returns>
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x00015E0A File Offset: 0x0001400A
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x00015E20 File Offset: 0x00014020
		public DateTime Expires
		{
			get
			{
				if (!this._expirationSet)
				{
					return DateTime.MinValue;
				}
				return this._expires;
			}
			set
			{
				this._expires = value;
				this._expirationSet = true;
				this._changed = true;
			}
		}

		/// <summary>Gets or sets an individual cookie value.</summary>
		/// <returns>The value of the cookie. The default value is a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x00015E37 File Offset: 0x00014037
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x00015E54 File Offset: 0x00014054
		public string Value
		{
			get
			{
				if (this._multiValue != null)
				{
					return this._multiValue.ToString(false);
				}
				return this._stringValue;
			}
			set
			{
				if (this._multiValue != null)
				{
					this._multiValue.Reset();
					this._multiValue.Add(null, value);
				}
				else
				{
					this._stringValue = value;
				}
				this._changed = true;
			}
		}

		/// <summary>Gets or sets the value for the SameSite attribute of the cookie.</summary>
		/// <returns>One of the enumeration values that represents the enforcement mode of the cookie. If the application targets the .NET Framework 4.7.2 or later versions, the default value is <see cref="F:System.Web.SameSiteMode.Lax" />; otherwise, the default value is <see cref="F:System.Web.SameSiteMode.None" />.</returns>
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00015E86 File Offset: 0x00014086
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x00015E8E File Offset: 0x0001408E
		public SameSiteMode SameSite
		{
			get
			{
				return this._sameSite;
			}
			set
			{
				this._sameSite = value;
				this._changed = true;
			}
		}

		/// <summary>Gets a value indicating whether a cookie has subkeys.</summary>
		/// <returns>
		///     <see langword="true" /> if the cookie has subkeys, otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x00015E9E File Offset: 0x0001409E
		public bool HasKeys
		{
			get
			{
				return this.Values.HasKeys();
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00015EAC File Offset: 0x000140AC
		private bool SupportsHttpOnly(HttpContext context)
		{
			if (context != null && context.Request != null)
			{
				HttpBrowserCapabilities browser = context.Request.Browser;
				return browser != null && (browser.Type != "IE5" || browser.Platform != "MacPPC");
			}
			return false;
		}

		/// <summary>Gets a collection of key/value pairs that are contained within a single cookie object.</summary>
		/// <returns>A collection of cookie values.</returns>
		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00015EFC File Offset: 0x000140FC
		public NameValueCollection Values
		{
			get
			{
				if (this._multiValue == null)
				{
					this._multiValue = new HttpValueCollection();
					if (this._stringValue != null)
					{
						if (this._stringValue.IndexOf('&') >= 0 || this._stringValue.IndexOf('=') >= 0)
						{
							this._multiValue.FillFromString(this._stringValue);
						}
						else
						{
							this._multiValue.Add(null, this._stringValue);
						}
						this._stringValue = null;
					}
				}
				this._changed = true;
				return this._multiValue;
			}
		}

		/// <summary>Gets a shortcut to the <see cref="P:System.Web.HttpCookie.Values" /> property. This property is provided for compatibility with previous versions of Active Server Pages (ASP).</summary>
		/// <param name="key">The key (index) of the cookie value. </param>
		/// <returns>The cookie value.</returns>
		// Token: 0x170003D5 RID: 981
		public string this[string key]
		{
			get
			{
				return this.Values[key];
			}
			set
			{
				this.Values[key] = value;
				this._changed = true;
			}
		}

		/// <summary>Converts the specified string representation of a cookie into its <see cref="T:System.Web.HttpCookie" /> equivalent and returns a value that indicates whether the conversion succeeded.</summary>
		/// <param name="input">The string representation of a cookie.</param>
		/// <param name="result">If the conversion succeeded, contains the <see cref="T:System.Web.HttpCookie" /> value equivalent to the cookie contained in <paramref name="input" />. If the conversion failed, <paramref name="result" /> is <see langword="null" />. The conversion fails if the <paramref name="input" /> parameter is <see langword="null" /> or empty or if a cookie name can't be determined from <paramref name="input" />. This parameter's value is overwritten by the method; the parameter is passed by reference and set to null as soon as the method is entered.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="input" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x060009A4 RID: 2468 RVA: 0x00015FA4 File Offset: 0x000141A4
		public static bool TryParse(string input, out HttpCookie result)
		{
			result = null;
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			int num = input.IndexOf(';');
			string text = ((num >= 0) ? input.Substring(0, num) : input);
			HttpCookie httpCookie = HttpRequest.CreateCookieFromString(text.Trim(), false);
			if (string.IsNullOrEmpty(httpCookie.Name))
			{
				return false;
			}
			HttpCookie.TryParseFlags(input, num, httpCookie);
			result = httpCookie;
			return true;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00016000 File Offset: 0x00014200
		internal static void TryParseFlags(string input, int dividerIndex, HttpCookie cookie)
		{
			while (dividerIndex >= 0 && dividerIndex < input.Length - 1)
			{
				int num = dividerIndex + 1;
				dividerIndex = input.IndexOf(';', num);
				string text = ((dividerIndex >= 0) ? input.Substring(num, dividerIndex - num).Trim() : input.Substring(num).Trim());
				int num2 = text.IndexOf('=');
				string text2 = ((num2 >= 0) ? text.Substring(0, num2).Trim() : text);
				string text3 = ((num2 >= 0 && num2 < text.Length - 1) ? text.Substring(num2 + 1).Trim() : null);
				if (StringUtil.EqualsIgnoreCase(text2, "Expires"))
				{
					DateTime dateTime;
					if (DateTime.TryParse(text3, out dateTime))
					{
						cookie.Expires = dateTime;
					}
				}
				else if (text3 != null && StringUtil.EqualsIgnoreCase(text2, "Domain"))
				{
					cookie.Domain = text3;
				}
				else if (text3 != null && StringUtil.EqualsIgnoreCase(text2, "Path"))
				{
					cookie.Path = text3;
				}
				else if (StringUtil.EqualsIgnoreCase(text2, "Secure"))
				{
					cookie.Secure = true;
				}
				else if (StringUtil.EqualsIgnoreCase(text2, "HttpOnly"))
				{
					cookie.HttpOnly = true;
				}
				else if (StringUtil.EqualsIgnoreCase(text2, "SameSite"))
				{
					SameSiteMode sameSiteMode = (SameSiteMode)(-1);
					if (Enum.TryParse<SameSiteMode>(text3, true, out sameSiteMode))
					{
						cookie.SameSite = sameSiteMode;
					}
				}
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00016144 File Offset: 0x00014344
		internal HttpResponseHeader GetSetCookieHeader(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this._name))
			{
				stringBuilder.Append(this._name);
				stringBuilder.Append('=');
			}
			if (this._multiValue != null)
			{
				stringBuilder.Append(this._multiValue.ToString(false));
			}
			else if (this._stringValue != null)
			{
				stringBuilder.Append(this._stringValue);
			}
			if (!string.IsNullOrEmpty(this._domain))
			{
				stringBuilder.Append("; domain=");
				stringBuilder.Append(this._domain);
			}
			if (this._expirationSet && this._expires != DateTime.MinValue)
			{
				stringBuilder.Append("; expires=");
				stringBuilder.Append(HttpUtility.FormatHttpCookieDateTime(this._expires));
			}
			if (!string.IsNullOrEmpty(this._path))
			{
				stringBuilder.Append("; path=");
				stringBuilder.Append(this._path);
			}
			if (this._secure)
			{
				stringBuilder.Append("; secure");
			}
			if (this._httpOnly && this.SupportsHttpOnly(context))
			{
				stringBuilder.Append("; HttpOnly");
			}
			if (this._sameSite > (AppSettings.SuppressSameSiteNone ? SameSiteMode.None : ((SameSiteMode)(-1))))
			{
				stringBuilder.Append("; SameSite=");
				stringBuilder.Append(this._sameSite);
			}
			return new HttpResponseHeader(27, stringBuilder.ToString());
		}

		// Token: 0x04000385 RID: 901
		private string _name;

		// Token: 0x04000386 RID: 902
		private string _path = "/";

		// Token: 0x04000387 RID: 903
		private bool _secure;

		// Token: 0x04000388 RID: 904
		private bool _httpOnly;

		// Token: 0x04000389 RID: 905
		private string _domain;

		// Token: 0x0400038A RID: 906
		private bool _expirationSet;

		// Token: 0x0400038B RID: 907
		private DateTime _expires;

		// Token: 0x0400038C RID: 908
		private string _stringValue;

		// Token: 0x0400038D RID: 909
		private HttpValueCollection _multiValue;

		// Token: 0x0400038E RID: 910
		private bool _changed;

		// Token: 0x0400038F RID: 911
		private bool _added;

		// Token: 0x04000390 RID: 912
		private SameSiteMode _sameSite;
	}
}
