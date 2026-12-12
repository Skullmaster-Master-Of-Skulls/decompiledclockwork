using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies values for how the URL of the original request is handled when a custom error page is displayed.</summary>
	// Token: 0x020006CE RID: 1742
	public enum CustomErrorsRedirectMode
	{
		/// <summary>Display the error page and change the URL of the original request.</summary>
		// Token: 0x04002C26 RID: 11302
		ResponseRedirect,
		/// <summary>Display the error page without changing the original URL.</summary>
		// Token: 0x04002C27 RID: 11303
		ResponseRewrite
	}
}
