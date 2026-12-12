using System;
using Google.Apis.Requests;
using Google.Apis.Requests.Parameters;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// Google OAuth 2.0 request to revoke an access token as specified in 
	/// https://developers.google.com/accounts/docs/OAuth2WebServer#tokenrevoke.
	/// </summary>
	// Token: 0x0200001C RID: 28
	internal class GoogleRevokeTokenRequest
	{
		/// <summary>Gets the URI for token revocation.</summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00003231 File Offset: 0x00001431
		public Uri RevokeTokenUrl
		{
			get
			{
				return this.revokeTokenUrl;
			}
		}

		/// <summary>Gets or sets the token to revoke.</summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003239 File Offset: 0x00001439
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003241 File Offset: 0x00001441
		[RequestParameter("token")]
		public string Token { get; set; }

		// Token: 0x060000AD RID: 173 RVA: 0x0000324A File Offset: 0x0000144A
		public GoogleRevokeTokenRequest(Uri revokeTokenUrl)
		{
			this.revokeTokenUrl = revokeTokenUrl;
		}

		/// <summary>Creates a <see cref="T:System.Uri" /> which is used to request the authorization code.</summary>
		// Token: 0x060000AE RID: 174 RVA: 0x00003259 File Offset: 0x00001459
		public Uri Build()
		{
			RequestBuilder requestBuilder = new RequestBuilder();
			requestBuilder.BaseUri = this.revokeTokenUrl;
			ParameterUtils.InitParameters(requestBuilder, this);
			return requestBuilder.BuildUri();
		}

		// Token: 0x0400004D RID: 77
		private readonly Uri revokeTokenUrl;
	}
}
