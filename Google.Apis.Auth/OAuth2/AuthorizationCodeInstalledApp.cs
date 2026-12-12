using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Logging;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Thread-safe OAuth 2.0 authorization code flow for an installed application that persists end-user credentials.
	/// </summary>
	/// <remarks>
	/// Incremental authorization (https://developers.google.com/+/web/api/rest/oauth) is currently not supported
	/// for Installed Apps.
	/// </remarks>
	// Token: 0x0200000A RID: 10
	public class AuthorizationCodeInstalledApp : IAuthorizationCodeInstalledApp
	{
		/// <summary>
		/// Constructs a new authorization code installed application with the given flow and code receiver.
		/// </summary>
		// Token: 0x06000025 RID: 37 RVA: 0x0000240A File Offset: 0x0000060A
		public AuthorizationCodeInstalledApp(IAuthorizationCodeFlow flow, ICodeReceiver codeReceiver)
		{
			this.flow = flow;
			this.codeReceiver = codeReceiver;
		}

		/// <summary>Gets the authorization code flow.</summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002420 File Offset: 0x00000620
		public IAuthorizationCodeFlow Flow
		{
			get
			{
				return this.flow;
			}
		}

		/// <summary>Gets the code receiver which is responsible for receiving the authorization code.</summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002428 File Offset: 0x00000628
		public ICodeReceiver CodeReceiver
		{
			get
			{
				return this.codeReceiver;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002430 File Offset: 0x00000630
		public async Task<UserCredential> AuthorizeAsync(string userId, CancellationToken taskCancellationToken)
		{
			TokenResponse tokenResponse = await this.Flow.LoadTokenAsync(userId, taskCancellationToken).ConfigureAwait(false);
			if (this.ShouldRequestAuthorizationCode(tokenResponse))
			{
				string redirectUri = this.CodeReceiver.RedirectUri;
				AuthorizationCodeRequestUrl authorizationCodeRequestUrl = this.Flow.CreateAuthorizationCodeRequest(redirectUri);
				AuthorizationCodeResponseUrl authorizationCodeResponseUrl = await this.CodeReceiver.ReceiveCodeAsync(authorizationCodeRequestUrl, taskCancellationToken).ConfigureAwait(false);
				if (string.IsNullOrEmpty(authorizationCodeResponseUrl.Code))
				{
					TokenErrorResponse tokenErrorResponse = new TokenErrorResponse(authorizationCodeResponseUrl);
					AuthorizationCodeInstalledApp.Logger.Info("Received an error. The response is: {0}", new object[] { tokenErrorResponse });
					throw new TokenResponseException(tokenErrorResponse);
				}
				AuthorizationCodeInstalledApp.Logger.Debug("Received \"{0}\" code", new object[] { authorizationCodeResponseUrl.Code });
				tokenResponse = await this.Flow.ExchangeCodeForTokenAsync(userId, authorizationCodeResponseUrl.Code, this.CodeReceiver.RedirectUri, taskCancellationToken).ConfigureAwait(false);
			}
			return new UserCredential(this.flow, userId, tokenResponse);
		}

		/// <summary>
		/// Determines the need for retrieval of a new authorization code, based on the given token and the 
		/// authorization code flow.
		/// </summary>
		// Token: 0x06000029 RID: 41 RVA: 0x00002485 File Offset: 0x00000685
		public bool ShouldRequestAuthorizationCode(TokenResponse token)
		{
			return this.Flow.ShouldForceTokenRetrieval() || token == null || (token.RefreshToken == null && token.IsExpired(this.flow.Clock));
		}

		// Token: 0x04000016 RID: 22
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType<AuthorizationCodeInstalledApp>();

		// Token: 0x04000017 RID: 23
		private readonly IAuthorizationCodeFlow flow;

		// Token: 0x04000018 RID: 24
		private readonly ICodeReceiver codeReceiver;
	}
}
