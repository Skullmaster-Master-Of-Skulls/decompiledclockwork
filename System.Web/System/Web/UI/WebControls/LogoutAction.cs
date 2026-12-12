using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Indicates the page that the user will be directed to when he or she logs out of the Web site. </summary>
	// Token: 0x02000466 RID: 1126
	public enum LogoutAction
	{
		/// <summary>Reloads the current page with the user logged out.</summary>
		// Token: 0x0400221E RID: 8734
		Refresh,
		/// <summary>Redirects the user to a specified URL.</summary>
		// Token: 0x0400221F RID: 8735
		Redirect,
		/// <summary>Redirects the user to the login page defined in the site's configuration files (Machine.config and Web.config).</summary>
		// Token: 0x04002220 RID: 8736
		RedirectToLoginPage
	}
}
