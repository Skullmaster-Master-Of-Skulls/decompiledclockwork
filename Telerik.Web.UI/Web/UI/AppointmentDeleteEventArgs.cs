using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadScheduler.AppointmentDelete" /> event of the <see cref="T:Telerik.Web.UI.RadScheduler" /> control.
	/// </summary>
	// Token: 0x02000F92 RID: 3986
	public class AppointmentDeleteEventArgs : SchedulerCancelEventArgs
	{
		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> object
		/// that will be passed to the providers' Delete method.
		/// </summary>
		/// <value>
		/// The <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> object
		/// that will be passed to the providers' Delete method.
		/// </value>
		/// <remarks>
		/// You can replace this object with your own implementation of
		/// <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> in order
		/// to pass additional information to the provider.
		/// </remarks>
		// Token: 0x1700303D RID: 12349
		// (get) Token: 0x06009884 RID: 39044 RVA: 0x00221590 File Offset: 0x0021F790
		// (set) Token: 0x06009885 RID: 39045 RVA: 0x00221598 File Offset: 0x0021F798
		public ISchedulerInfo SchedulerInfo { get; set; }

		// Token: 0x06009886 RID: 39046 RVA: 0x002215A1 File Offset: 0x0021F7A1
		public AppointmentDeleteEventArgs(Appointment appointment, ISchedulerInfo schedulerInfo)
			: base(appointment)
		{
			this.SchedulerInfo = schedulerInfo;
		}
	}
}
