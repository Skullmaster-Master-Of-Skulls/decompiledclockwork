using System;
using System.Net;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Delegate method to handle capturing http response headers.
	/// </summary>
	/// <param name="responseHeaders">Http response headers.</param>
	// Token: 0x0200028E RID: 654
	// (Invoke) Token: 0x06001730 RID: 5936
	public delegate void ResponseHeadersCapturedHandler(WebHeaderCollection responseHeaders);
}
