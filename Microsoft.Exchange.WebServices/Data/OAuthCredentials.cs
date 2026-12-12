using System;
using System.Net;
using System.Text.RegularExpressions;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// OAuthCredentials provides credentials for server-to-server authentication. The JSON web token is 
	/// defined at http://tools.ietf.org/id/draft-jones-json-web-token-03.txt. The token string is 
	/// base64url encoded (described in http://www.ietf.org/rfc/rfc4648.txt, section 5).
	///
	/// OAuthCredentials is supported for Exchange 2013 or above.
	/// </summary>
	// Token: 0x020001CF RID: 463
	public sealed class OAuthCredentials : ExchangeCredentials
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.OAuthCredentials" /> class.
		/// </summary>
		/// <param name="token">The JSON web token string.</param>
		// Token: 0x0600152A RID: 5418 RVA: 0x0003B760 File Offset: 0x0003A760
		public OAuthCredentials(string token)
			: this(token, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.OAuthCredentials" /> class.
		/// </summary>
		/// <param name="token"></param>
		/// <param name="verbatim"></param>
		// Token: 0x0600152B RID: 5419 RVA: 0x0003B76C File Offset: 0x0003A76C
		internal OAuthCredentials(string token, bool verbatim)
		{
			EwsUtilities.ValidateParam(token, "token");
			string text;
			if (verbatim)
			{
				text = token;
			}
			else
			{
				int num = token.IndexOf(' ');
				if (num == -1)
				{
					text = token;
				}
				else
				{
					string text2 = token.Substring(0, num);
					if (string.Compare(text2, "Bearer", StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new ArgumentException(Strings.InvalidAuthScheme);
					}
					text = token.Substring(num + 1);
				}
				if (!OAuthCredentials.validTokenPattern.IsMatch(text))
				{
					throw new ArgumentException(Strings.InvalidOAuthToken);
				}
			}
			this.token = "Bearer " + text;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.OAuthCredentials" /> class using
		/// specified credentials.
		/// </summary>
		/// <param name="credentials">Credentials to use.</param>
		// Token: 0x0600152C RID: 5420 RVA: 0x0003B801 File Offset: 0x0003A801
		public OAuthCredentials(ICredentials credentials)
		{
			EwsUtilities.ValidateParam(credentials, "credentials");
			this.credentials = credentials;
		}

		/// <summary>
		/// Add the Authorization header to a service request.
		/// </summary>
		/// <param name="request">The request</param>
		// Token: 0x0600152D RID: 5421 RVA: 0x0003B81B File Offset: 0x0003A81B
		internal override void PrepareWebRequest(IEwsHttpWebRequest request)
		{
			base.PrepareWebRequest(request);
			if (this.token != null)
			{
				request.Headers.Remove(HttpRequestHeader.Authorization);
				request.Headers.Add(HttpRequestHeader.Authorization, this.token);
				return;
			}
			request.Credentials = this.credentials;
		}

		// Token: 0x04000CD2 RID: 3282
		private const string BearerAuthenticationType = "Bearer";

		// Token: 0x04000CD3 RID: 3283
		private static readonly Regex validTokenPattern = new Regex("^[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]*$", RegexOptions.Compiled);

		// Token: 0x04000CD4 RID: 3284
		private readonly string token;

		// Token: 0x04000CD5 RID: 3285
		private readonly ICredentials credentials;
	}
}
