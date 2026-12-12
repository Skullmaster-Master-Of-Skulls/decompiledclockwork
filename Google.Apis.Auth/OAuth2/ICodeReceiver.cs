using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>OAuth 2.0 verification code receiver.</summary>
	// Token: 0x02000010 RID: 16
	public interface ICodeReceiver
	{
		/// <summary>Gets the redirected URI.</summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000042 RID: 66
		string RedirectUri { get; }

		/// <summary>Receives the authorization code.</summary>
		/// <param name="url">The authorization code request URL</param>
		/// <param name="taskCancellationToken">Cancellation token</param>
		/// <returns>The authorization code response</returns>
		// Token: 0x06000043 RID: 67
		Task<AuthorizationCodeResponseUrl> ReceiveCodeAsync(AuthorizationCodeRequestUrl url, CancellationToken taskCancellationToken);
	}
}
