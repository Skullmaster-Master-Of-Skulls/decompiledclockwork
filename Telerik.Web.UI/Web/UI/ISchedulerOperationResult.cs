using System;
using System.Collections.Generic;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This interface defines an operation result contract that
	/// can be optionally used by the web service methods.
	/// </summary>
	/// <remarks>
	/// <para>Implementers can extend it with additional data fields to
	/// report status and to transfer additional metadata.</para>
	/// <para>See the online documentation for more details.</para>
	/// </remarks>
	/// <typeparam name="T">
	/// The type of the appointment data transfer object in use.
	/// Typically this is <see cref="T:Telerik.Web.UI.AppointmentData">AppointmentData</see>
	/// or derived class.
	/// </typeparam>
	// Token: 0x02001A06 RID: 6662
	public interface ISchedulerOperationResult<T> where T : IAppointmentData
	{
		// Token: 0x17004DCD RID: 19917
		// (get) Token: 0x060101EB RID: 66027
		// (set) Token: 0x060101EC RID: 66028
		IEnumerable<T> Appointments { get; set; }
	}
}
