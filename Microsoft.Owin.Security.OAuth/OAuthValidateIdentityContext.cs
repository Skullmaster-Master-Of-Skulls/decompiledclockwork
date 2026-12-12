using System;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Contains the authentication ticket data from an OAuth bearer token.
	/// </summary>
	// Token: 0x02000031 RID: 49
	public class OAuthValidateIdentityContext : BaseValidatingTicketContext<OAuthBearerAuthenticationOptions>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.OAuth.OAuthValidateIdentityContext" /> class
		/// </summary>
		/// <param name="context"></param>
		/// <param name="options"></param>
		/// <param name="ticket"></param>
		// Token: 0x0600014F RID: 335 RVA: 0x00007567 File Offset: 0x00005767
		public OAuthValidateIdentityContext(IOwinContext context, OAuthBearerAuthenticationOptions options, AuthenticationTicket ticket)
			: base(context, options, ticket)
		{
		}
	}
}
