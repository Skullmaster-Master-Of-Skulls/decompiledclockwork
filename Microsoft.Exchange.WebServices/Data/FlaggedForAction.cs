using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the follow-up actions that may be stamped on a message.
	/// </summary>
	// Token: 0x02000209 RID: 521
	public enum FlaggedForAction
	{
		/// <summary>
		/// The message is flagged with any action.
		/// </summary>
		// Token: 0x04000E19 RID: 3609
		Any,
		/// <summary>
		/// The recipient is requested to call the sender.
		/// </summary>
		// Token: 0x04000E1A RID: 3610
		Call,
		/// <summary>
		/// The recipient is requested not to forward the message.
		/// </summary>
		// Token: 0x04000E1B RID: 3611
		DoNotForward,
		/// <summary>
		/// The recipient is requested to follow up on the message.
		/// </summary>
		// Token: 0x04000E1C RID: 3612
		FollowUp,
		/// <summary>
		/// The recipient received the message for information.
		/// </summary>
		// Token: 0x04000E1D RID: 3613
		FYI,
		/// <summary>
		/// The recipient is requested to forward the message.
		/// </summary>
		// Token: 0x04000E1E RID: 3614
		Forward,
		/// <summary>
		/// The recipient is informed that a response to the message is not required.
		/// </summary>
		// Token: 0x04000E1F RID: 3615
		NoResponseNecessary,
		/// <summary>
		/// The recipient is requested to read the message.
		/// </summary>
		// Token: 0x04000E20 RID: 3616
		Read,
		/// <summary>
		/// The recipient is requested to reply to the sender of the message.
		/// </summary>
		// Token: 0x04000E21 RID: 3617
		Reply,
		/// <summary>
		/// The recipient is requested to reply to everyone the message was sent to.
		/// </summary>
		// Token: 0x04000E22 RID: 3618
		ReplyToAll,
		/// <summary>
		/// The recipient is requested to review the message.
		/// </summary>
		// Token: 0x04000E23 RID: 3619
		Review
	}
}
