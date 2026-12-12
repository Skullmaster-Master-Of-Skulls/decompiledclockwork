using System;
using System.Net.Http;
using System.Threading.Tasks;
using Google.Apis.Json;
using Google.Apis.Logging;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Auth.OAuth2.Responses
{
	/// <summary>
	/// OAuth 2.0 model for a successful access token response as specified in 
	/// http://tools.ietf.org/html/rfc6749#section-5.1.
	/// </summary>
	// Token: 0x02000015 RID: 21
	public class TokenResponse
	{
		/// <summary>Gets or sets the access token issued by the authorization server.</summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000029F2 File Offset: 0x00000BF2
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000029FA File Offset: 0x00000BFA
		[JsonProperty("access_token")]
		public string AccessToken { get; set; }

		/// <summary>
		/// Gets or sets the token type as specified in http://tools.ietf.org/html/rfc6749#section-7.1.
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002A03 File Offset: 0x00000C03
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002A0B File Offset: 0x00000C0B
		[JsonProperty("token_type")]
		public string TokenType { get; set; }

		/// <summary>Gets or sets the lifetime in seconds of the access token.</summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002A14 File Offset: 0x00000C14
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00002A1C File Offset: 0x00000C1C
		[JsonProperty("expires_in")]
		public long? ExpiresInSeconds { get; set; }

		/// <summary>
		/// Gets or sets the refresh token which can be used to obtain a new access token.
		/// For example, the value "3600" denotes that the access token will expire in one hour from the time the 
		/// response was generated.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002A25 File Offset: 0x00000C25
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00002A2D File Offset: 0x00000C2D
		[JsonProperty("refresh_token")]
		public string RefreshToken { get; set; }

		/// <summary>
		/// Gets or sets the scope of the access token as specified in http://tools.ietf.org/html/rfc6749#section-3.3.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002A36 File Offset: 0x00000C36
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002A3E File Offset: 0x00000C3E
		[JsonProperty("scope")]
		public string Scope { get; set; }

		/// <summary>
		/// Gets or sets the id_token, which is a JSON Web Token (JWT) as specified in http://tools.ietf.org/html/draft-ietf-oauth-json-web-token
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002A47 File Offset: 0x00000C47
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002A4F File Offset: 0x00000C4F
		[JsonProperty("id_token")]
		public string IdToken { get; set; }

		/// <summary>
		/// The date and time that this token was issued, expressed in the system time zone.
		/// This property only exists for backward compatibility; it can cause inappropriate behavior around
		/// time zone transitions (e.g. daylight saving transitions).
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002A58 File Offset: 0x00000C58
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002A73 File Offset: 0x00000C73
		[Obsolete("Use IssuedUtc instead")]
		[JsonProperty(Order = 1)]
		public DateTime Issued
		{
			get
			{
				return this.IssuedUtc.ToLocalTime();
			}
			set
			{
				this.IssuedUtc = value.ToUniversalTime();
			}
		}

		/// <summary>
		/// The date and time that this token was issued, expressed in UTC.
		/// </summary>
		/// <remarks>
		/// This should be set by the CLIENT after the token was received from the server.
		/// </remarks>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002A82 File Offset: 0x00000C82
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002A8A File Offset: 0x00000C8A
		[JsonProperty(Order = 2)]
		public DateTime IssuedUtc { get; set; }

		/// <summary>
		/// Returns <c>true</c> if the token is expired or it's going to be expired in the next minute.
		/// </summary>
		// Token: 0x06000077 RID: 119 RVA: 0x00002A94 File Offset: 0x00000C94
		public bool IsExpired(IClock clock)
		{
			return this.AccessToken == null || this.ExpiresInSeconds == null || this.IssuedUtc.AddSeconds((double)(this.ExpiresInSeconds.Value - 300L)) <= clock.UtcNow;
		}

		/// <summary>
		/// Asynchronously parses a <see cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponse" /> instance from the specified <see cref="T:System.Net.Http.HttpResponseMessage" />.
		/// </summary>
		/// <param name="response">The http response from which to parse the token.</param>
		/// <param name="clock">The clock used to set the <see cref="P:Google.Apis.Auth.OAuth2.Responses.TokenResponse.Issued" /> value of the token.</param>
		/// <param name="logger">The logger used to output messages incase of error.</param>
		/// <exception cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponseException">
		/// The response was not successful or there is an error parsing the response into valid <see cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponse" /> instance.
		/// </exception>
		/// <returns>
		/// A task containing the <see cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponse" /> parsed form the response message.
		/// </returns>
		// Token: 0x06000078 RID: 120 RVA: 0x00002AEC File Offset: 0x00000CEC
		public static async Task<TokenResponse> FromHttpResponseAsync(HttpResponseMessage response, IClock clock, ILogger logger)
		{
			string text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
			string text2 = "";
			TokenResponse tokenResponse2;
			try
			{
				if (!response.IsSuccessStatusCode)
				{
					text2 = "TokenErrorResponse";
					throw new TokenResponseException(NewtonsoftJsonSerializer.Instance.Deserialize<TokenErrorResponse>(text));
				}
				text2 = "TokenResponse";
				TokenResponse tokenResponse = NewtonsoftJsonSerializer.Instance.Deserialize<TokenResponse>(text);
				tokenResponse.IssuedUtc = clock.UtcNow;
				tokenResponse2 = tokenResponse;
			}
			catch (JsonException ex)
			{
				logger.Error(ex, string.Format("Exception was caught when deserializing {0}. Content is: {1}", text2, text), new object[0]);
				throw new TokenResponseException(new TokenErrorResponse
				{
					Error = "Server response does not contain a JSON object. Status code is: " + response.StatusCode
				});
			}
			return tokenResponse2;
		}

		// Token: 0x04000033 RID: 51
		private const int TokenExpiryTimeWindowSeconds = 300;
	}
}
