using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Defines the types of response the Autodiscover service can return.
	/// </summary>
	// Token: 0x020001E6 RID: 486
	internal enum AutodiscoverResponseType
	{
		/// <summary>
		/// The request returned an error.
		/// </summary>
		// Token: 0x04000D40 RID: 3392
		Error,
		/// <summary>
		/// A URL redirection is necessary.
		/// </summary>
		// Token: 0x04000D41 RID: 3393
		RedirectUrl,
		/// <summary>
		/// An address redirection is necessary.
		/// </summary>
		// Token: 0x04000D42 RID: 3394
		RedirectAddress,
		/// <summary>
		/// The request succeeded.
		/// </summary>
		// Token: 0x04000D43 RID: 3395
		Success
	}
}
