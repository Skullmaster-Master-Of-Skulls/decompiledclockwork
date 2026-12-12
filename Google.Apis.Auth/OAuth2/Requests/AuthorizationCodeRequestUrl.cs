using System;
using Google.Apis.Requests;
using Google.Apis.Requests.Parameters;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>
	/// OAuth 2.0 request URL for an authorization web page to allow the end user to authorize the application to 
	/// access their protected resources and that returns an authorization code, as specified in 
	/// http://tools.ietf.org/html/rfc6749#section-4.1.
	/// </summary>
	// Token: 0x0200001E RID: 30
	public class AuthorizationCodeRequestUrl : AuthorizationRequestUrl
	{
		/// <summary>
		/// Constructs a new authorization code request with the specified URI and sets response_type to <c>code</c>.
		/// </summary>
		// Token: 0x060000B0 RID: 176 RVA: 0x000032DE File Offset: 0x000014DE
		public AuthorizationCodeRequestUrl(Uri authorizationServerUrl)
			: base(authorizationServerUrl)
		{
			base.ResponseType = "code";
		}

		/// <summary>Creates a <see cref="T:System.Uri" /> which is used to request the authorization code.</summary>
		// Token: 0x060000B1 RID: 177 RVA: 0x000032F2 File Offset: 0x000014F2
		public Uri Build()
		{
			RequestBuilder requestBuilder = new RequestBuilder();
			requestBuilder.BaseUri = base.AuthorizationServerUrl;
			ParameterUtils.InitParameters(requestBuilder, this);
			return requestBuilder.BuildUri();
		}
	}
}
