using System;
using System.Security.Claims;
using System.Security.Principal;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Context object passed to the ICookieAuthenticationProvider method ValidateIdentity.
	/// </summary>
	// Token: 0x02000010 RID: 16
	public class CookieValidateIdentityContext : BaseContext<CookieAuthenticationOptions>
	{
		/// <summary>
		/// Creates a new instance of the context object.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="ticket">Contains the initial values for identity and extra data</param>
		/// <param name="options"></param>
		// Token: 0x06000068 RID: 104 RVA: 0x00003AEE File Offset: 0x00001CEE
		public CookieValidateIdentityContext(IOwinContext context, AuthenticationTicket ticket, CookieAuthenticationOptions options)
			: base(context, options)
		{
			if (ticket == null)
			{
				throw new ArgumentNullException("ticket");
			}
			this.Identity = ticket.Identity;
			this.Properties = ticket.Properties;
		}

		/// <summary>
		/// Contains the claims identity arriving with the request. May be altered to change the 
		/// details of the authenticated user.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003B1E File Offset: 0x00001D1E
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003B26 File Offset: 0x00001D26
		public ClaimsIdentity Identity { get; private set; }

		/// <summary>
		/// Contains the extra meta-data arriving with the request ticket. May be altered.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003B2F File Offset: 0x00001D2F
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003B37 File Offset: 0x00001D37
		public AuthenticationProperties Properties { get; private set; }

		/// <summary>
		/// Called to replace the claims identity. The supplied identity will replace the value of the 
		/// Identity property, which determines the identity of the authenticated request.
		/// </summary>
		/// <param name="identity">The identity used as the replacement</param>
		// Token: 0x0600006D RID: 109 RVA: 0x00003B40 File Offset: 0x00001D40
		public void ReplaceIdentity(IIdentity identity)
		{
			this.Identity = new ClaimsIdentity(identity);
		}

		/// <summary>
		/// Called to reject the incoming identity. This may be done if the application has determined the
		/// account is no longer active, and the request should be treated as if it was anonymous.
		/// </summary>
		// Token: 0x0600006E RID: 110 RVA: 0x00003B4E File Offset: 0x00001D4E
		public void RejectIdentity()
		{
			this.Identity = null;
		}
	}
}
