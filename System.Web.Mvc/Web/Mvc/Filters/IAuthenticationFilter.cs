using System;

namespace System.Web.Mvc.Filters
{
	/// <summary>Defines a filter that performs authentication.</summary>
	// Token: 0x0200007B RID: 123
	public interface IAuthenticationFilter
	{
		/// <summary>Authenticates the request.</summary>
		/// <param name="filterContext">The context to use for authentication.</param>
		// Token: 0x060003CA RID: 970
		void OnAuthentication(AuthenticationContext filterContext);

		/// <summary>Adds an authentication challenge to the current <see cref="T:System.Web.Mvc.ActionResult" />.</summary>
		/// <param name="filterContext">The context to use for the authentication challenge.</param>
		// Token: 0x060003CB RID: 971
		void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext);
	}
}
