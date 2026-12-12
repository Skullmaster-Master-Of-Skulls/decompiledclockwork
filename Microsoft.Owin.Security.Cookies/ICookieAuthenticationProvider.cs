using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Specifies callback methods which the <see cref="T:Microsoft.Owin.Security.Cookies.CookieAuthenticationMiddleware"></see> invokes to enable developer control over the authentication process. /&gt;
	/// </summary>
	// Token: 0x02000009 RID: 9
	public interface ICookieAuthenticationProvider
	{
		/// <summary>
		/// Called each time a request identity has been validated by the middleware. By implementing this method the
		/// application may alter or reject the identity which has arrived with the request.
		/// </summary>
		/// <param name="context">Contains information about the login session as well as the user <see cref="T:System.Security.Claims.ClaimsIdentity" />.</param>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> representing the completed operation.</returns>
		// Token: 0x0600002E RID: 46
		Task ValidateIdentity(CookieValidateIdentityContext context);

		/// <summary>
		/// Called when an endpoint has provided sign in information before it is converted into a cookie. By
		/// implementing this method the claims and extra information that go into the ticket may be altered.
		/// </summary>
		/// <param name="context">Contains information about the login session as well as the user <see cref="T:System.Security.Claims.ClaimsIdentity" />.</param>
		// Token: 0x0600002F RID: 47
		void ResponseSignIn(CookieResponseSignInContext context);

		/// <summary>
		/// Called when an endpoint has provided sign in information after it is converted into a cookie.
		/// </summary>
		/// <param name="context">Contains information about the login session as well as the user <see cref="T:System.Security.Claims.ClaimsIdentity" />.</param>
		// Token: 0x06000030 RID: 48
		void ResponseSignedIn(CookieResponseSignedInContext context);

		/// <summary>
		/// Called when a Challenge, SignIn, or SignOut causes a redirect in the cookie middleware
		/// </summary>
		/// <param name="context">Contains information about the event</param>
		// Token: 0x06000031 RID: 49
		void ApplyRedirect(CookieApplyRedirectContext context);

		/// <summary>
		/// Called during the sign-out flow to augment the cookie cleanup process.
		/// </summary>
		/// <param name="context">Contains information about the login session as well as information about the authentication cookie.</param>
		// Token: 0x06000032 RID: 50
		void ResponseSignOut(CookieResponseSignOutContext context);

		/// <summary>
		/// Called when an exception occurs during request or response processing.
		/// </summary>
		/// <param name="context">Contains information about the exception that occurred</param>
		// Token: 0x06000033 RID: 51
		void Exception(CookieExceptionContext context);
	}
}
