using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Disable reason type
	/// </summary>
	// Token: 0x020000FE RID: 254
	public enum DisableReasonType
	{
		/// <summary>
		/// Extension is being disabled with no reason
		/// </summary>
		// Token: 0x040008D5 RID: 2261
		NoReason,
		/// <summary>
		/// Extension is being disabled from Outlook due to performance reasons
		/// </summary>
		// Token: 0x040008D6 RID: 2262
		OutlookClientPerformance,
		/// <summary>
		/// Extension is being disabled from OWA due to performance reasons
		/// </summary>
		// Token: 0x040008D7 RID: 2263
		OWAClientPerformance,
		/// <summary>
		/// Extension is being disabled from MOWA due to performance reasons
		/// </summary>
		// Token: 0x040008D8 RID: 2264
		MobileClientPerformance
	}
}
