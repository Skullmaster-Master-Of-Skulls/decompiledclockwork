using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the results of an action performed on a calendar item or meeting message,
	/// such as accepting, tentatively accepting or declining a meeting request.
	/// </summary>
	// Token: 0x0200028A RID: 650
	public sealed class CalendarActionResults
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CalendarActionResults" /> class.
		/// </summary>
		/// <param name="items">Collection of items that were created or modified as a result of a calendar action.</param>
		// Token: 0x06001702 RID: 5890 RVA: 0x0003ED72 File Offset: 0x0003DD72
		internal CalendarActionResults(IEnumerable<Item> items)
		{
			this.appointment = EwsUtilities.FindFirstItemOfType<Appointment>(items);
			this.meetingRequest = EwsUtilities.FindFirstItemOfType<MeetingRequest>(items);
			this.meetingResponse = EwsUtilities.FindFirstItemOfType<MeetingResponse>(items);
			this.meetingCancellation = EwsUtilities.FindFirstItemOfType<MeetingCancellation>(items);
		}

		/// <summary>
		/// Gets the meeting that was accepted, tentatively accepted or declined.
		/// </summary>
		/// <remarks>
		/// When a meeting is accepted or tentatively accepted via an Appointment object,
		/// EWS recreates the meeting, and Appointment represents that new version.
		/// When a meeting is accepted or tentatively accepted via a MeetingRequest object,
		/// EWS creates an associated meeting in the attendee's calendar and Appointment
		/// represents that meeting.
		/// When declining a meeting via an Appointment object, EWS moves the appointment to
		/// the attendee's Deleted Items folder and Appointment represents that moved copy.
		/// When declining a meeting via a MeetingRequest object, EWS creates an associated
		/// meeting in the attendee's Deleted Items folder, and Appointment represents that
		/// meeting.
		/// When a meeting is declined via either an Appointment or a MeetingRequest object
		/// from the Deleted Items folder, Appointment is null.
		/// </remarks>
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x0003EDAA File Offset: 0x0003DDAA
		public Appointment Appointment
		{
			get
			{
				return this.appointment;
			}
		}

		/// <summary>
		/// Gets the meeting request that was moved to the Deleted Items folder as a result
		/// of an attendee accepting, tentatively accepting or declining a meeting request.
		/// If the meeting request is accepted, tentatively accepted or declined from the
		/// Deleted Items folder, it is permanently deleted and MeetingRequest is null.
		/// </summary>
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x0003EDB2 File Offset: 0x0003DDB2
		public MeetingRequest MeetingRequest
		{
			get
			{
				return this.meetingRequest;
			}
		}

		/// <summary>
		/// Gets the copy of the response that is sent to the organizer of a meeting when
		/// the meeting is accepted, tentatively accepted or declined by an attendee.
		/// MeetingResponse is null if the attendee chose not to send a response.
		/// </summary>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x0003EDBA File Offset: 0x0003DDBA
		public MeetingResponse MeetingResponse
		{
			get
			{
				return this.meetingResponse;
			}
		}

		/// <summary>
		/// Gets the copy of the meeting cancellation message sent by the organizer to the
		/// attendees of a meeting when the meeting is cancelled.
		/// </summary>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x0003EDC2 File Offset: 0x0003DDC2
		public MeetingCancellation MeetingCancellation
		{
			get
			{
				return this.meetingCancellation;
			}
		}

		// Token: 0x04001339 RID: 4921
		private Appointment appointment;

		// Token: 0x0400133A RID: 4922
		private MeetingRequest meetingRequest;

		// Token: 0x0400133B RID: 4923
		private MeetingResponse meetingResponse;

		// Token: 0x0400133C RID: 4924
		private MeetingCancellation meetingCancellation;
	}
}
