using System;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	///  OAuth 2.0 request for an access token using an authorization code as specified in 
	///  http://tools.ietf.org/html/rfc6749#section-4.1.3.
	/// </summary>
	// Token: 0x0200001F RID: 31
	public class AuthorizationCodeTokenRequest : TokenRequest
	{
		/// <summary>Gets or sets the authorization code received from the authorization server.</summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003311 File Offset: 0x00001511
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00003319 File Offset: 0x00001519
		[RequestParameter("code")]
		public string Code { get; set; }

		/// <summary>
		/// Gets or sets the redirect URI parameter matching the redirect URI parameter in the authorization request.
		/// </summary>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00003322 File Offset: 0x00001522
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000332A File Offset: 0x0000152A
		[RequestParameter("redirect_uri")]
		public string RedirectUri { get; set; }

		/// <summary>
		/// Constructs a new authorization code token request and sets grant_type to <c>authorization_code</c>.
		/// </summary>
		// Token: 0x060000B6 RID: 182 RVA: 0x00003333 File Offset: 0x00001533
		public AuthorizationCodeTokenRequest()
		{
			base.GrantType = "authorization_code";
		}
	}
}
