using System;
using System.Collections.Generic;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Provides context information used in handling an OAuth client credentials grant.
	/// </summary>
	// Token: 0x0200002D RID: 45
	public class OAuthGrantClientCredentialsContext : BaseValidatingTicketContext<OAuthAuthorizationServerOptions>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.OAuth.OAuthGrantClientCredentialsContext" /> class
		/// </summary>
		/// <param name="context"></param>
		/// <param name="options"></param>
		/// <param name="clientId"></param>
		/// <param name="scope"></param>
		// Token: 0x06000139 RID: 313 RVA: 0x00007425 File Offset: 0x00005625
		public OAuthGrantClientCredentialsContext(IOwinContext context, OAuthAuthorizationServerOptions options, string clientId, IList<string> scope)
			: base(context, options, null)
		{
			this.ClientId = clientId;
			this.Scope = scope;
		}

		/// <summary>
		/// OAuth client id.
		/// </summary>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000743F File Offset: 0x0000563F
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00007447 File Offset: 0x00005647
		public string ClientId { get; private set; }

		/// <summary>
		/// List of scopes allowed by the resource owner.
		/// </summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00007450 File Offset: 0x00005650
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00007458 File Offset: 0x00005658
		public IList<string> Scope { get; private set; }
	}
}
