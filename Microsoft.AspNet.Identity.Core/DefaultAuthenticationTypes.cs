using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Default authentication types values
	/// </summary>
	// Token: 0x0200002E RID: 46
	public static class DefaultAuthenticationTypes
	{
		/// <summary>
		///     Default value for the main application cookie used by UseSignInCookies
		/// </summary>
		// Token: 0x0400001B RID: 27
		public const string ApplicationCookie = "ApplicationCookie";

		/// <summary>
		///     Default value used for the ExternalSignInAuthenticationType configured by UseSignInCookies
		/// </summary>
		// Token: 0x0400001C RID: 28
		public const string ExternalCookie = "ExternalCookie";

		/// <summary>
		///     Default value used by the UseOAuthBearerTokens method
		/// </summary>
		// Token: 0x0400001D RID: 29
		public const string ExternalBearer = "ExternalBearer";

		/// <summary>
		///     Default value for authentication type used for two factor partial sign in
		/// </summary>
		// Token: 0x0400001E RID: 30
		public const string TwoFactorCookie = "TwoFactorCookie";

		/// <summary>
		///     Default value for authentication type used for two factor remember browser
		/// </summary>
		// Token: 0x0400001F RID: 31
		public const string TwoFactorRememberBrowserCookie = "TwoFactorRememberBrowser";
	}
}
