using System;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Context object passed to the ICookieAuthenticationProvider method ResponseSignOut    
	/// </summary>
	// Token: 0x0200000F RID: 15
	public class CookieResponseSignOutContext : BaseContext<CookieAuthenticationOptions>
	{
		/// <summary>
		///
		/// </summary>
		/// <param name="context"></param>
		/// <param name="options"></param>
		/// <param name="cookieOptions"></param>
		// Token: 0x06000065 RID: 101 RVA: 0x00003ACC File Offset: 0x00001CCC
		public CookieResponseSignOutContext(IOwinContext context, CookieAuthenticationOptions options, CookieOptions cookieOptions)
			: base(context, options)
		{
			this.CookieOptions = cookieOptions;
		}

		/// <summary>
		/// The options for creating the outgoing cookie.
		/// May be replace or altered during the ResponseSignOut call.
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003ADD File Offset: 0x00001CDD
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003AE5 File Offset: 0x00001CE5
		public CookieOptions CookieOptions { get; set; }
	}
}
