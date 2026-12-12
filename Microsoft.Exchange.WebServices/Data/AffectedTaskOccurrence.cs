using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Indicates which occurrence of a recurring task should be deleted.
	/// </summary>
	// Token: 0x020001E1 RID: 481
	public enum AffectedTaskOccurrence
	{
		/// <summary>
		/// All occurrences of the recurring task will be deleted.
		/// </summary>
		// Token: 0x04000D21 RID: 3361
		AllOccurrences,
		/// <summary>
		/// Only the current occurrence of the recurring task will be deleted.
		/// </summary>
		// Token: 0x04000D22 RID: 3362
		SpecifiedOccurrenceOnly
	}
}
