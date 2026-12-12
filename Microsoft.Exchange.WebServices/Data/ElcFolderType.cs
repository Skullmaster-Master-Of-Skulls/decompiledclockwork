using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the folder type of a retention policy tag.
	/// </summary>
	// Token: 0x02000202 RID: 514
	public enum ElcFolderType
	{
		/// <summary>
		/// Calendar folder.
		/// </summary>
		// Token: 0x04000DD5 RID: 3541
		Calendar = 1,
		/// <summary>
		/// Contacts folder.
		/// </summary>
		// Token: 0x04000DD6 RID: 3542
		Contacts,
		/// <summary>
		/// Deleted Items.
		/// </summary>
		// Token: 0x04000DD7 RID: 3543
		DeletedItems,
		/// <summary>
		/// Drafts folder.
		/// </summary>
		// Token: 0x04000DD8 RID: 3544
		Drafts,
		/// <summary>
		/// Inbox.
		/// </summary>
		// Token: 0x04000DD9 RID: 3545
		Inbox,
		/// <summary>
		/// Junk mail.
		/// </summary>
		// Token: 0x04000DDA RID: 3546
		JunkEmail,
		/// <summary>
		/// Journal.
		/// </summary>
		// Token: 0x04000DDB RID: 3547
		Journal,
		/// <summary>
		/// Notes.
		/// </summary>
		// Token: 0x04000DDC RID: 3548
		Notes,
		/// <summary>
		/// Outbox.
		/// </summary>
		// Token: 0x04000DDD RID: 3549
		Outbox,
		/// <summary>
		/// Sent Items.
		/// </summary>
		// Token: 0x04000DDE RID: 3550
		SentItems,
		/// <summary>
		/// Tasks folder.
		/// </summary>
		// Token: 0x04000DDF RID: 3551
		Tasks,
		/// <summary>
		/// Policy applies to all folders that do not have a policy.
		/// </summary>
		// Token: 0x04000DE0 RID: 3552
		All,
		/// <summary>
		/// Policy is for an organizational policy.
		/// </summary>
		// Token: 0x04000DE1 RID: 3553
		ManagedCustomFolder,
		/// <summary>
		/// Policy is for the RSS Subscription (default) folder.
		/// </summary>
		// Token: 0x04000DE2 RID: 3554
		RssSubscriptions,
		/// <summary>
		/// Policy is for the Sync Issues (default) folder.
		/// </summary>
		// Token: 0x04000DE3 RID: 3555
		SyncIssues,
		/// <summary>
		/// Policy is for the Conversation History (default) folder.
		/// This folder is used by the Office Communicator to archive IM conversations.
		/// </summary>
		// Token: 0x04000DE4 RID: 3556
		ConversationHistory,
		/// <summary>
		/// Policy is for the personal folders.
		/// </summary>
		// Token: 0x04000DE5 RID: 3557
		Personal,
		/// <summary>
		/// Policy is for Dumpster 2.0.
		/// </summary>
		// Token: 0x04000DE6 RID: 3558
		RecoverableItems,
		/// <summary>
		/// Non IPM Subtree root.
		/// </summary>
		// Token: 0x04000DE7 RID: 3559
		NonIpmRoot
	}
}
