using System;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Provides context information when handling an OAuth authorization code grant.
	/// </summary>
	// Token: 0x02000027 RID: 39
	public class OAuthGrantAuthorizationCodeContext : BaseValidatingTicketContext<OAuthAuthorizationServerOptions>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.OAuth.OAuthGrantAuthorizationCodeContext" /> class
		/// </summary>
		/// <param name="context"></param>
		/// <param name="options"></param>
		/// <param name="ticket"></param>
		// Token: 0x06000118 RID: 280 RVA: 0x00007176 File Offset: 0x00005376
		public OAuthGrantAuthorizationCodeContext(IOwinContext context, OAuthAuthorizationServerOptions options, AuthenticationTicket ticket)
			: base(context, options, ticket)
		{
		}
	}
}
