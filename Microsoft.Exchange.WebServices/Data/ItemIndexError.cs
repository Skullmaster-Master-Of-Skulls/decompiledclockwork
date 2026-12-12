using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Item index error
	/// </summary>
	// Token: 0x02000277 RID: 631
	public enum ItemIndexError
	{
		/// <summary>
		/// None
		/// </summary>
		// Token: 0x040012DB RID: 4827
		None,
		/// <summary>
		/// Generic error
		/// </summary>
		// Token: 0x040012DC RID: 4828
		GenericError,
		/// <summary>
		/// Timeout
		/// </summary>
		// Token: 0x040012DD RID: 4829
		Timeout,
		/// <summary>
		/// Stale event
		/// </summary>
		// Token: 0x040012DE RID: 4830
		StaleEvent,
		/// <summary>
		/// Mailbox offline
		/// </summary>
		// Token: 0x040012DF RID: 4831
		MailboxOffline,
		/// <summary>
		/// Too many attachments to index
		/// </summary>
		// Token: 0x040012E0 RID: 4832
		AttachmentLimitReached,
		/// <summary>
		/// Data is truncated
		/// </summary>
		// Token: 0x040012E1 RID: 4833
		MarsWriterTruncation
	}
}
