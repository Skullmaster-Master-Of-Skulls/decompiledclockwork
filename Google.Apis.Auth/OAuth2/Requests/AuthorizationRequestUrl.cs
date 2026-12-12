using System;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// OAuth 2.0 request URL for an authorization web page to allow the end user to authorize the application to 
	/// access their protected resources, as specified in http://tools.ietf.org/html/rfc6749#section-3.1.
	/// </summary>
	// Token: 0x02000022 RID: 34
	public class AuthorizationRequestUrl
	{
		/// <summary>
		/// Gets or sets the response type which must be <c>code</c> for requesting an authorization code or 
		/// <c>token</c> for requesting an access token (implicit grant), or space separated registered extension 
		/// values. See http://tools.ietf.org/html/rfc6749#section-3.1.1 for more details
		/// </summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000033D3 File Offset: 0x000015D3
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x000033DB File Offset: 0x000015DB
		[RequestParameter("response_type", RequestParameterType.Query)]
		public string ResponseType { get; set; }

		/// <summary>Gets or sets the client identifier.</summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000033E4 File Offset: 0x000015E4
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000033EC File Offset: 0x000015EC
		[RequestParameter("client_id", RequestParameterType.Query)]
		public string ClientId { get; set; }

		/// <summary>
		/// Gets or sets the URI that the authorization server directs the resource owner's user-agent back to the 
		/// client after a successful authorization grant, as specified in 
		/// http://tools.ietf.org/html/rfc6749#section-3.1.2 or <c>null</c> for none.
		/// </summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000033F5 File Offset: 0x000015F5
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000033FD File Offset: 0x000015FD
		[RequestParameter("redirect_uri", RequestParameterType.Query)]
		public string RedirectUri { get; set; }

		/// <summary>
		/// Gets or sets space-separated list of scopes, as specified in http://tools.ietf.org/html/rfc6749#section-3.3
		/// or <c>null</c> for none.
		/// </summary>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00003406 File Offset: 0x00001606
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000340E File Offset: 0x0000160E
		[RequestParameter("scope", RequestParameterType.Query)]
		public string Scope { get; set; }

		/// <summary>
		/// Gets or sets the state (an opaque value used by the client to maintain state between the request and 
		/// callback, as mentioned in http://tools.ietf.org/html/rfc6749#section-3.1.2.2 or <c>null</c> for none.
		/// </summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003417 File Offset: 0x00001617
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0000341F File Offset: 0x0000161F
		[RequestParameter("state", RequestParameterType.Query)]
		public string State { get; set; }

		/// <summary>Gets the authorization server URI.</summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00003428 File Offset: 0x00001628
		public Uri AuthorizationServerUrl
		{
			get
			{
				return this.authorizationServerUrl;
			}
		}

		/// <summary>Constructs a new authorization request with the specified URI.</summary>
		/// <param name="authorizationServerUrl">Authorization server URI</param>
		// Token: 0x060000D0 RID: 208 RVA: 0x00003430 File Offset: 0x00001630
		public AuthorizationRequestUrl(Uri authorizationServerUrl)
		{
			this.authorizationServerUrl = authorizationServerUrl;
		}

		// Token: 0x0400005C RID: 92
		private readonly Uri authorizationServerUrl;
	}
}
