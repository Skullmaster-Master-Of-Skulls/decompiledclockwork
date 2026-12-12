using System;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// OAuth 2.0 request to refresh an access token using a refresh token as specified in 
	/// http://tools.ietf.org/html/rfc6749#section-6.
	/// </summary>
	// Token: 0x02000023 RID: 35
	public class RefreshTokenRequest : TokenRequest
	{
		/// <summary>Gets or sets the Refresh token issued to the client.</summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000343F File Offset: 0x0000163F
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00003447 File Offset: 0x00001647
		[RequestParameter("refresh_token")]
		public string RefreshToken { get; set; }

		/// <summary>
		/// Constructs a new refresh code token request and sets grant_type to <c>refresh_token</c>.
		/// </summary>
		// Token: 0x060000D3 RID: 211 RVA: 0x00003450 File Offset: 0x00001650
		public RefreshTokenRequest()
		{
			base.GrantType = "refresh_token";
		}
	}
}
