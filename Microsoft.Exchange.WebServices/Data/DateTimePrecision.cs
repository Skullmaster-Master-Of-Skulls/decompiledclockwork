using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the precision for returned DateTime values
	/// </summary>
	// Token: 0x020001F9 RID: 505
	public enum DateTimePrecision
	{
		/// <summary>
		/// Default value.  No SOAP header emitted.
		/// </summary>
		// Token: 0x04000D97 RID: 3479
		Default,
		/// <summary>
		/// Seconds
		/// </summary>
		// Token: 0x04000D98 RID: 3480
		Seconds,
		/// <summary>
		/// Milliseconds
		/// </summary>
		// Token: 0x04000D99 RID: 3481
		Milliseconds
	}
}
