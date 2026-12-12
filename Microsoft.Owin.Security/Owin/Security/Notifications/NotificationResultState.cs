using System;

namespace Microsoft.Owin.Security.Notifications
{
	// Token: 0x02000027 RID: 39
	public enum NotificationResultState
	{
		/// <summary>
		/// Continue with normal processing.
		/// </summary>
		// Token: 0x04000040 RID: 64
		Continue,
		/// <summary>
		/// Discontinue processing the request in the current middleware and pass control to the next one.
		/// </summary>
		// Token: 0x04000041 RID: 65
		Skipped,
		/// <summary>
		/// Discontinue all processing for this request.
		/// </summary>
		// Token: 0x04000042 RID: 66
		HandledResponse
	}
}
