using System;
using System.Security.Claims;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Context object passed to the ICookieAuthenticationProvider method ResponseSignIn.
	/// </summary>    
	// Token: 0x0200000E RID: 14
	public class CookieResponseSignInContext : BaseContext<CookieAuthenticationOptions>
	{
		/// <summary>
		/// Creates a new instance of the context object.
		/// </summary>
		/// <param name="context">The OWIN request context</param>
		/// <param name="options">The middleware options</param>
		/// <param name="authenticationType">Initializes AuthenticationType property</param>
		/// <param name="identity">Initializes Identity property</param>
		/// <param name="properties">Initializes Extra property</param>
		/// <param name="cookieOptions">Initializes options for the authentication cookie.</param>
		// Token: 0x0600005C RID: 92 RVA: 0x00003A5F File Offset: 0x00001C5F
		public CookieResponseSignInContext(IOwinContext context, CookieAuthenticationOptions options, string authenticationType, ClaimsIdentity identity, AuthenticationProperties properties, CookieOptions cookieOptions)
			: base(context, options)
		{
			this.AuthenticationType = authenticationType;
			this.Identity = identity;
			this.Properties = properties;
			this.CookieOptions = cookieOptions;
		}

		/// <summary>
		/// The name of the AuthenticationType creating a cookie
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003A88 File Offset: 0x00001C88
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003A90 File Offset: 0x00001C90
		public string AuthenticationType { get; private set; }

		/// <summary>
		/// Contains the claims about to be converted into the outgoing cookie.
		/// May be replaced or altered during the ResponseSignIn call.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003A99 File Offset: 0x00001C99
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003AA1 File Offset: 0x00001CA1
		public ClaimsIdentity Identity { get; set; }

		/// <summary>
		/// Contains the extra data about to be contained in the outgoing cookie.
		/// May be replaced or altered during the ResponseSignIn call.
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003AAA File Offset: 0x00001CAA
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003AB2 File Offset: 0x00001CB2
		public AuthenticationProperties Properties { get; set; }

		/// <summary>
		/// The options for creating the outgoing cookie.
		/// May be replace or altered during the ResponseSignIn call.
		/// </summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003AC3 File Offset: 0x00001CC3
		public CookieOptions CookieOptions { get; set; }
	}
}
