using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines flags to control tracing details.
	/// </summary>
	// Token: 0x0200024C RID: 588
	[Flags]
	public enum TraceFlags : long
	{
		/// <summary>
		/// No tracing.
		/// </summary>
		// Token: 0x040011F4 RID: 4596
		None = 0L,
		/// <summary>
		/// Trace EWS request messages.
		/// </summary>
		// Token: 0x040011F5 RID: 4597
		EwsRequest = 1L,
		/// <summary>
		/// Trace EWS response messages.
		/// </summary>
		// Token: 0x040011F6 RID: 4598
		EwsResponse = 2L,
		/// <summary>
		/// Trace EWS response HTTP headers.
		/// </summary>
		// Token: 0x040011F7 RID: 4599
		EwsResponseHttpHeaders = 4L,
		/// <summary>
		/// Trace Autodiscover request messages.
		/// </summary>
		// Token: 0x040011F8 RID: 4600
		AutodiscoverRequest = 8L,
		/// <summary>
		/// Trace Autodiscover response messages.
		/// </summary>
		// Token: 0x040011F9 RID: 4601
		AutodiscoverResponse = 16L,
		/// <summary>
		/// Trace Autodiscover response HTTP headers.
		/// </summary>
		// Token: 0x040011FA RID: 4602
		AutodiscoverResponseHttpHeaders = 32L,
		/// <summary>
		/// Trace Autodiscover configuration logic.
		/// </summary>
		// Token: 0x040011FB RID: 4603
		AutodiscoverConfiguration = 64L,
		/// <summary>
		/// Trace messages used in debugging the Exchange Web Services Managed API
		/// </summary>
		// Token: 0x040011FC RID: 4604
		DebugMessage = 128L,
		/// <summary>
		/// Trace EWS request HTTP headers.
		/// </summary>
		// Token: 0x040011FD RID: 4605
		EwsRequestHttpHeaders = 256L,
		/// <summary>
		/// Trace Autodiscover request HTTP headers.
		/// </summary>
		// Token: 0x040011FE RID: 4606
		AutodiscoverRequestHttpHeaders = 512L,
		/// <summary>
		/// All trace types enabled.
		/// </summary>
		// Token: 0x040011FF RID: 4607
		All = 9223372036854775807L
	}
}
