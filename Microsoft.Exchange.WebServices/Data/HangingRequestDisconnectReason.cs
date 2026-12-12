using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Enumeration of reasons that a hanging request may disconnect.
	/// </summary>
	// Token: 0x0200012B RID: 299
	internal enum HangingRequestDisconnectReason
	{
		/// <summary>The server cleanly closed the connection.</summary>
		// Token: 0x04000933 RID: 2355
		Clean,
		/// <summary>The client closed the connection.</summary>
		// Token: 0x04000934 RID: 2356
		UserInitiated,
		/// <summary>The connection timed out do to a lack of a heartbeat received.</summary>
		// Token: 0x04000935 RID: 2357
		Timeout,
		/// <summary>An exception occurred on the connection</summary>
		// Token: 0x04000936 RID: 2358
		Exception
	}
}
