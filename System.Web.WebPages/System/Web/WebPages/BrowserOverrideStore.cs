using System;

namespace System.Web.WebPages
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.The current BrowserOverrideStore is used to get and set the user agent of a request.</summary>
	// Token: 0x02000014 RID: 20
	public abstract class BrowserOverrideStore
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Looks for a user agent by searching for the browser override cookie.</summary>
		/// <returns>The user agent.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		// Token: 0x060000B1 RID: 177
		public abstract string GetOverriddenUserAgent(HttpContextBase httpContext);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Adds a browser override cookie with the set user agent to the response of the current request.</summary>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="userAgent">The user agent.</param>
		// Token: 0x060000B2 RID: 178
		public abstract void SetOverriddenUserAgent(HttpContextBase httpContext, string userAgent);
	}
}
