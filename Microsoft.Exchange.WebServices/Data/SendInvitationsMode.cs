using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines if/how meeting invitations are sent.
	/// </summary>
	// Token: 0x0200023B RID: 571
	public enum SendInvitationsMode
	{
		/// <summary>
		/// No meeting invitation is sent.
		/// </summary>
		// Token: 0x04000FE5 RID: 4069
		SendToNone,
		/// <summary>
		/// Meeting invitations are sent to all attendees.
		/// </summary>
		// Token: 0x04000FE6 RID: 4070
		SendOnlyToAll,
		/// <summary>
		/// Meeting invitations are sent to all attendees and a copy of the invitation message is saved.
		/// </summary>
		// Token: 0x04000FE7 RID: 4071
		SendToAllAndSaveCopy
	}
}
