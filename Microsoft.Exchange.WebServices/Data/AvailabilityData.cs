using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of data that can be requested via GetUserAvailability.
	/// </summary>
	// Token: 0x020001E7 RID: 487
	public enum AvailabilityData
	{
		/// <summary>
		/// Only return free/busy data.
		/// </summary>
		// Token: 0x04000D45 RID: 3397
		FreeBusy,
		/// <summary>
		/// Only return suggestions.
		/// </summary>
		// Token: 0x04000D46 RID: 3398
		Suggestions,
		/// <summary>
		/// Return both free/busy data and suggestions.
		/// </summary>
		// Token: 0x04000D47 RID: 3399
		FreeBusyAndSuggestions
	}
}
