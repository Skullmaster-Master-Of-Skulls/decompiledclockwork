using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the legacy free/busy status associated with an appointment.
	/// </summary>
	// Token: 0x02000216 RID: 534
	public enum LegacyFreeBusyStatus
	{
		/// <summary>
		/// The time slot associated with the appointment appears as free.
		/// </summary>
		// Token: 0x04000E88 RID: 3720
		Free,
		/// <summary>
		/// The time slot associated with the appointment appears as tentative.
		/// </summary>
		// Token: 0x04000E89 RID: 3721
		Tentative,
		/// <summary>
		/// The time slot associated with the appointment appears as busy.
		/// </summary>
		// Token: 0x04000E8A RID: 3722
		Busy,
		/// <summary>
		/// The time slot associated with the appointment appears as Out of Office.
		/// </summary>
		// Token: 0x04000E8B RID: 3723
		OOF,
		/// <summary>
		/// The time slot associated with the appointment appears as working else where.
		/// </summary>
		// Token: 0x04000E8C RID: 3724
		WorkingElsewhere,
		/// <summary>
		/// No free/busy status is associated with the appointment.
		/// </summary>
		// Token: 0x04000E8D RID: 3725
		NoData
	}
}
