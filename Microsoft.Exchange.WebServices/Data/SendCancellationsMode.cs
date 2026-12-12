using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines how meeting cancellations should be sent to attendees when an appointment is deleted.
	/// </summary>
	// Token: 0x0200023A RID: 570
	public enum SendCancellationsMode
	{
		/// <summary>
		/// No meeting cancellation is sent.
		/// </summary>
		// Token: 0x04000FE1 RID: 4065
		SendToNone,
		/// <summary>
		/// Meeting cancellations are sent to all attendees.
		/// </summary>
		// Token: 0x04000FE2 RID: 4066
		SendOnlyToAll,
		/// <summary>
		/// Meeting cancellations are sent to all attendees and a copy of the cancellation message is saved in the organizer's Sent Items folder.
		/// </summary>
		// Token: 0x04000FE3 RID: 4067
		SendToAllAndSaveCopy
	}
}
