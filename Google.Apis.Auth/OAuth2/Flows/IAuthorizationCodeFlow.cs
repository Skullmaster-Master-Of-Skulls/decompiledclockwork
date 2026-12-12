using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Util;
using Google.Apis.Util.Store;

namespace Google.Apis.Auth.OAuth2.Flows
{
	/// <summary>OAuth 2.0 authorization code flow that manages and persists end-user credentials.</summary>
	// Token: 0x02000017 RID: 23
	public interface IAuthorizationCodeFlow : IDisposable
	{
		/// <summary>Gets the method for presenting the access token to the resource server.</summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600007D RID: 125
		IAccessMethod AccessMethod { get; }

		/// <summary>Gets the clock.</summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600007E RID: 126
		IClock Clock { get; }

		/// <summary>Gets the data store used to store the credentials.</summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600007F RID: 127
		IDataStore DataStore { get; }

		/// <summary>
		/// Asynchronously loads the user's token using the flow's
		/// <see cref="T:Google.Apis.Util.Store.IDataStore" />.
		/// </summary>
		/// <param name="userId">User identifier</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation</param>
		/// <returns>Token response</returns>
		// Token: 0x06000080 RID: 128
		Task<TokenResponse> LoadTokenAsync(string userId, CancellationToken taskCancellationToken);

		/// <summary>
		/// Asynchronously deletes the user's token using the flow's
		/// <see cref="T:Google.Apis.Util.Store.IDataStore" />.
		/// </summary>
		/// <param name="userId">User identifier.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		// Token: 0x06000081 RID: 129
		Task DeleteTokenAsync(string userId, CancellationToken taskCancellationToken);

		/// <summary>Creates an authorization code request with the specified redirect URI.</summary>
		// Token: 0x06000082 RID: 130
		AuthorizationCodeRequestUrl CreateAuthorizationCodeRequest(string redirectUri);

		/// <summary>Asynchronously exchanges code with a token.</summary>
		/// <param name="userId">User identifier.</param>
		/// <param name="code">Authorization code received from the authorization server.</param>
		/// <param name="redirectUri">Redirect URI which is used in the token request.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <returns>Token response which contains the access token.</returns>
		// Token: 0x06000083 RID: 131
		Task<TokenResponse> ExchangeCodeForTokenAsync(string userId, string code, string redirectUri, CancellationToken taskCancellationToken);

		/// <summary>Asynchronously refreshes an access token using a refresh token.</summary>
		/// <param name="userId">User identifier.</param>
		/// <param name="refreshToken">Refresh token which is used to get a new access token.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <returns>Token response which contains the access token and the input refresh token.</returns>
		// Token: 0x06000084 RID: 132
		Task<TokenResponse> RefreshTokenAsync(string userId, string refreshToken, CancellationToken taskCancellationToken);

		/// <summary>
		/// Asynchronously revokes the specified token. This method disconnects the user's account from the OAuth 2.0
		/// application. It should be called upon removing the user account from the site.</summary>
		/// <remarks>
		/// If revoking the token succeeds, the user's credential is removed from the data store and the user MUST
		/// authorize the application again before the application can access the user's private resources.
		/// </remarks>
		/// <param name="userId">User identifier.</param>
		/// <param name="token">Access token to be revoked.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <returns><c>true</c> if the token was revoked successfully.</returns>        
		// Token: 0x06000085 RID: 133
		Task RevokeTokenAsync(string userId, string token, CancellationToken taskCancellationToken);

		/// <summary>
		/// Indicates if a new token needs to be retrieved and stored regardless of normal circumstances.
		/// </summary>
		// Token: 0x06000086 RID: 134
		bool ShouldForceTokenRetrieval();
	}
}
