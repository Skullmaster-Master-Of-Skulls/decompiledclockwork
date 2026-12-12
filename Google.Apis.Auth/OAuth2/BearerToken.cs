using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// OAuth 2.0 helper for accessing protected resources using the Bearer token as specified in
	/// http://tools.ietf.org/html/rfc6750.
	/// </summary>
	// Token: 0x0200000B RID: 11
	public class BearerToken
	{
		/// <summary>
		/// Thread-safe OAuth 2.0 method for accessing protected resources using the Authorization header as specified 
		/// in http://tools.ietf.org/html/rfc6750#section-2.1.
		/// </summary>
		// Token: 0x02000035 RID: 53
		public class AuthorizationHeaderAccessMethod : IAccessMethod
		{
			// Token: 0x0600012B RID: 299 RVA: 0x0000417A File Offset: 0x0000237A
			public void Intercept(HttpRequestMessage request, string accessToken)
			{
				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
			}

			// Token: 0x0600012C RID: 300 RVA: 0x00004192 File Offset: 0x00002392
			public string GetAccessToken(HttpRequestMessage request)
			{
				if (request.Headers.Authorization != null && request.Headers.Authorization.Scheme == "Bearer")
				{
					return request.Headers.Authorization.Parameter;
				}
				return null;
			}

			// Token: 0x0400009E RID: 158
			private const string Schema = "Bearer";
		}

		/// <summary>
		/// Thread-safe OAuth 2.0 method for accessing protected resources using an <c>access_token</c> query parameter
		/// as specified in http://tools.ietf.org/html/rfc6750#section-2.3.
		/// </summary>
		// Token: 0x02000036 RID: 54
		public class QueryParameterAccessMethod : IAccessMethod
		{
			// Token: 0x0600012E RID: 302 RVA: 0x000041D0 File Offset: 0x000023D0
			public void Intercept(HttpRequestMessage request, string accessToken)
			{
				Uri requestUri = request.RequestUri;
				request.RequestUri = new Uri(string.Format("{0}{1}{2}={3}", new object[]
				{
					requestUri.ToString(),
					string.IsNullOrEmpty(requestUri.Query) ? "?" : "&",
					"access_token",
					Uri.EscapeDataString(accessToken)
				}));
			}

			// Token: 0x0600012F RID: 303 RVA: 0x00004238 File Offset: 0x00002438
			public string GetAccessToken(HttpRequestMessage request)
			{
				string text = request.RequestUri.Query;
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				text = text.Substring(1);
				string[] array = text.Split(new char[] { '&' });
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[] { '=' });
					if (array2[0].Equals("access_token"))
					{
						return array2[1];
					}
				}
				return null;
			}

			// Token: 0x0400009F RID: 159
			private const string AccessTokenKey = "access_token";
		}
	}
}
