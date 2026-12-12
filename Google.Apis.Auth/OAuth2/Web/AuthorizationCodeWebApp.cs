using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;

namespace Google.Apis.Auth.OAuth2.Web
{
	/// <summary>
	/// Thread safe OAuth 2.0 authorization code flow for a web application that persists end-user credentials.
	/// </summary>
	// Token: 0x0200001A RID: 26
	public class AuthorizationCodeWebApp
	{
		/// <summary>Gets the authorization code flow.</summary>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003121 File Offset: 0x00001321
		public IAuthorizationCodeFlow Flow
		{
			get
			{
				return this.flow;
			}
		}

		/// <summary>Gets the OAuth2 callback redirect URI.</summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00003129 File Offset: 0x00001329
		public string RedirectUri
		{
			get
			{
				return this.redirectUri;
			}
		}

		/// <summary>Gets the state which is used to navigate back to the page that started the OAuth flow.</summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00003131 File Offset: 0x00001331
		public string State
		{
			get
			{
				return this.state;
			}
		}

		/// <summary>
		/// Constructs a new authorization code installed application with the given flow and code receiver.
		/// </summary>
		// Token: 0x060000A5 RID: 165 RVA: 0x00003139 File Offset: 0x00001339
		public AuthorizationCodeWebApp(IAuthorizationCodeFlow flow, string redirectUri, string state)
		{
			this.flow = flow;
			this.redirectUri = redirectUri;
			this.state = state;
		}

		/// <summary>Asynchronously authorizes the web application to access user's protected data.</summary>
		/// <param name="userId">User identifier</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation</param>
		/// <returns>
		/// Auth result object which contains the user's credential or redirect URI for the authorization server
		/// </returns>
		// Token: 0x060000A6 RID: 166 RVA: 0x00003158 File Offset: 0x00001358
		public async Task<AuthorizationCodeWebApp.AuthResult> AuthorizeAsync(string userId, CancellationToken taskCancellationToken)
		{
			TokenResponse tokenResponse = await this.Flow.LoadTokenAsync(userId, taskCancellationToken).ConfigureAwait(false);
			TokenResponse token = tokenResponse;
			AuthorizationCodeWebApp.AuthResult authResult;
			if (this.ShouldRequestAuthorizationCode(token))
			{
				AuthorizationCodeRequestUrl codeRequest = this.Flow.CreateAuthorizationCodeRequest(this.redirectUri);
				string oauthState = this.state;
				if (this.Flow.DataStore != null)
				{
					string text = new string('9', 8);
					oauthState += new Random().Next(int.Parse(text)).ToString("D" + 8);
					await this.Flow.DataStore.StoreAsync<string>("oauth_" + userId, oauthState).ConfigureAwait(false);
				}
				codeRequest.State = oauthState;
				authResult = new AuthorizationCodeWebApp.AuthResult
				{
					RedirectUri = codeRequest.Build().ToString()
				};
			}
			else
			{
				authResult = new AuthorizationCodeWebApp.AuthResult
				{
					Credential = new UserCredential(this.flow, userId, token)
				};
			}
			return authResult;
		}

		/// <summary>
		/// Determines the need for retrieval of a new authorization code, based on the given token and the 
		/// authorization code flow.
		/// </summary>
		// Token: 0x060000A7 RID: 167 RVA: 0x000031AD File Offset: 0x000013AD
		public bool ShouldRequestAuthorizationCode(TokenResponse token)
		{
			return this.Flow.ShouldForceTokenRetrieval() || token == null || (token.RefreshToken == null && token.IsExpired(this.flow.Clock));
		}

		/// <summary>
		/// The state key. As part of making the request for authorization code we save the original request to verify 
		/// that this server create the original request.
		/// </summary>
		// Token: 0x04000048 RID: 72
		public const string StateKey = "oauth_";

		/// <summary>The length of the random number which will be added to the end of the state parameter.</summary>
		// Token: 0x04000049 RID: 73
		public const int StateRandomLength = 8;

		// Token: 0x0400004A RID: 74
		private readonly IAuthorizationCodeFlow flow;

		// Token: 0x0400004B RID: 75
		private readonly string redirectUri;

		// Token: 0x0400004C RID: 76
		private readonly string state;

		/// <summary>
		/// AuthResult which contains the user's credentials if it was loaded successfully from the store. Otherwise
		/// it contains the redirect URI for the authorization server.
		/// </summary>
		// Token: 0x02000047 RID: 71
		public class AuthResult
		{
			/// <summary>
			/// Gets or sets the user's credentials or <c>null</c> in case the end user needs to authorize.
			/// </summary>
			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600016B RID: 363 RVA: 0x000056A6 File Offset: 0x000038A6
			// (set) Token: 0x0600016C RID: 364 RVA: 0x000056AE File Offset: 0x000038AE
			public UserCredential Credential { get; set; }

			/// <summary>
			/// Gets or sets the redirect URI to for the user to authorize against the authorization server or 
			/// <c>null</c> in case the <see cref="T:Google.Apis.Auth.OAuth2.UserCredential" /> was loaded from the data 
			/// store.
			/// </summary>
			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600016D RID: 365 RVA: 0x000056B7 File Offset: 0x000038B7
			// (set) Token: 0x0600016E RID: 366 RVA: 0x000056BF File Offset: 0x000038BF
			public string RedirectUri { get; set; }
		}
	}
}
