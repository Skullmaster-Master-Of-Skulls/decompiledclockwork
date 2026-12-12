using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the types of event that can occur in a folder.
	/// </summary>
	// Token: 0x02000204 RID: 516
	public enum EventType
	{
		/// <summary>
		/// This event is sent to a client application by push notifications to indicate that
		/// the subscription is still alive.
		/// </summary>
		// Token: 0x04000DED RID: 3565
		[EwsEnum("StatusEvent")]
		Status,
		/// <summary>
		/// This event indicates that a new e-mail message was received.
		/// </summary>
		// Token: 0x04000DEE RID: 3566
		[EwsEnum("NewMailEvent")]
		NewMail,
		/// <summary>
		/// This event indicates that an item or folder has been deleted.
		/// </summary>
		// Token: 0x04000DEF RID: 3567
		[EwsEnum("DeletedEvent")]
		Deleted,
		/// <summary>
		/// This event indicates that an item or folder has been modified.
		/// </summary>
		// Token: 0x04000DF0 RID: 3568
		[EwsEnum("ModifiedEvent")]
		Modified,
		/// <summary>
		/// This event indicates that an item or folder has been moved to another folder.
		/// </summary>
		// Token: 0x04000DF1 RID: 3569
		[EwsEnum("MovedEvent")]
		Moved,
		/// <summary>
		/// This event indicates that an item or folder has been copied to another folder.
		/// </summary>
		// Token: 0x04000DF2 RID: 3570
		[EwsEnum("CopiedEvent")]
		Copied,
		/// <summary>
		/// This event indicates that a new item or folder has been created.
		/// </summary>
		// Token: 0x04000DF3 RID: 3571
		[EwsEnum("CreatedEvent")]
		Created,
		/// <summary>
		/// This event indicates that free/busy has changed. This is only supported in 2010 SP1 or later
		/// </summary>
		// Token: 0x04000DF4 RID: 3572
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		[EwsEnum("FreeBusyChangedEvent")]
		FreeBusyChanged
	}
}
