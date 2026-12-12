using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of a meeting attendee.
	/// </summary>
	// Token: 0x0200021E RID: 542
	public enum MeetingAttendeeType
	{
		/// <summary>
		/// The attendee is the organizer of the meeting.
		/// </summary>
		// Token: 0x04000ECE RID: 3790
		Organizer,
		/// <summary>
		/// The attendee is required.
		/// </summary>
		// Token: 0x04000ECF RID: 3791
		Required,
		/// <summary>
		/// The attendee is optional.
		/// </summary>
		// Token: 0x04000ED0 RID: 3792
		Optional,
		/// <summary>
		/// The attendee is a room.
		/// </summary>
		// Token: 0x04000ED1 RID: 3793
		Room,
		/// <summary>
		/// The attendee is a resource.
		/// </summary>
		// Token: 0x04000ED2 RID: 3794
		Resource
	}
}
