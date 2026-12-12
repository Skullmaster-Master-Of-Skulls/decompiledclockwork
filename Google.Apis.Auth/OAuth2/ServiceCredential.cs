using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Http;
using Google.Apis.Logging;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// This type of Google OAuth 2.0 credential enables access to protected resources using an access token when
	/// interacting server to server. For example, a service account credential could be used to access Google Cloud
	/// Storage from a web application without a user's involvement.
	/// <para>
	/// <code>ServiceAccountCredential</code> inherits from this class in order to support Service Account. More
	/// details available at: https://developers.google.com/accounts/docs/OAuth2ServiceAccount.
	/// <see cref="T:Google.Apis.Auth.OAuth2.ComputeCredential" /> is another example for a class that inherits from this
	/// class in order to support Compute credentials. For more information about Compute authentication, see:
	/// https://cloud.google.com/compute/docs/authentication.
	/// </para>
	/// </summary>
	// Token: 0x02000009 RID: 9
	public abstract class ServiceCredential : ICredential, IConfigurableHttpClientInitializer, ITokenAccess, IHttpExecuteInterceptor, IHttpUnsuccessfulResponseHandler
	{
		/// <summary>Gets the token server URL.</summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000218B File Offset: 0x0000038B
		public string TokenServerUrl
		{
			get
			{
				return this.tokenServerUrl;
			}
		}

		/// <summary>Gets the clock used to refresh the token if it expires.</summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002193 File Offset: 0x00000393
		public IClock Clock
		{
			get
			{
				return this.clock;
			}
		}

		/// <summary>Gets the method for presenting the access token to the resource server.</summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000219B File Offset: 0x0000039B
		public IAccessMethod AccessMethod
		{
			get
			{
				return this.accessMethod;
			}
		}

		/// <summary>Gets the HTTP client used to make authentication requests to the server.</summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000021A3 File Offset: 0x000003A3
		public ConfigurableHttpClient HttpClient
		{
			get
			{
				return this.httpClient;
			}
		}

		/// <summary>Gets the token response which contains the access token.</summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000021F0 File Offset: 0x000003F0
		public TokenResponse Token
		{
			get
			{
				object obj = this.lockObject;
				TokenResponse tokenResponse;
				lock (obj)
				{
					tokenResponse = this.token;
				}
				return tokenResponse;
			}
			protected set
			{
				object obj = this.lockObject;
				lock (obj)
				{
					this.token = value;
				}
			}
		}

		/// <summary>Constructs a new service account credential using the given initializer.</summary>
		// Token: 0x0600001E RID: 30 RVA: 0x00002234 File Offset: 0x00000434
		public ServiceCredential(ServiceCredential.Initializer initializer)
		{
			this.tokenServerUrl = initializer.TokenServerUrl;
			this.accessMethod = initializer.AccessMethod.ThrowIfNull("initializer.AccessMethod");
			this.clock = initializer.Clock.ThrowIfNull("initializer.Clock");
			CreateHttpClientArgs createHttpClientArgs = new CreateHttpClientArgs();
			if (initializer.DefaultExponentialBackOffPolicy != ExponentialBackOffPolicy.None)
			{
				createHttpClientArgs.Initializers.Add(new ExponentialBackOffInitializer(initializer.DefaultExponentialBackOffPolicy, () => new BackOffHandler(new ExponentialBackOff())));
			}
			this.httpClient = (initializer.HttpClientFactory ?? new HttpClientFactory()).CreateHttpClient(createHttpClientArgs);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000022E8 File Offset: 0x000004E8
		public void Initialize(ConfigurableHttpClient httpClient)
		{
			httpClient.MessageHandler.AddExecuteInterceptor(this);
			httpClient.MessageHandler.AddUnsuccessfulResponseHandler(this);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002304 File Offset: 0x00000504
		public async Task InterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			string text = await this.GetAccessTokenForRequestAsync(request.RequestUri.ToString(), cancellationToken).ConfigureAwait(false);
			this.AccessMethod.Intercept(request, text);
		}

		/// <summary>
		/// Decorates unsuccessful responses, returns true if the response gets modified.
		/// See IHttpUnsuccessfulResponseHandler for more information. 
		/// </summary>
		// Token: 0x06000021 RID: 33 RVA: 0x0000235C File Offset: 0x0000055C
		public async Task<bool> HandleResponseAsync(HandleUnsuccessfulResponseArgs args)
		{
			bool flag3;
			if (args.Response.StatusCode == HttpStatusCode.Unauthorized)
			{
				bool flag = false;
				if (this.Token != null)
				{
					flag = object.Equals(this.Token.AccessToken, this.AccessMethod.GetAccessToken(args.Request));
				}
				bool flag2 = !flag;
				if (!flag2)
				{
					flag2 = await this.RequestAccessTokenAsync(args.CancellationToken).ConfigureAwait(false);
				}
				flag3 = flag2;
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		/// <summary>
		/// Gets an access token to authorize a request. If the existing token has expired, try to refresh it first.
		/// <seealso cref="M:Google.Apis.Auth.OAuth2.ITokenAccess.GetAccessTokenForRequestAsync(System.String,System.Threading.CancellationToken)" />
		/// </summary>
		// Token: 0x06000022 RID: 34 RVA: 0x000023AC File Offset: 0x000005AC
		public virtual async Task<string> GetAccessTokenForRequestAsync(string authUri = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (this.Token == null || this.Token.IsExpired(this.Clock))
			{
				ServiceCredential.Logger.Debug("Token has expired, trying to get a new one.", new object[0]);
				if (!(await this.RequestAccessTokenAsync(cancellationToken).ConfigureAwait(false)))
				{
					throw new InvalidOperationException("The access token has expired but we can't refresh it");
				}
				ServiceCredential.Logger.Info("New access token was received successfully", new object[0]);
			}
			return this.Token.AccessToken;
		}

		/// <summary>Requests a new token.</summary>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <returns><c>true</c> if a new token was received successfully.</returns>
		// Token: 0x06000023 RID: 35
		public abstract Task<bool> RequestAccessTokenAsync(CancellationToken taskCancellationToken);

		// Token: 0x0400000F RID: 15
		protected static readonly ILogger Logger = ApplicationContext.Logger.ForType<ServiceCredential>();

		// Token: 0x04000010 RID: 16
		private readonly string tokenServerUrl;

		// Token: 0x04000011 RID: 17
		private readonly IClock clock;

		// Token: 0x04000012 RID: 18
		private readonly IAccessMethod accessMethod;

		// Token: 0x04000013 RID: 19
		private readonly ConfigurableHttpClient httpClient;

		// Token: 0x04000014 RID: 20
		private TokenResponse token;

		// Token: 0x04000015 RID: 21
		private object lockObject = new object();

		/// <summary>An initializer class for the service credential. </summary>
		// Token: 0x0200002F RID: 47
		public class Initializer
		{
			/// <summary>Gets the token server URL.</summary>
			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000115 RID: 277 RVA: 0x00003A6D File Offset: 0x00001C6D
			// (set) Token: 0x06000116 RID: 278 RVA: 0x00003A75 File Offset: 0x00001C75
			public string TokenServerUrl { get; private set; }

			/// <summary>
			/// Gets or sets the clock used to refresh the token when it expires. The default value is
			/// <see cref="F:Google.Apis.Util.SystemClock.Default" />.
			/// </summary>
			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000117 RID: 279 RVA: 0x00003A7E File Offset: 0x00001C7E
			// (set) Token: 0x06000118 RID: 280 RVA: 0x00003A86 File Offset: 0x00001C86
			public IClock Clock { get; set; }

			/// <summary>
			/// Gets or sets the method for presenting the access token to the resource server.
			/// The default value is <see cref="T:Google.Apis.Auth.OAuth2.BearerToken.AuthorizationHeaderAccessMethod" />.
			/// </summary>
			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000119 RID: 281 RVA: 0x00003A8F File Offset: 0x00001C8F
			// (set) Token: 0x0600011A RID: 282 RVA: 0x00003A97 File Offset: 0x00001C97
			public IAccessMethod AccessMethod { get; set; }

			/// <summary>
			/// Gets or sets the factory for creating a <see cref="T:System.Net.Http.HttpClient" /> instance.
			/// </summary>
			// Token: 0x17000068 RID: 104
			// (get) Token: 0x0600011B RID: 283 RVA: 0x00003AA0 File Offset: 0x00001CA0
			// (set) Token: 0x0600011C RID: 284 RVA: 0x00003AA8 File Offset: 0x00001CA8
			public IHttpClientFactory HttpClientFactory { get; set; }

			/// <summary>
			/// Get or sets the exponential back-off policy. Default value is  <c>UnsuccessfulResponse503</c>, which 
			/// means that exponential back-off is used on 503 abnormal HTTP responses.
			/// If the value is set to <c>None</c>, no exponential back-off policy is used, and it's up to the user to
			/// configure the <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" /> in an
			/// <see cref="T:Google.Apis.Http.IConfigurableHttpClientInitializer" /> to set a specific back-off
			/// implementation (using <see cref="T:Google.Apis.Http.BackOffHandler" />).
			/// </summary>
			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600011D RID: 285 RVA: 0x00003AB1 File Offset: 0x00001CB1
			// (set) Token: 0x0600011E RID: 286 RVA: 0x00003AB9 File Offset: 0x00001CB9
			public ExponentialBackOffPolicy DefaultExponentialBackOffPolicy { get; set; }

			/// <summary>Constructs a new initializer using the given token server URL.</summary>
			// Token: 0x0600011F RID: 287 RVA: 0x00003AC2 File Offset: 0x00001CC2
			public Initializer(string tokenServerUrl)
			{
				this.TokenServerUrl = tokenServerUrl;
				this.AccessMethod = new BearerToken.AuthorizationHeaderAccessMethod();
				this.Clock = SystemClock.Default;
				this.DefaultExponentialBackOffPolicy = ExponentialBackOffPolicy.UnsuccessfulResponse503;
			}
		}
	}
}
