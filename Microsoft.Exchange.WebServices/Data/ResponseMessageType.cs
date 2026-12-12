using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of a ResponseMessage object.
	/// </summary>
	// Token: 0x02000231 RID: 561
	public enum ResponseMessageType
	{
		/// <summary>
		/// The ResponseMessage is a reply to the sender of a message.
		/// </summary>
		// Token: 0x04000F4D RID: 3917
		Reply,
		/// <summary>
		/// The ResponseMessage is a reply to the sender and all the recipients of a message.
		/// </summary>
		// Token: 0x04000F4E RID: 3918
		ReplyAll,
		/// <summary>
		/// The ResponseMessage is a forward.
		/// </summary>
		// Token: 0x04000F4F RID: 3919
		Forward
	}
}
