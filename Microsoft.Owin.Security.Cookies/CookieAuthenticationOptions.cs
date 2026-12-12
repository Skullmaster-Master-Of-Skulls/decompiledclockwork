using System;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Contains the options used by the CookiesAuthenticationMiddleware
	/// </summary>
	// Token: 0x02000007 RID: 7
	public class CookieAuthenticationOptions : AuthenticationOptions
	{
		/// <summary>
		/// Create an instance of the options initialized with the default values
		/// </summary>
		// Token: 0x0600000C RID: 12 RVA: 0x0000366C File Offset: 0x0000186C
		public CookieAuthenticationOptions()
			: base("Cookies")
		{
			this.ReturnUrlParameter = "ReturnUrl";
			this.CookiePath = "/";
			this.ExpireTimeSpan = TimeSpan.FromDays(14.0);
			this.SlidingExpiration = true;
			this.CookieHttpOnly = true;
			this.CookieSecure = CookieSecureOption.SameAsRequest;
			this.SystemClock = new SystemClock();
			this.Provider = new CookieAuthenticationProvider();
		}

		/// <summary>
		/// Determines the cookie name used to persist the identity. The default value is ".AspNet.Cookies".
		/// This value should be changed if you change the name of the AuthenticationType, especially if your
		/// system uses the cookie authentication middleware multiple times.
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000036D9 File Offset: 0x000018D9
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000036E1 File Offset: 0x000018E1
		public string CookieName
		{
			get
			{
				return this._cookieName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._cookieName = value;
			}
		}

		/// <summary>
		/// Determines the domain used to create the cookie. Is not provided by default.
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000036F8 File Offset: 0x000018F8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00003700 File Offset: 0x00001900
		public string CookieDomain { get; set; }

		/// <summary>
		/// Determines the path used to create the cookie. The default value is "/" for highest browser compatability.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00003709 File Offset: 0x00001909
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00003711 File Offset: 0x00001911
		public string CookiePath { get; set; }

		/// <summary>
		/// Determines if the browser should allow the cookie to be accessed by client-side javascript. The
		/// default is true, which means the cookie will only be passed to http requests and is not made available
		/// to script on the page.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000371A File Offset: 0x0000191A
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00003722 File Offset: 0x00001922
		public bool CookieHttpOnly { get; set; }

		/// <summary>
		/// Determines if the cookie should only be transmitted on HTTPS request. The default is to limit the cookie
		/// to HTTPS requests if the page which is doing the SignIn is also HTTPS. If you have an HTTPS sign in page
		/// and portions of your site are HTTP you may need to change this value.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000372B File Offset: 0x0000192B
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00003733 File Offset: 0x00001933
		public CookieSecureOption CookieSecure { get; set; }

		/// <summary>
		/// Controls how much time the cookie will remain valid from the point it is created. The expiration
		/// information is in the protected cookie ticket. Because of that an expired cookie will be ignored 
		/// even if it is passed to the server after the browser should have purged it 
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000373C File Offset: 0x0000193C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00003744 File Offset: 0x00001944
		public TimeSpan ExpireTimeSpan { get; set; }

		/// <summary>
		/// The SlidingExpiration is set to true to instruct the middleware to re-issue a new cookie with a new
		/// expiration time any time it processes a request which is more than halfway through the expiration window.
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000374D File Offset: 0x0000194D
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00003755 File Offset: 0x00001955
		public bool SlidingExpiration { get; set; }

		/// <summary>
		/// The LoginPath property informs the middleware that it should change an outgoing 401 Unauthorized status
		/// code into a 302 redirection onto the given login path. The current url which generated the 401 is added
		/// to the LoginPath as a query string parameter named by the ReturnUrlParameter. Once a request to the
		/// LoginPath grants a new SignIn identity, the ReturnUrlParameter value is used to redirect the browser back  
		/// to the url which caused the original unauthorized status code.
		///
		/// If the LoginPath is null or empty, the middleware will not look for 401 Unauthorized status codes, and it will
		/// not redirect automatically when a login occurs.
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000375E File Offset: 0x0000195E
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00003766 File Offset: 0x00001966
		public PathString LoginPath { get; set; }

		/// <summary>
		/// If the LogoutPath is provided the middleware then a request to that path will redirect based on the ReturnUrlParameter.
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000376F File Offset: 0x0000196F
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00003777 File Offset: 0x00001977
		public PathString LogoutPath { get; set; }

		/// <summary>
		/// The ReturnUrlParameter determines the name of the query string parameter which is appended by the middleware
		/// when a 401 Unauthorized status code is changed to a 302 redirect onto the login path. This is also the query 
		/// string parameter looked for when a request arrives on the login path or logout path, in order to return to the 
		/// original url after the action is performed.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00003780 File Offset: 0x00001980
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00003788 File Offset: 0x00001988
		public string ReturnUrlParameter { get; set; }

		/// <summary>
		/// The Provider may be assigned to an instance of an object created by the application at startup time. The middleware
		/// calls methods on the provider which give the application control at certain points where processing is occuring. 
		/// If it is not provided a default instance is supplied which does nothing when the methods are called.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00003791 File Offset: 0x00001991
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00003799 File Offset: 0x00001999
		public ICookieAuthenticationProvider Provider { get; set; }

		/// <summary>
		/// The TicketDataFormat is used to protect and unprotect the identity and other properties which are stored in the
		/// cookie value. If it is not provided a default data handler is created using the data protection service contained
		/// in the IAppBuilder.Properties. The default data protection service is based on machine key when running on ASP.NET, 
		/// and on DPAPI when running in a different process.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000037A2 File Offset: 0x000019A2
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000037AA File Offset: 0x000019AA
		public ISecureDataFormat<AuthenticationTicket> TicketDataFormat { get; set; }

		/// <summary>
		/// The SystemClock provides access to the system's current time coordinates. If it is not provided a default instance is
		/// used which calls DateTimeOffset.UtcNow. This is typically not replaced except for unit testing. 
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000037B3 File Offset: 0x000019B3
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000037BB File Offset: 0x000019BB
		public ISystemClock SystemClock { get; set; }

		/// <summary>
		/// The component used to get cookies from the request or set them on the response.
		///
		/// ChunkingCookieManager will be used by default.
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000037C4 File Offset: 0x000019C4
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000037CC File Offset: 0x000019CC
		public ICookieManager CookieManager { get; set; }

		/// <summary>
		/// An optional container in which to store the identity across requests. When used, only a session identifier is sent
		/// to the client. This can be used to mitigate potential problems with very large identities.
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000037D5 File Offset: 0x000019D5
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000037DD File Offset: 0x000019DD
		public IAuthenticationSessionStore SessionStore { get; set; }

		// Token: 0x04000017 RID: 23
		private string _cookieName;
	}
}
