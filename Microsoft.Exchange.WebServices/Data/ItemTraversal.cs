using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the scope of FindItems operations.
	/// </summary>
	// Token: 0x02000215 RID: 533
	public enum ItemTraversal
	{
		/// <summary>
		/// All non deleted items in the specified folder are retrieved.
		/// </summary>
		// Token: 0x04000E84 RID: 3716
		Shallow,
		/// <summary>
		/// Only soft-deleted items are retrieved.
		/// </summary>
		// Token: 0x04000E85 RID: 3717
		SoftDeleted,
		/// <summary>
		/// Only associated items are retrieved (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000E86 RID: 3718
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		Associated
	}
}
