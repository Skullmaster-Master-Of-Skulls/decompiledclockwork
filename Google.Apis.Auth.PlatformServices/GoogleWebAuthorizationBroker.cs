using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Util.Store;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>A helper utility to manage the authorization code flow.</summary>
	// Token: 0x02000005 RID: 5
	public class GoogleWebAuthorizationBroker
	{
		/// <summary>Asynchronously authorizes the specified user.</summary>
		/// <remarks>
		/// In case no data store is specified, <see cref="T:Google.Apis.Util.Store.FileDataStore" /> will be used by 
		/// default.
		/// </remarks>
		/// <param name="clientSecrets">The client secrets.</param>
		/// <param name="scopes">
		/// The scopes which indicate the Google API access your application is requesting.
		/// </param>
		/// <param name="user">The user to authorize.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation.</param>
		/// <param name="dataStore">The data store, if not specified a file data store will be used.</param>
		/// <param name="codeReceiver">The code receiver, if not specified a local server code receiver will be used.</param>
		/// <returns>User credential.</returns>
		// Token: 0x06000020 RID: 32 RVA: 0x00002530 File Offset: 0x00000730
		public static async Task<UserCredential> AuthorizeAsync(ClientSecrets clientSecrets, IEnumerable<string> scopes, string user, CancellationToken taskCancellationToken, IDataStore dataStore = null, ICodeReceiver codeReceiver = null)
		{
			return await GoogleWebAuthorizationBroker.AuthorizeAsync(new GoogleAuthorizationCodeFlow.Initializer
			{
				ClientSecrets = clientSecrets
			}, scopes, user, taskCancellationToken, dataStore, codeReceiver).ConfigureAwait(false);
		}

		/// <summary>Asynchronously authorizes the specified user.</summary>
		/// <remarks>
		/// In case no data store is specified, <see cref="T:Google.Apis.Util.Store.FileDataStore" /> will be used by 
		/// default.
		/// </remarks>
		/// <param name="clientSecretsStream">
		/// The client secrets stream. The authorization code flow constructor is responsible for disposing the stream.
		/// </param>
		/// <param name="scopes">
		/// The scopes which indicate the Google API access your application is requesting.
		/// </param>
		/// <param name="user">The user to authorize.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation.</param>
		/// <param name="dataStore">The data store, if not specified a file data store will be used.</param>
		/// <param name="codeReceiver">The code receiver, if not specified a local server code receiver will be used.</param>
		/// <returns>User credential.</returns>
		// Token: 0x06000021 RID: 33 RVA: 0x000025A0 File Offset: 0x000007A0
		public static async Task<UserCredential> AuthorizeAsync(Stream clientSecretsStream, IEnumerable<string> scopes, string user, CancellationToken taskCancellationToken, IDataStore dataStore = null, ICodeReceiver codeReceiver = null)
		{
			return await GoogleWebAuthorizationBroker.AuthorizeAsync(new GoogleAuthorizationCodeFlow.Initializer
			{
				ClientSecretsStream = clientSecretsStream
			}, scopes, user, taskCancellationToken, dataStore, codeReceiver).ConfigureAwait(false);
		}

		/// <summary>
		/// Asynchronously reauthorizes the user. This method should be called if the users want to authorize after 
		/// they revoked the token.
		/// </summary>
		/// <param name="userCredential">The current user credential. Its <see cref="P:Google.Apis.Auth.OAuth2.UserCredential.Token" /> will be
		/// updated. </param>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation.</param>
		/// <param name="codeReceiver">The code receiver, if not specified a local server code receiver will be used.</param>
		// Token: 0x06000022 RID: 34 RVA: 0x00002610 File Offset: 0x00000810
		public static async Task ReauthorizeAsync(UserCredential userCredential, CancellationToken taskCancellationToken, ICodeReceiver codeReceiver = null)
		{
			codeReceiver = codeReceiver ?? new LocalServerCodeReceiver();
			UserCredential userCredential2 = await new AuthorizationCodeInstalledApp(userCredential.Flow, codeReceiver).AuthorizeAsync(userCredential.UserId, taskCancellationToken).ConfigureAwait(false);
			userCredential.Token = userCredential2.Token;
		}

		/// <summary>The core logic for asynchronously authorizing the specified user.</summary>
		/// <param name="initializer">The authorization code initializer.</param>
		/// <param name="scopes">
		/// The scopes which indicate the Google API access your application is requesting.
		/// </param>
		/// <param name="user">The user to authorize.</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation.</param>
		/// <param name="dataStore">The data store, if not specified a file data store will be used.</param>
		/// <param name="codeReceiver">The code receiver, if not specified a local server code receiver will be used.</param>
		/// <returns>User credential.</returns>
		// Token: 0x06000023 RID: 35 RVA: 0x00002668 File Offset: 0x00000868
		public static async Task<UserCredential> AuthorizeAsync(GoogleAuthorizationCodeFlow.Initializer initializer, IEnumerable<string> scopes, string user, CancellationToken taskCancellationToken, IDataStore dataStore = null, ICodeReceiver codeReceiver = null)
		{
			initializer.Scopes = scopes;
			initializer.DataStore = dataStore ?? new FileDataStore(GoogleWebAuthorizationBroker.Folder, false);
			IAuthorizationCodeFlow authorizationCodeFlow = new GoogleAuthorizationCodeFlow(initializer);
			codeReceiver = codeReceiver ?? new LocalServerCodeReceiver();
			return await new AuthorizationCodeInstalledApp(authorizationCodeFlow, codeReceiver).AuthorizeAsync(user, taskCancellationToken).ConfigureAwait(false);
		}

		/// <summary>The folder which is used by the <see cref="T:Google.Apis.Util.Store.FileDataStore" />.</summary>
		/// <remarks>
		/// The reason that this is not 'private const' is that a user can change it and store the credentials in a
		/// different location.
		/// </remarks>
		// Token: 0x0400000E RID: 14
		public static string Folder = "Google.Apis.Auth";
	}
}
