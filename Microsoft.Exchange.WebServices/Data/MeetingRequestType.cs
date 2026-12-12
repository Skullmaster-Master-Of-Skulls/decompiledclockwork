using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of a meeting request.
	/// </summary>
	// Token: 0x02000220 RID: 544
	public enum MeetingRequestType
	{
		/// <summary>
		/// Undefined meeting request type.
		/// </summary>
		// Token: 0x04000ED9 RID: 3801
		None,
		/// <summary>
		/// The meeting request is an update to the original meeting.
		/// </summary>
		// Token: 0x04000EDA RID: 3802
		FullUpdate,
		/// <summary>
		/// The meeting request is an information update.
		/// </summary>
		// Token: 0x04000EDB RID: 3803
		InformationalUpdate,
		/// <summary>
		/// The meeting request is for a new meeting.
		/// </summary>
		// Token: 0x04000EDC RID: 3804
		NewMeetingRequest,
		/// <summary>
		/// The meeting request is outdated.
		/// </summary>
		// Token: 0x04000EDD RID: 3805
		Outdated,
		/// <summary>
		/// The meeting update is a silent update to an existing meeting.
		/// </summary>
		// Token: 0x04000EDE RID: 3806
		SilentUpdate,
		/// <summary>
		/// The meeting update was forwarded to a delegate, and this copy is informational.
		/// </summary>
		// Token: 0x04000EDF RID: 3807
		PrincipalWantsCopy
	}
}
