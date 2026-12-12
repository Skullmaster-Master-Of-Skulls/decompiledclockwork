using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Json;
using Google.Apis.Requests.Parameters;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2.Requests
{
	/// <summary>Extension methods to <see cref="T:Google.Apis.Auth.OAuth2.Requests.TokenRequest" />.</summary>
	// Token: 0x0200001D RID: 29
	public static class TokenRequestExtenstions
	{
		/// <summary>
		/// Executes the token request in order to receive a 
		/// <see cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponse" />. In case the token server returns an 
		/// error, a <see cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponseException" /> is thrown.
		/// </summary>
		/// <param name="request">The token request.</param>
		/// <param name="httpClient">The HTTP client used to create an HTTP request.</param>
		/// <param name="tokenServerUrl">The token server URL.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <param name="clock">
		/// The clock which is used to set the
		/// <see cref="P:Google.Apis.Auth.OAuth2.Responses.TokenResponse.Issued" /> property.
		/// </param>
		/// <returns>Token response with the new access token.</returns>
		// Token: 0x060000AF RID: 175 RVA: 0x00003278 File Offset: 0x00001478
		public static async Task<TokenResponse> ExecuteAsync(this TokenRequest request, HttpClient httpClient, string tokenServerUrl, CancellationToken taskCancellationToken, IClock clock)
		{
			HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, tokenServerUrl)
			{
				Content = ParameterUtils.CreateFormUrlEncodedContent(request)
			}, taskCancellationToken).ConfigureAwait(false);
			HttpResponseMessage response = httpResponseMessage;
			string text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
			if (!response.IsSuccessStatusCode)
			{
				throw new TokenResponseException(NewtonsoftJsonSerializer.Instance.Deserialize<TokenErrorResponse>(text));
			}
			TokenResponse tokenResponse = NewtonsoftJsonSerializer.Instance.Deserialize<TokenResponse>(text);
			tokenResponse.IssuedUtc = clock.UtcNow;
			return tokenResponse;
		}
	}
}
