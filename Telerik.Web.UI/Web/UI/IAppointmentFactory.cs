using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Supports creating new Appointment instances.
	/// </summary>
	// Token: 0x020007ED RID: 2029
	public interface IAppointmentFactory
	{
		/// <summary>
		/// Creates a new Appointment instance.
		/// </summary>
		/// <returns>
		/// A new Appointment instance.
		/// </returns>
		// Token: 0x06004668 RID: 18024
		Appointment CreateAppointment();
	}
}
