using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the types of response given to a meeting request.
	/// </summary>
	// Token: 0x02000232 RID: 562
	public enum MeetingResponseType
	{
		/// <summary>
		/// The response type is inknown.
		/// </summary>
		// Token: 0x04000F51 RID: 3921
		Unknown,
		/// <summary>
		/// There was no response. The authenticated is the organizer of the meeting.
		/// </summary>
		// Token: 0x04000F52 RID: 3922
		Organizer,
		/// <summary>
		/// The meeting was tentatively accepted.
		/// </summary>
		// Token: 0x04000F53 RID: 3923
		Tentative,
		/// <summary>
		/// The meeting was accepted.
		/// </summary>
		// Token: 0x04000F54 RID: 3924
		Accept,
		/// <summary>
		/// The meeting was declined.
		/// </summary>
		// Token: 0x04000F55 RID: 3925
		Decline,
		/// <summary>
		/// No response was received for the meeting.
		/// </summary>
		// Token: 0x04000F56 RID: 3926
		NoResponseReceived
	}
}
