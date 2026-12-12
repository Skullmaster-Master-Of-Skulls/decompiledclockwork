using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Enum MailboxSearchScopeType
	/// </summary>
	// Token: 0x0200021A RID: 538
	internal enum MailboxSearchScopeType
	{
		/// <summary>
		/// The legacy exchange DN
		/// </summary>
		// Token: 0x04000E9D RID: 3741
		LegacyExchangeDN,
		/// <summary>
		/// The public folder
		/// </summary>
		// Token: 0x04000E9E RID: 3742
		PublicFolder,
		/// <summary>
		/// The recipient
		/// </summary>
		// Token: 0x04000E9F RID: 3743
		Recipient,
		/// <summary>
		/// The mailbox GUID
		/// </summary>
		// Token: 0x04000EA0 RID: 3744
		MailboxGuid,
		/// <summary>
		/// All public folders
		/// </summary>
		// Token: 0x04000EA1 RID: 3745
		AllPublicFolders,
		/// <summary>
		/// All mailboxes
		/// </summary>
		// Token: 0x04000EA2 RID: 3746
		AllMailboxes,
		/// <summary>
		/// The saved search id
		/// </summary>
		// Token: 0x04000EA3 RID: 3747
		SavedSearchId,
		/// <summary>
		/// The auto detect
		/// </summary>
		// Token: 0x04000EA4 RID: 3748
		AutoDetect
	}
}
