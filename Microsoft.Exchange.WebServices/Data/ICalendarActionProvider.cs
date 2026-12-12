using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Interface defintion of a group of methods that are common to items that return CalendarActionResults
	/// </summary>
	// Token: 0x02000195 RID: 405
	internal interface ICalendarActionProvider
	{
		/// <summary>
		/// Implements the Accept method.
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>A CalendarActionResults object containing the various items that were created or modified as a result of this operation.</returns>
		// Token: 0x06001251 RID: 4689
		CalendarActionResults Accept(bool sendResponse);

		/// <summary>
		/// Implements the AcceptTentatively method.
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>A CalendarActionResults object containing the various items that were created or modified as a result of this operation.</returns>
		// Token: 0x06001252 RID: 4690
		CalendarActionResults AcceptTentatively(bool sendResponse);

		/// <summary>
		/// Implements the Decline method.
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>A CalendarActionResults object containing the various items that were created or modified as a result of this operation.</returns>
		// Token: 0x06001253 RID: 4691
		CalendarActionResults Decline(bool sendResponse);

		/// <summary>
		/// Implements the CreateAcceptMessage method.
		/// </summary>
		/// <param name="tentative">Indicates whether the new AcceptMeetingInvitationMessage should represent a Tentative accept response (as opposed to an Accept response).</param>
		/// <returns>A new AcceptMeetingInvitationMessage.</returns>
		// Token: 0x06001254 RID: 4692
		AcceptMeetingInvitationMessage CreateAcceptMessage(bool tentative);

		/// <summary>
		/// Implements the DeclineMeetingInvitationMessage method.
		/// </summary>
		/// <returns>A new DeclineMeetingInvitationMessage.</returns>
		// Token: 0x06001255 RID: 4693
		DeclineMeetingInvitationMessage CreateDeclineMessage();
	}
}
