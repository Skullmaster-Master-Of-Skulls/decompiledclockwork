using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the response actions that can be taken on an item.
	/// </summary>
	// Token: 0x02000230 RID: 560
	[Flags]
	public enum ResponseActions
	{
		/// <summary>
		/// No action can be taken.
		/// </summary>
		// Token: 0x04000F41 RID: 3905
		None = 0,
		/// <summary>
		/// The item can be accepted.
		/// </summary>
		// Token: 0x04000F42 RID: 3906
		Accept = 1,
		/// <summary>
		/// The item can be tentatively accepted.
		/// </summary>
		// Token: 0x04000F43 RID: 3907
		TentativelyAccept = 2,
		/// <summary>
		/// The item can be declined.
		/// </summary>
		// Token: 0x04000F44 RID: 3908
		Decline = 4,
		/// <summary>
		/// The item can be replied to.
		/// </summary>
		// Token: 0x04000F45 RID: 3909
		Reply = 8,
		/// <summary>
		/// The item can be replied to.
		/// </summary>
		// Token: 0x04000F46 RID: 3910
		ReplyAll = 16,
		/// <summary>
		/// The item can be forwarded.
		/// </summary>
		// Token: 0x04000F47 RID: 3911
		Forward = 32,
		/// <summary>
		/// The item can be cancelled.
		/// </summary>
		// Token: 0x04000F48 RID: 3912
		Cancel = 64,
		/// <summary>
		/// The item can be removed from the calendar.
		/// </summary>
		// Token: 0x04000F49 RID: 3913
		RemoveFromCalendar = 128,
		/// <summary>
		/// The item's read receipt can be suppressed.
		/// </summary>
		// Token: 0x04000F4A RID: 3914
		SuppressReadReceipt = 256,
		/// <summary>
		/// A reply to the item can be posted.
		/// </summary>
		// Token: 0x04000F4B RID: 3915
		PostReply = 512
	}
}
