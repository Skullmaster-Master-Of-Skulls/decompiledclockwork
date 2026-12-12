using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Http;
using Google.Apis.Logging;
using Google.Apis.Testing;
using Google.Apis.Util;
using Google.Apis.Util.Store;

namespace Google.Apis.Auth.OAuth2.Flows
{
	/// <summary>
	/// Thread-safe OAuth 2.0 authorization code flow that manages and persists end-user credentials.
	/// <para>
	/// This is designed to simplify the flow in which an end-user authorizes the application to access their protected
	/// data, and then the application has access to their data based on an access token and a refresh token to refresh 
	/// that access token when it expires.
	/// </para>
	/// </summary>
	// Token: 0x02000018 RID: 24
	public class AuthorizationCodeFlow : IAuthorizationCodeFlow, IDisposable
	{
		/// <summary>Gets the token server URL.</summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002B67 File Offset: 0x00000D67
		public string TokenServerUrl
		{
			get
			{
				return this.tokenServerUrl;
			}
		}

		/// <summary>Gets the authorization code server URL.</summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002B6F File Offset: 0x00000D6F
		public string AuthorizationServerUrl
		{
			get
			{
				return this.authorizationServerUrl;
			}
		}

		/// <summary>Gets the client secrets which includes the client identifier and its secret.</summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002B77 File Offset: 0x00000D77
		public ClientSecrets ClientSecrets
		{
			get
			{
				return this.clientSecrets;
			}
		}

		/// <summary>Gets the data store used to store the credentials.</summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002B7F File Offset: 0x00000D7F
		public IDataStore DataStore
		{
			get
			{
				return this.dataStore;
			}
		}

		/// <summary>Gets the scopes which indicate the API access your application is requesting.</summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00002B87 File Offset: 0x00000D87
		public IEnumerable<string> Scopes
		{
			get
			{
				return this.scopes;
			}
		}

		/// <summary>Gets the HTTP client used to make authentication requests to the server.</summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002B8F File Offset: 0x00000D8F
		public ConfigurableHttpClient HttpClient
		{
			get
			{
				return this.httpClient;
			}
		}

		/// <summary>Constructs a new flow using the initializer's properties.</summary>
		// Token: 0x0600008D RID: 141 RVA: 0x00002B98 File Offset: 0x00000D98
		public AuthorizationCodeFlow(AuthorizationCodeFlow.Initializer initializer)
		{
			this.clientSecrets = initializer.ClientSecrets;
			if (this.clientSecrets == null)
			{
				if (initializer.ClientSecretsStream == null)
				{
					throw new ArgumentException("You MUST set ClientSecret or ClientSecretStream on the initializer");
				}
				using (initializer.ClientSecretsStream)
				{
					this.clientSecrets = GoogleClientSecrets.Load(initializer.ClientSecretsStream).Secrets;
					goto IL_0069;
				}
			}
			if (initializer.ClientSecretsStream != null)
			{
				throw new ArgumentException("You CAN'T set both ClientSecrets AND ClientSecretStream on the initializer");
			}
			IL_0069:
			this.accessMethod = initializer.AccessMethod.ThrowIfNull("Initializer.AccessMethod");
			this.clock = initializer.Clock.ThrowIfNull("Initializer.Clock");
			this.tokenServerUrl = initializer.TokenServerUrl.ThrowIfNullOrEmpty("Initializer.TokenServerUrl");
			this.authorizationServerUrl = initializer.AuthorizationServerUrl.ThrowIfNullOrEmpty("Initializer.AuthorizationServerUrl");
			this.dataStore = initializer.DataStore;
			if (this.dataStore == null)
			{
				AuthorizationCodeFlow.Logger.Warning("Datastore is null, as a result the user's credential will not be stored", new object[0]);
			}
			this.scopes = initializer.Scopes;
			CreateHttpClientArgs createHttpClientArgs = new CreateHttpClientArgs();
			if (initializer.DefaultExponentialBackOffPolicy != ExponentialBackOffPolicy.None)
			{
				createHttpClientArgs.Initializers.Add(new ExponentialBackOffInitializer(initializer.DefaultExponentialBackOffPolicy, () => new BackOffHandler(new ExponentialBackOff())));
			}
			this.httpClient = (initializer.HttpClientFactory ?? new HttpClientFactory()).CreateHttpClient(createHttpClientArgs);
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002D0C File Offset: 0x00000F0C
		public IAccessMethod AccessMethod
		{
			get
			{
				return this.accessMethod;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002D14 File Offset: 0x00000F14
		public IClock Clock
		{
			get
			{
				return this.clock;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002D1C File Offset: 0x00000F1C
		public async Task<TokenResponse> LoadTokenAsync(string userId, CancellationToken taskCancellationToken)
		{
			taskCancellationToken.ThrowIfCancellationRequested();
			TokenResponse tokenResponse;
			if (this.DataStore == null)
			{
				tokenResponse = null;
			}
			else
			{
				tokenResponse = await this.DataStore.GetAsync<TokenResponse>(userId).ConfigureAwait(false);
			}
			return tokenResponse;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002D74 File Offset: 0x00000F74
		public async Task DeleteTokenAsync(string userId, CancellationToken taskCancellationToken)
		{
			taskCancellationToken.ThrowIfCancellationRequested();
			if (this.DataStore != null)
			{
				await this.DataStore.DeleteAsync<TokenResponse>(userId).ConfigureAwait(false);
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002DC9 File Offset: 0x00000FC9
		public virtual AuthorizationCodeRequestUrl CreateAuthorizationCodeRequest(string redirectUri)
		{
			return new AuthorizationCodeRequestUrl(new Uri(this.AuthorizationServerUrl))
			{
				ClientId = this.ClientSecrets.ClientId,
				Scope = string.Join(" ", this.Scopes),
				RedirectUri = redirectUri
			};
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002E0C File Offset: 0x0000100C
		public async Task<TokenResponse> ExchangeCodeForTokenAsync(string userId, string code, string redirectUri, CancellationToken taskCancellationToken)
		{
			AuthorizationCodeTokenRequest authorizationCodeTokenRequest = new AuthorizationCodeTokenRequest
			{
				Scope = string.Join(" ", this.Scopes),
				RedirectUri = redirectUri,
				Code = code
			};
			TokenResponse tokenResponse = await this.FetchTokenAsync(userId, authorizationCodeTokenRequest, taskCancellationToken).ConfigureAwait(false);
			TokenResponse token = tokenResponse;
			await this.StoreTokenAsync(userId, token, taskCancellationToken).ConfigureAwait(false);
			return token;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002E74 File Offset: 0x00001074
		public async Task<TokenResponse> RefreshTokenAsync(string userId, string refreshToken, CancellationToken taskCancellationToken)
		{
			RefreshTokenRequest refreshTokenRequest = new RefreshTokenRequest
			{
				RefreshToken = refreshToken
			};
			TokenResponse tokenResponse = await this.FetchTokenAsync(userId, refreshTokenRequest, taskCancellationToken).ConfigureAwait(false);
			TokenResponse token = tokenResponse;
			if (token.RefreshToken == null)
			{
				token.RefreshToken = refreshToken;
			}
			await this.StoreTokenAsync(userId, token, taskCancellationToken).ConfigureAwait(false);
			return token;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002ED1 File Offset: 0x000010D1
		public virtual Task RevokeTokenAsync(string userId, string token, CancellationToken taskCancellationToken)
		{
			throw new NotImplementedException("The OAuth 2.0 protocol does not support token revocation.");
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002EDD File Offset: 0x000010DD
		public virtual bool ShouldForceTokenRetrieval()
		{
			return false;
		}

		/// <summary>Stores the token in the <see cref="P:Google.Apis.Auth.OAuth2.Flows.AuthorizationCodeFlow.DataStore" />.</summary>
		/// <param name="userId">User identifier.</param>
		/// <param name="token">Token to store.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		// Token: 0x06000097 RID: 151 RVA: 0x00002EE0 File Offset: 0x000010E0
		private async Task StoreTokenAsync(string userId, TokenResponse token, CancellationToken taskCancellationToken)
		{
			taskCancellationToken.ThrowIfCancellationRequested();
			if (this.DataStore != null)
			{
				await this.DataStore.StoreAsync<TokenResponse>(userId, token).ConfigureAwait(false);
			}
		}

		/// <summary>Retrieve a new token from the server using the specified request.</summary>
		/// <param name="userId">User identifier.</param>
		/// <param name="request">Token request.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <returns>Token response with the new access token.</returns>
		// Token: 0x06000098 RID: 152 RVA: 0x00002F40 File Offset: 0x00001140
		[VisibleForTestOnly]
		public async Task<TokenResponse> FetchTokenAsync(string userId, TokenRequest request, CancellationToken taskCancellationToken)
		{
			request.ClientId = this.ClientSecrets.ClientId;
			request.ClientSecret = this.ClientSecrets.ClientSecret;
			TokenResponseException tokenException = null;
			try
			{
				return await request.ExecuteAsync(this.httpClient, this.TokenServerUrl, taskCancellationToken, this.Clock).ConfigureAwait(false);
			}
			catch (TokenResponseException tokenException)
			{
			}
			await this.DeleteTokenAsync(userId, taskCancellationToken).ConfigureAwait(false);
			throw tokenException;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002F9D File Offset: 0x0000119D
		public void Dispose()
		{
			if (this.HttpClient != null)
			{
				this.HttpClient.Dispose();
			}
		}

		// Token: 0x0400003C RID: 60
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType<AuthorizationCodeFlow>();

		// Token: 0x0400003D RID: 61
		private readonly IAccessMethod accessMethod;

		// Token: 0x0400003E RID: 62
		private readonly string tokenServerUrl;

		// Token: 0x0400003F RID: 63
		private readonly string authorizationServerUrl;

		// Token: 0x04000040 RID: 64
		private readonly ClientSecrets clientSecrets;

		// Token: 0x04000041 RID: 65
		private readonly IDataStore dataStore;

		// Token: 0x04000042 RID: 66
		private readonly IEnumerable<string> scopes;

		// Token: 0x04000043 RID: 67
		private readonly ConfigurableHttpClient httpClient;

		// Token: 0x04000044 RID: 68
		private readonly IClock clock;

		/// <summary>An initializer class for the authorization code flow. </summary>
		// Token: 0x0200003D RID: 61
		public class Initializer
		{
			/// <summary>
			/// Gets or sets the method for presenting the access token to the resource server.
			/// The default value is
			/// <see cref="T:Google.Apis.Auth.OAuth2.BearerToken.AuthorizationHeaderAccessMethod" />.
			/// </summary>
			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600013D RID: 317 RVA: 0x00004A9A File Offset: 0x00002C9A
			// (set) Token: 0x0600013E RID: 318 RVA: 0x00004AA2 File Offset: 0x00002CA2
			public IAccessMethod AccessMethod { get; set; }

			/// <summary>Gets the token server URL.</summary>
			// Token: 0x1700006B RID: 107
			// (get) Token: 0x0600013F RID: 319 RVA: 0x00004AAB File Offset: 0x00002CAB
			// (set) Token: 0x06000140 RID: 320 RVA: 0x00004AB3 File Offset: 0x00002CB3
			public string TokenServerUrl { get; private set; }

			/// <summary>Gets or sets the authorization server URL.</summary>
			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000141 RID: 321 RVA: 0x00004ABC File Offset: 0x00002CBC
			// (set) Token: 0x06000142 RID: 322 RVA: 0x00004AC4 File Offset: 0x00002CC4
			public string AuthorizationServerUrl { get; private set; }

			/// <summary>Gets or sets the client secrets which includes the client identifier and its secret.</summary>
			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000143 RID: 323 RVA: 0x00004ACD File Offset: 0x00002CCD
			// (set) Token: 0x06000144 RID: 324 RVA: 0x00004AD5 File Offset: 0x00002CD5
			public ClientSecrets ClientSecrets { get; set; }

			/// <summary>
			/// Gets or sets the client secrets stream which contains the client identifier and its secret.
			/// </summary>
			/// <remarks>The AuthorizationCodeFlow constructor is responsible for disposing the stream.</remarks>
			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000145 RID: 325 RVA: 0x00004ADE File Offset: 0x00002CDE
			// (set) Token: 0x06000146 RID: 326 RVA: 0x00004AE6 File Offset: 0x00002CE6
			public Stream ClientSecretsStream { get; set; }

			/// <summary>Gets or sets the data store used to store the token response.</summary>
			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000147 RID: 327 RVA: 0x00004AEF File Offset: 0x00002CEF
			// (set) Token: 0x06000148 RID: 328 RVA: 0x00004AF7 File Offset: 0x00002CF7
			public IDataStore DataStore { get; set; }

			/// <summary>
			/// Gets or sets the scopes which indicate the API access your application is requesting.
			/// </summary>
			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00004B00 File Offset: 0x00002D00
			// (set) Token: 0x0600014A RID: 330 RVA: 0x00004B08 File Offset: 0x00002D08
			public IEnumerable<string> Scopes { get; set; }

			/// <summary>
			/// Gets or sets the factory for creating <see cref="T:System.Net.Http.HttpClient" /> instance.
			/// </summary>
			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600014B RID: 331 RVA: 0x00004B11 File Offset: 0x00002D11
			// (set) Token: 0x0600014C RID: 332 RVA: 0x00004B19 File Offset: 0x00002D19
			public IHttpClientFactory HttpClientFactory { get; set; }

			/// <summary>
			/// Get or sets the exponential back-off policy. Default value is  <c>UnsuccessfulResponse503</c>, which 
			/// means that exponential back-off is used on 503 abnormal HTTP responses.
			/// If the value is set to <c>None</c>, no exponential back-off policy is used, and it's up to user to
			/// configure the <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" /> in an
			/// <see cref="T:Google.Apis.Http.IConfigurableHttpClientInitializer" /> to set a specific back-off
			/// implementation (using <see cref="T:Google.Apis.Http.BackOffHandler" />).
			/// </summary>
			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600014D RID: 333 RVA: 0x00004B22 File Offset: 0x00002D22
			// (set) Token: 0x0600014E RID: 334 RVA: 0x00004B2A File Offset: 0x00002D2A
			public ExponentialBackOffPolicy DefaultExponentialBackOffPolicy { get; set; }

			/// <summary>
			/// Gets or sets the clock. The clock is used to determine if the token has expired, if so we will try to
			/// refresh it. The default value is <see cref="F:Google.Apis.Util.SystemClock.Default" />.
			/// </summary>
			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600014F RID: 335 RVA: 0x00004B33 File Offset: 0x00002D33
			// (set) Token: 0x06000150 RID: 336 RVA: 0x00004B3B File Offset: 0x00002D3B
			public IClock Clock { get; set; }

			/// <summary>Constructs a new initializer.</summary>
			/// <param name="authorizationServerUrl">Authorization server URL</param>
			/// <param name="tokenServerUrl">Token server URL</param>
			// Token: 0x06000151 RID: 337 RVA: 0x00004B44 File Offset: 0x00002D44
			public Initializer(string authorizationServerUrl, string tokenServerUrl)
			{
				this.AuthorizationServerUrl = authorizationServerUrl;
				this.TokenServerUrl = tokenServerUrl;
				this.Scopes = new List<string>();
				this.AccessMethod = new BearerToken.AuthorizationHeaderAccessMethod();
				this.DefaultExponentialBackOffPolicy = ExponentialBackOffPolicy.UnsuccessfulResponse503;
				this.Clock = SystemClock.Default;
			}
		}
	}
}
