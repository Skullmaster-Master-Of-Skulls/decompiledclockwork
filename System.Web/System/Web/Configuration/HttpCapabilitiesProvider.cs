using System;

namespace System.Web.Configuration
{
	/// <summary>Enables you to customize browser definitions. You can also customize the algorithm that identifies the browser based on information in the incoming <see cref="T:System.Web.HttpRequest" />.</summary>
	// Token: 0x020006F2 RID: 1778
	public abstract class HttpCapabilitiesProvider
	{
		/// <summary>Gets the <see cref="T:System.Web.HttpBrowserCapabilities" /> object for the current browser.</summary>
		/// <param name="request">The current <see cref="T:System.Web.HttpRequest" /> object.</param>
		/// <returns>The <see cref="T:System.Web.HttpBrowserCapabilities" /> object for the current browser.</returns>
		// Token: 0x060055D7 RID: 21975
		public abstract HttpBrowserCapabilities GetBrowserCapabilities(HttpRequest request);
	}
}
