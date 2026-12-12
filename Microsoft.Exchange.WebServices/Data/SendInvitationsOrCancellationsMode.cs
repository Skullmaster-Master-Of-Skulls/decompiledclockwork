using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines if/how meeting invitations or cancellations should be sent to attendees when an appointment is updated.
	/// </summary>
	// Token: 0x0200023C RID: 572
	public enum SendInvitationsOrCancellationsMode
	{
		/// <summary>
		/// No meeting invitation/cancellation is sent.
		/// </summary>
		// Token: 0x04000FE9 RID: 4073
		SendToNone,
		/// <summary>
		/// Meeting invitations/cancellations are sent to all attendees.
		/// </summary>
		// Token: 0x04000FEA RID: 4074
		SendOnlyToAll,
		/// <summary>
		/// Meeting invitations/cancellations are sent only to attendees that have been added or modified.
		/// </summary>
		// Token: 0x04000FEB RID: 4075
		SendOnlyToChanged,
		/// <summary>
		/// Meeting invitations/cancellations are sent to all attendees and a copy is saved in the organizer's Sent Items folder.
		/// </summary>
		// Token: 0x04000FEC RID: 4076
		SendToAllAndSaveCopy,
		/// <summary>
		/// Meeting invitations/cancellations are sent only to attendees that have been added or modified and a copy is saved in the organizer's Sent Items folder.
		/// </summary>
		// Token: 0x04000FED RID: 4077
		SendToChangedAndSaveCopy
	}
}
