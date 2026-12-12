using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of an appointment.
	/// </summary>
	// Token: 0x020001E3 RID: 483
	public enum AppointmentType
	{
		/// <summary>
		/// The appointment is non-recurring.
		/// </summary>
		// Token: 0x04000D27 RID: 3367
		Single,
		/// <summary>
		/// The appointment is an occurrence of a recurring appointment.
		/// </summary>
		// Token: 0x04000D28 RID: 3368
		Occurrence,
		/// <summary>
		/// The appointment is an exception of a recurring appointment.
		/// </summary>
		// Token: 0x04000D29 RID: 3369
		Exception,
		/// <summary>
		/// The appointment is the recurring master of a series.
		/// </summary>
		// Token: 0x04000D2A RID: 3370
		RecurringMaster
	}
}
