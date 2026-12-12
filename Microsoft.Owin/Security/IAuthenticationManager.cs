using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Used to interact with authentication middleware that have been chained in the pipeline
	/// </summary>
	// Token: 0x0200004B RID: 75
	public interface IAuthenticationManager
	{
		/// <summary>
		/// Returns the current user for the request
		/// </summary>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600025F RID: 607
		// (set) Token: 0x06000260 RID: 608
		ClaimsPrincipal User { get; set; }

		/// <summary>
		/// Exposes the security.Challenge environment value as a strong type.
		/// </summary>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000261 RID: 609
		// (set) Token: 0x06000262 RID: 610
		AuthenticationResponseChallenge AuthenticationResponseChallenge { get; set; }

		/// <summary>
		/// Exposes the security.SignIn environment value as a strong type.
		/// </summary>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000263 RID: 611
		// (set) Token: 0x06000264 RID: 612
		AuthenticationResponseGrant AuthenticationResponseGrant { get; set; }

		/// <summary>
		/// Exposes the security.SignOut environment value as a strong type.
		/// </summary>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000265 RID: 613
		// (set) Token: 0x06000266 RID: 614
		AuthenticationResponseRevoke AuthenticationResponseRevoke { get; set; }

		/// <summary>
		/// Lists all of the description data provided by authentication middleware that have been chained
		/// </summary>
		/// <returns>The authentication descriptions</returns>
		// Token: 0x06000267 RID: 615
		IEnumerable<AuthenticationDescription> GetAuthenticationTypes();

		/// <summary>
		/// Lists the description data of all of the authentication middleware which are true for a given predicate
		/// </summary>
		/// <param name="predicate">A function provided by the caller which returns true for descriptions that should be in the returned list</param>
		/// <returns>The authentication descriptions</returns>
		// Token: 0x06000268 RID: 616
		IEnumerable<AuthenticationDescription> GetAuthenticationTypes(Func<AuthenticationDescription, bool> predicate);

		/// <summary>
		/// Call back through the middleware to ask for a specific form of authentication to be performed
		/// on the current request
		/// </summary>
		/// <param name="authenticationType">Identifies which middleware should respond to the request
		/// for authentication. This value is compared to the middleware's Options.AuthenticationType property.</param>
		/// <returns>Returns an object with the results of the authentication. The AuthenticationResult.Identity
		/// may be null if authentication failed. Even if the Identity property is null, there may still be 
		/// AuthenticationResult.properties and AuthenticationResult.Description information returned.</returns>
		// Token: 0x06000269 RID: 617
		Task<AuthenticateResult> AuthenticateAsync(string authenticationType);

		/// <summary>
		/// Called to perform any number of authentication mechanisms on the current request.
		/// </summary>
		/// <param name="authenticationTypes">Identifies one or more middleware which should attempt to respond</param>
		/// <returns>Returns the AuthenticationResult information from the middleware which responded. The 
		/// order is determined by the order the middleware are in the pipeline. Latest added is first in the list.</returns>
		// Token: 0x0600026A RID: 618
		Task<IEnumerable<AuthenticateResult>> AuthenticateAsync(string[] authenticationTypes);

		/// <summary>
		/// Add information into the response environment that will cause the authentication middleware to challenge
		/// the caller to authenticate. This also changes the status code of the response to 401. The nature of that 
		/// challenge varies greatly, and ranges from adding a response header or changing the 401 status code to 
		/// a 302 redirect.
		/// </summary>
		/// <param name="properties">Additional arbitrary values which may be used by particular authentication types.</param>
		/// <param name="authenticationTypes">Identify which middleware should perform their alterations on the
		/// response. If the authenticationTypes is null or empty, that means the 
		/// AuthenticationMode.Active middleware should perform their alterations on the response.</param>
		// Token: 0x0600026B RID: 619
		void Challenge(AuthenticationProperties properties, params string[] authenticationTypes);

		/// <summary>
		/// Add information into the response environment that will cause the authentication middleware to challenge
		/// the caller to authenticate. This also changes the status code of the response to 401. The nature of that 
		/// challenge varies greatly, and ranges from adding a response header or changing the 401 status code to 
		/// a 302 redirect.
		/// </summary>
		/// <param name="authenticationTypes">Identify which middleware should perform their alterations on the
		/// response. If the authenticationTypes is null or empty, that means the 
		/// AuthenticationMode.Active middleware should perform their alterations on the response.</param>
		// Token: 0x0600026C RID: 620
		void Challenge(params string[] authenticationTypes);

		/// <summary>
		/// Add information to the response environment that will cause the appropriate authentication middleware
		/// to grant a claims-based identity to the recipient of the response. The exact mechanism of this may vary.
		/// Examples include setting a cookie, to adding a fragment on the redirect url, or producing an OAuth2
		/// access code or token response.
		/// </summary>
		/// <param name="properties">Contains additional properties the middleware are expected to persist along with
		/// the claims. These values will be returned as the AuthenticateResult.properties collection when AuthenticateAsync
		/// is called on subsequent requests.</param>
		/// <param name="identities">Determines which claims are granted to the signed in user. The 
		/// ClaimsIdentity.AuthenticationType property is compared to the middleware's Options.AuthenticationType 
		/// value to determine which claims are granted by which middleware. The recommended use is to have a single
		/// ClaimsIdentity which has the AuthenticationType matching a specific middleware.</param>
		// Token: 0x0600026D RID: 621
		void SignIn(AuthenticationProperties properties, params ClaimsIdentity[] identities);

		/// <summary>
		/// Add information to the response environment that will cause the appropriate authentication middleware
		/// to grant a claims-based identity to the recipient of the response. The exact mechanism of this may vary.
		/// Examples include setting a cookie, to adding a fragment on the redirect url, or producing an OAuth2
		/// access code or token response.
		/// </summary>
		/// <param name="identities">Determines which claims are granted to the signed in user. The 
		/// ClaimsIdentity.AuthenticationType property is compared to the middleware's Options.AuthenticationType 
		/// value to determine which claims are granted by which middleware. The recommended use is to have a single
		/// ClaimsIdentity which has the AuthenticationType matching a specific middleware.</param>
		// Token: 0x0600026E RID: 622
		void SignIn(params ClaimsIdentity[] identities);

		/// <summary>
		/// Add information to the response environment that will cause the appropriate authentication middleware
		/// to revoke any claims identity associated the the caller. The exact method varies.
		/// </summary>
		/// <param name="properties">Additional arbitrary values which may be used by particular authentication types.</param>
		/// <param name="authenticationTypes">Identifies which middleware should perform the work to sign out.
		/// Multiple authentication types may be provided to clear out more than one cookie at a time, or to clear
		/// cookies and redirect to an external single-sign out url.</param>
		// Token: 0x0600026F RID: 623
		void SignOut(AuthenticationProperties properties, params string[] authenticationTypes);

		/// <summary>
		/// Add information to the response environment that will cause the appropriate authentication middleware
		/// to revoke any claims identity associated the the caller. The exact method varies.
		/// </summary>
		/// <param name="authenticationTypes">Identifies which middleware should perform the work to sign out.
		/// Multiple authentication types may be provided to clear out more than one cookie at a time, or to clear
		/// cookies and redirect to an external single-sign out url.</param>
		// Token: 0x06000270 RID: 624
		void SignOut(params string[] authenticationTypes);
	}
}
