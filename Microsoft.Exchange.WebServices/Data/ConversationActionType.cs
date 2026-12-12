using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines actions applicable to Conversation.
	/// </summary>
	// Token: 0x020001F5 RID: 501
	internal enum ConversationActionType
	{
		/// <summary>
		/// Categorizes every current and future message in the conversation
		/// </summary>
		// Token: 0x04000D81 RID: 3457
		AlwaysCategorize,
		/// <summary>
		/// Deletes every current and future message in the conversation
		/// </summary>
		// Token: 0x04000D82 RID: 3458
		AlwaysDelete,
		/// <summary>
		/// Moves every current and future message in the conversation
		/// </summary>
		// Token: 0x04000D83 RID: 3459
		AlwaysMove,
		/// <summary>
		/// Deletes current item in context folder in the conversation
		/// </summary>
		// Token: 0x04000D84 RID: 3460
		Delete,
		/// <summary>
		/// Moves current item in context folder in the conversation
		/// </summary>
		// Token: 0x04000D85 RID: 3461
		Move,
		/// <summary>
		/// Copies current item in context folder in the conversation
		/// </summary>
		// Token: 0x04000D86 RID: 3462
		Copy,
		/// <summary>
		/// Marks current item in context folder in the conversation with
		/// provided read state
		/// </summary>
		// Token: 0x04000D87 RID: 3463
		SetReadState,
		/// <summary>
		/// Set retention policy.
		/// </summary>
		// Token: 0x04000D88 RID: 3464
		SetRetentionPolicy,
		/// <summary>
		/// Flag current items in context folder in the conversation with provided flag state.
		/// </summary>
		// Token: 0x04000D89 RID: 3465
		Flag
	}
}
