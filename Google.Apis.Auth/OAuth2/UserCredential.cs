using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Http;
using Google.Apis.Logging;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// OAuth 2.0 credential for accessing protected resources using an access token, as well as optionally refreshing 
	/// the access token when it expires using a refresh token.
	/// </summary>
	// Token: 0x0200000C RID: 12
	public class UserCredential : ICredential, IConfigurableHttpClientInitializer, ITokenAccess, IHttpExecuteInterceptor, IHttpUnsuccessfulResponseHandler
	{
		/// <summary>Gets or sets the token response which contains the access token.</summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000024C8 File Offset: 0x000006C8
		// (set) Token: 0x0600002D RID: 45 RVA: 0x0000250C File Offset: 0x0000070C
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
			set
			{
				object obj = this.lockObject;
				lock (obj)
				{
					this.token = value;
				}
			}
		}

		/// <summary>Gets the authorization code flow.</summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002550 File Offset: 0x00000750
		public IAuthorizationCodeFlow Flow
		{
			get
			{
				return this.flow;
			}
		}

		/// <summary>Gets the user identity.</summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002558 File Offset: 0x00000758
		public string UserId
		{
			get
			{
				return this.userId;
			}
		}

		/// <summary>Constructs a new credential instance.</summary>
		/// <param name="flow">Authorization code flow.</param>
		/// <param name="userId">User identifier.</param>
		/// <param name="token">An initial token for the user.</param>
		// Token: 0x06000030 RID: 48 RVA: 0x00002560 File Offset: 0x00000760
		public UserCredential(IAuthorizationCodeFlow flow, string userId, TokenResponse token)
		{
			this.flow = flow;
			this.userId = userId;
			this.token = token;
		}

		/// <summary>
		/// Default implementation is to try to refresh the access token if there is no access token or if we are 1 
		/// minute away from expiration. If token server is unavailable, it will try to use the access token even if 
		/// has expired. If successful, it will call <see cref="M:Google.Apis.Auth.OAuth2.IAccessMethod.Intercept(System.Net.Http.HttpRequestMessage,System.String)" />.
		/// </summary>
		// Token: 0x06000031 RID: 49 RVA: 0x00002588 File Offset: 0x00000788
		public async Task InterceptAsync(HttpRequestMessage request, CancellationToken taskCancellationToken)
		{
			await this.GetAccessTokenForRequestAsync(request.RequestUri.ToString(), taskCancellationToken).ConfigureAwait(false);
			this.flow.AccessMethod.Intercept(request, this.Token.AccessToken);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000025E0 File Offset: 0x000007E0
		public async Task<bool> HandleResponseAsync(HandleUnsuccessfulResponseArgs args)
		{
			bool flag2;
			if (args.Response.StatusCode == HttpStatusCode.Unauthorized)
			{
				bool flag = !object.Equals(this.Token.AccessToken, this.flow.AccessMethod.GetAccessToken(args.Request));
				if (!flag)
				{
					flag = await this.RefreshTokenAsync(args.CancellationToken).ConfigureAwait(false);
				}
				flag2 = flag;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000022E8 File Offset: 0x000004E8
		public void Initialize(ConfigurableHttpClient httpClient)
		{
			httpClient.MessageHandler.AddExecuteInterceptor(this);
			httpClient.MessageHandler.AddUnsuccessfulResponseHandler(this);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002630 File Offset: 0x00000830
		public virtual async Task<string> GetAccessTokenForRequestAsync(string authUri = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (this.Token.IsExpired(this.flow.Clock))
			{
				UserCredential.Logger.Debug("Token has expired, trying to refresh it.", new object[0]);
				if (!(await this.RefreshTokenAsync(cancellationToken).ConfigureAwait(false)))
				{
					throw new InvalidOperationException("The access token has expired but we can't refresh it");
				}
			}
			return this.token.AccessToken;
		}

		/// <summary>
		/// Refreshes the token by calling to
		/// <see cref="M:Google.Apis.Auth.OAuth2.Flows.IAuthorizationCodeFlow.RefreshTokenAsync(System.String,System.String,System.Threading.CancellationToken)" />.
		/// Then it updates the <see cref="T:Google.Apis.Auth.OAuth2.Responses.TokenResponse" /> with the new token instance.
		/// </summary>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation.</param>
		/// <returns><c>true</c> if the token was refreshed.</returns>
		// Token: 0x06000035 RID: 53 RVA: 0x00002680 File Offset: 0x00000880
		public async Task<bool> RefreshTokenAsync(CancellationToken taskCancellationToken)
		{
			bool flag;
			if (this.Token.RefreshToken == null)
			{
				UserCredential.Logger.Warning("Refresh token is null, can't refresh the token!", new object[0]);
				flag = false;
			}
			else
			{
				TokenResponse tokenResponse = await this.flow.RefreshTokenAsync(this.userId, this.Token.RefreshToken, taskCancellationToken).ConfigureAwait(false);
				UserCredential.Logger.Info("Access token was refreshed successfully", new object[0]);
				if (tokenResponse.RefreshToken == null)
				{
					tokenResponse.RefreshToken = this.Token.RefreshToken;
				}
				this.Token = tokenResponse;
				flag = true;
			}
			return flag;
		}

		/// <summary>
		/// Asynchronously revokes the token by calling
		/// <see cref="M:Google.Apis.Auth.OAuth2.Flows.IAuthorizationCodeFlow.RevokeTokenAsync(System.String,System.String,System.Threading.CancellationToken)" />.
		/// </summary>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation.</param>
		/// <returns><c>true</c> if the token was revoked successfully.</returns>
		// Token: 0x06000036 RID: 54 RVA: 0x000026D0 File Offset: 0x000008D0
		public async Task<bool> RevokeTokenAsync(CancellationToken taskCancellationToken)
		{
			bool flag;
			if (this.Token == null)
			{
				UserCredential.Logger.Warning("Token is already null, no need to revoke it.", new object[0]);
				flag = false;
			}
			else
			{
				await this.flow.RevokeTokenAsync(this.userId, this.Token.AccessToken, taskCancellationToken).ConfigureAwait(false);
				UserCredential.Logger.Info("Access token was revoked successfully", new object[0]);
				flag = true;
			}
			return flag;
		}

		// Token: 0x04000019 RID: 25
		protected static readonly ILogger Logger = ApplicationContext.Logger.ForType<UserCredential>();

		// Token: 0x0400001A RID: 26
		private TokenResponse token;

		// Token: 0x0400001B RID: 27
		private object lockObject = new object();

		// Token: 0x0400001C RID: 28
		private readonly IAuthorizationCodeFlow flow;

		// Token: 0x0400001D RID: 29
		private readonly string userId;
	}
}
