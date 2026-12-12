using System;
using Microsoft.Owin.Security.OAuth.Messages;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// An event raised after the Authorization Server has processed the request, but before it is passed on to the web application.
	/// Calling RequestCompleted will prevent the request from passing on to the web application.
	/// </summary>
	// Token: 0x02000021 RID: 33
	public class OAuthAuthorizeEndpointContext : EndpointContext<OAuthAuthorizationServerOptions>
	{
		/// <summary>
		/// Creates an instance of this context
		/// </summary>
		// Token: 0x060000BF RID: 191 RVA: 0x00006C69 File Offset: 0x00004E69
		public OAuthAuthorizeEndpointContext(IOwinContext context, OAuthAuthorizationServerOptions options, AuthorizeEndpointRequest authorizeRequest)
			: base(context, options)
		{
			this.AuthorizeRequest = authorizeRequest;
		}

		/// <summary>
		/// Gets OAuth authorization request data.
		/// </summary>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00006C7A File Offset: 0x00004E7A
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00006C82 File Offset: 0x00004E82
		public AuthorizeEndpointRequest AuthorizeRequest { get; private set; }
	}
}
