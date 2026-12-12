using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// TeamMailbox lifecycle state
	/// </summary>
	// Token: 0x0200024B RID: 587
	public enum TeamMailboxLifecycleState
	{
		/// <summary>
		/// Active
		/// </summary>
		// Token: 0x040011EF RID: 4591
		[EwsEnum("Active")]
		Active,
		/// <summary>
		/// Closed
		/// </summary>
		// Token: 0x040011F0 RID: 4592
		[EwsEnum("Closed")]
		Closed,
		/// <summary>
		/// Unlinked
		/// </summary>
		// Token: 0x040011F1 RID: 4593
		[EwsEnum("Unlinked")]
		Unlinked,
		/// <summary>
		/// PendingDelete
		/// </summary>
		// Token: 0x040011F2 RID: 4594
		[EwsEnum("PendingDelete")]
		PendingDelete
	}
}
