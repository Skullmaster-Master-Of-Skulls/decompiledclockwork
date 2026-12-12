using System;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Context passed when a Challenge, SignIn, or SignOut causes a redirect in the cookie middleware 
	/// </summary>
	// Token: 0x02000008 RID: 8
	public class CookieApplyRedirectContext : BaseContext<CookieAuthenticationOptions>
	{
		/// <summary>
		/// Creates a new context object.
		/// </summary>
		/// <param name="context">The OWIN request context</param>
		/// <param name="options">The cookie middleware options</param>
		/// <param name="redirectUri">The initial redirect URI</param>
		// Token: 0x0600002B RID: 43 RVA: 0x000037E6 File Offset: 0x000019E6
		public CookieApplyRedirectContext(IOwinContext context, CookieAuthenticationOptions options, string redirectUri)
			: base(context, options)
		{
			this.RedirectUri = redirectUri;
		}

		/// <summary>
		/// Gets or Sets the URI used for the redirect operation.
		/// </summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000037F7 File Offset: 0x000019F7
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000037FF File Offset: 0x000019FF
		public string RedirectUri { get; set; }
	}
}
