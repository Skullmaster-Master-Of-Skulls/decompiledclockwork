using System;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Util.Store;

namespace Google.Apis.Auth.OAuth2.Web
{
	/// <summary>Auth Utility methods for web development.</summary>
	// Token: 0x0200001B RID: 27
	public class AuthWebUtility
	{
		/// <summary>Extracts the redirect URI from the state OAuth2 parameter.</summary>
		/// <remarks>
		/// If the data store is not <c>null</c>, this method verifies that the state parameter which was returned
		/// from the authorization server is the same as the one we set before redirecting to the authorization server.
		/// </remarks>
		/// <param name="dataStore">The data store which contains the original state parameter.</param>
		/// <param name="userId">User identifier.</param>
		/// <param name="state">
		/// The authorization state parameter which we got back from the authorization server.
		/// </param>
		/// <returns>Redirect URI to the address which initializes the authorization code flow.</returns>
		// Token: 0x060000A8 RID: 168 RVA: 0x000031DC File Offset: 0x000013DC
		public static async Task<string> ExtracRedirectFromState(IDataStore dataStore, string userId, string state)
		{
			string oauthState = state;
			if (dataStore != null)
			{
				string userKey = "oauth_" + userId;
				string text = await dataStore.GetAsync<string>(userKey).ConfigureAwait(false);
				if (!object.Equals(oauthState, text))
				{
					throw new TokenResponseException(new TokenErrorResponse
					{
						Error = "State is invalid"
					});
				}
				await dataStore.DeleteAsync<string>(userKey).ConfigureAwait(false);
				oauthState = oauthState.Substring(0, oauthState.Length - 8);
				userKey = null;
			}
			return oauthState;
		}
	}
}
