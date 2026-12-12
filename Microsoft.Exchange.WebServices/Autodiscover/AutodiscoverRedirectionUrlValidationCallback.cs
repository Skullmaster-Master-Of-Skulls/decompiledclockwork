using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Defines a delegate that is used by the AutodiscoverService to ask whether a redirectionUrl can be used.
	/// </summary>
	/// <param name="redirectionUrl">Redirection URL that Autodiscover wants to use.</param>
	/// <returns>Delegate returns true if Autodiscover is allowed to use this URL.</returns>
	// Token: 0x0200000E RID: 14
	// (Invoke) Token: 0x0600003D RID: 61
	public delegate bool AutodiscoverRedirectionUrlValidationCallback(string redirectionUrl);
}
