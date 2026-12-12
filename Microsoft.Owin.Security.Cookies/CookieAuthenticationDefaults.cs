using System;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Default values related to cookie-based authentication middleware
	/// </summary>
	// Token: 0x02000002 RID: 2
	public static class CookieAuthenticationDefaults
	{
		/// <summary>
		/// The default value used for CookieAuthenticationOptions.AuthenticationType
		/// </summary>
		// Token: 0x04000001 RID: 1
		public const string AuthenticationType = "Cookies";

		/// <summary>
		/// The prefix used to provide a default CookieAuthenticationOptions.CookieName
		/// </summary>
		// Token: 0x04000002 RID: 2
		public const string CookiePrefix = ".AspNet.";

		/// <summary>
		/// The default value of the CookieAuthenticationOptions.ReturnUrlParameter
		/// </summary>
		// Token: 0x04000003 RID: 3
		public const string ReturnUrlParameter = "ReturnUrl";

		/// <summary>
		/// The default value used by UseApplicationSignInCookie for the
		/// CookieAuthenticationOptions.LoginPath
		/// </summary>
		// Token: 0x04000004 RID: 4
		public static readonly PathString LoginPath = new PathString("/Account/Login");

		/// <summary>
		/// The default value used by UseApplicationSignInCookie for the
		/// CookieAuthenticationOptions.LogoutPath
		/// </summary>
		// Token: 0x04000005 RID: 5
		public static readonly PathString LogoutPath = new PathString("/Account/Logout");
	}
}
