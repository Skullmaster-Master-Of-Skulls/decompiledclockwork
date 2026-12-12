using System;

namespace MailBee.Outlook
{
	/// <summary>
	/// Defines types of PST objects.
	/// </summary>
	// Token: 0x020005B6 RID: 1462
	public enum PstItemType
	{
		/// <summary>
		/// The PST object is Message.
		/// </summary>
		// Token: 0x04002041 RID: 8257
		Message,
		/// <summary>
		/// The PST object is Contact information.
		/// </summary>
		// Token: 0x04002042 RID: 8258
		Contact,
		/// <summary>
		/// The PST object is RSS stream.
		/// </summary>
		// Token: 0x04002043 RID: 8259
		Rss,
		/// <summary>
		/// The PST object is Task.
		/// </summary>
		// Token: 0x04002044 RID: 8260
		Task,
		/// <summary>
		/// The PST object is Appointment.
		/// </summary>
		// Token: 0x04002045 RID: 8261
		Appointment,
		/// <summary>
		/// The PST object is Activity.
		/// </summary>
		// Token: 0x04002046 RID: 8262
		Activity,
		/// <summary>
		/// The PST object is of other type (not listed above).
		/// </summary>
		// Token: 0x04002047 RID: 8263
		Other,
		/// <summary>
		/// This PST object is Distribution List.
		/// </summary>
		// Token: 0x04002048 RID: 8264
		DistList
	}
}
