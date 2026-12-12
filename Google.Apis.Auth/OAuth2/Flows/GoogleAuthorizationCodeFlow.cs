using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Json;

namespace Google.Apis.Auth.OAuth2.Flows
{
	/// <summary>
	/// Google specific authorization code flow which inherits from <see cref="T:Google.Apis.Auth.OAuth2.Flows.AuthorizationCodeFlow" />.
	/// </summary>
	// Token: 0x02000019 RID: 25
	public class GoogleAuthorizationCodeFlow : AuthorizationCodeFlow
	{
		/// <summary>Gets the token revocation URL.</summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002FC3 File Offset: 0x000011C3
		public string RevokeTokenUrl
		{
			get
			{
				return this.revokeTokenUrl;
			}
		}

		/// <summary>Gets or sets the include granted scopes indicator.</summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002FCB File Offset: 0x000011CB
		public bool? IncludeGrantedScopes
		{
			get
			{
				return this.includeGrantedScopes;
			}
		}

		/// <summary>Gets the user defined query parameters.</summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002FD3 File Offset: 0x000011D3
		public IEnumerable<KeyValuePair<string, string>> UserDefinedQueryParams
		{
			get
			{
				return this.userDefinedQueryParams;
			}
		}

		/// <summary>Constructs a new Google authorization code flow.</summary>
		// Token: 0x0600009E RID: 158 RVA: 0x00002FDB File Offset: 0x000011DB
		public GoogleAuthorizationCodeFlow(GoogleAuthorizationCodeFlow.Initializer initializer)
			: base(initializer)
		{
			this.revokeTokenUrl = initializer.RevokeTokenUrl;
			this.includeGrantedScopes = initializer.IncludeGrantedScopes;
			this.userDefinedQueryParams = initializer.UserDefinedQueryParams;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003008 File Offset: 0x00001208
		public override AuthorizationCodeRequestUrl CreateAuthorizationCodeRequest(string redirectUri)
		{
			return new GoogleAuthorizationCodeRequestUrl(new Uri(base.AuthorizationServerUrl))
			{
				ClientId = base.ClientSecrets.ClientId,
				Scope = string.Join(" ", base.Scopes),
				RedirectUri = redirectUri,
				IncludeGrantedScopes = ((this.IncludeGrantedScopes != null) ? this.IncludeGrantedScopes.Value.ToString().ToLower() : null),
				UserDefinedQueryParams = this.UserDefinedQueryParams
			};
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003094 File Offset: 0x00001294
		public override async Task RevokeTokenAsync(string userId, string token, CancellationToken taskCancellationToken)
		{
			GoogleRevokeTokenRequest googleRevokeTokenRequest = new GoogleRevokeTokenRequest(new Uri(this.RevokeTokenUrl))
			{
				Token = token
			};
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, googleRevokeTokenRequest.Build());
			HttpResponseMessage httpResponseMessage = await this.HttpClient.SendAsync(httpRequestMessage, taskCancellationToken).ConfigureAwait(false);
			if (!httpResponseMessage.IsSuccessStatusCode)
			{
				string text = await httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(false);
				throw new TokenResponseException(NewtonsoftJsonSerializer.Instance.Deserialize<TokenErrorResponse>(text));
			}
			await this.DeleteTokenAsync(userId, taskCancellationToken);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000030F4 File Offset: 0x000012F4
		public override bool ShouldForceTokenRetrieval()
		{
			return this.IncludeGrantedScopes != null && this.IncludeGrantedScopes.Value;
		}

		// Token: 0x04000045 RID: 69
		private readonly string revokeTokenUrl;

		// Token: 0x04000046 RID: 70
		public readonly bool? includeGrantedScopes;

		// Token: 0x04000047 RID: 71
		private readonly IEnumerable<KeyValuePair<string, string>> userDefinedQueryParams;

		/// <summary>An initializer class for Google authorization code flow. </summary>
		// Token: 0x02000045 RID: 69
		public new class Initializer : AuthorizationCodeFlow.Initializer
		{
			/// <summary>Gets or sets the token revocation URL.</summary>
			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000161 RID: 353 RVA: 0x0000540A File Offset: 0x0000360A
			// (set) Token: 0x06000162 RID: 354 RVA: 0x00005412 File Offset: 0x00003612
			public string RevokeTokenUrl { get; set; }

			/// <summary>
			/// Gets or sets the optional indicator for including granted scopes for incremental authorization.
			/// </summary>
			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000163 RID: 355 RVA: 0x0000541B File Offset: 0x0000361B
			// (set) Token: 0x06000164 RID: 356 RVA: 0x00005423 File Offset: 0x00003623
			public bool? IncludeGrantedScopes { get; set; }

			/// <summary>Gets or sets the optional user defined query parameters.</summary>
			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000165 RID: 357 RVA: 0x0000542C File Offset: 0x0000362C
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00005434 File Offset: 0x00003634
			public IEnumerable<KeyValuePair<string, string>> UserDefinedQueryParams { get; set; }

			/// <summary>
			/// Constructs a new initializer. Sets Authorization server URL to 
			/// <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.OidcAuthorizationUrl" />, and Token server URL to 
			/// <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.OidcTokenUrl" />.
			/// </summary>
			// Token: 0x06000167 RID: 359 RVA: 0x0000543D File Offset: 0x0000363D
			public Initializer()
				: this("https://accounts.google.com/o/oauth2/v2/auth", "https://www.googleapis.com/oauth2/v4/token", "https://accounts.google.com/o/oauth2/revoke")
			{
			}

			/// <summary>Constructs a new initializer.</summary>
			/// <param name="authorizationServerUrl">Authorization server URL</param>
			/// <param name="tokenServerUrl">Token server URL</param>
			/// <param name="revokeTokenUrl">Revocation server URL</param>
			/// <remarks>
			/// This is mainly for internal testing at Google, where we occasionally need
			/// to use alternative oauth endpoints. This is not for general use.
			/// </remarks>
			// Token: 0x06000168 RID: 360 RVA: 0x00005454 File Offset: 0x00003654
			protected Initializer(string authorizationServerUrl, string tokenServerUrl, string revokeTokenUrl)
				: base(authorizationServerUrl, tokenServerUrl)
			{
				this.RevokeTokenUrl = revokeTokenUrl;
			}
		}
	}
}
