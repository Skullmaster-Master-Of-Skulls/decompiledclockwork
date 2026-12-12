using System;
using System.Net.Http;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Method of presenting the access token to the resource server as specified in 
	/// http://tools.ietf.org/html/rfc6749#section-7
	/// </summary>
	// Token: 0x0200000E RID: 14
	public interface IAccessMethod
	{
		/// <summary>
		/// Intercepts a HTTP request right before the HTTP request executes by providing the access token.
		/// </summary>
		// Token: 0x0600003D RID: 61
		void Intercept(HttpRequestMessage request, string accessToken);

		/// <summary>
		/// Retrieves the original access token in the HTTP request, as provided in the <see cref="M:Google.Apis.Auth.OAuth2.IAccessMethod.Intercept(System.Net.Http.HttpRequestMessage,System.String)" />
		/// method.
		/// </summary>
		// Token: 0x0600003E RID: 62
		string GetAccessToken(HttpRequestMessage request);
	}
}
