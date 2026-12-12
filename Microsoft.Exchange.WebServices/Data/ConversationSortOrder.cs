using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the order in which conversation nodes should be returned by GetConversationItems.
	/// </summary>
	// Token: 0x020001F8 RID: 504
	public enum ConversationSortOrder
	{
		/// <summary>
		/// Tree order, ascending
		/// </summary>
		// Token: 0x04000D92 RID: 3474
		TreeOrderAscending,
		/// <summary>
		/// Tree order, descending.
		/// </summary>
		// Token: 0x04000D93 RID: 3475
		TreeOrderDescending,
		/// <summary>
		/// Chronological order, ascending.
		/// </summary>
		// Token: 0x04000D94 RID: 3476
		DateOrderAscending,
		/// <summary>
		/// Chronological order, descending.
		/// </summary>
		// Token: 0x04000D95 RID: 3477
		DateOrderDescending
	}
}
