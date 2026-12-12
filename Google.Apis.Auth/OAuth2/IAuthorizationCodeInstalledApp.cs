using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Flows;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Authorization code flow for an installed application that persists end-user credentials.
	/// </summary>
	// Token: 0x0200000F RID: 15
	public interface IAuthorizationCodeInstalledApp
	{
		/// <summary>Gets the authorization code flow.</summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003F RID: 63
		IAuthorizationCodeFlow Flow { get; }

		/// <summary>Gets the code receiver.</summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000040 RID: 64
		ICodeReceiver CodeReceiver { get; }

		/// <summary>Asynchronously authorizes the installed application to access user's protected data.</summary>
		/// <param name="userId">User identifier</param>
		/// <param name="taskCancellationToken">Cancellation token to cancel an operation</param>
		/// <returns>The user's credential</returns>
		// Token: 0x06000041 RID: 65
		Task<UserCredential> AuthorizeAsync(string userId, CancellationToken taskCancellationToken);
	}
}
