using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadScheduler.AppointmentInsert" /> event of the <see cref="T:Telerik.Web.UI.RadScheduler" /> control.
	/// </summary>
	// Token: 0x02000F91 RID: 3985
	public class AppointmentInsertEventArgs : SchedulerCancelEventArgs
	{
		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> object
		/// that will be passed to the providers' Insert method.
		/// </summary>
		/// <value>
		/// The <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> object
		/// that will be passed to the providers' Insert method.
		/// </value>
		/// <remarks>
		/// You can replace this object with your own implementation of
		/// <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> in order
		/// to pass additional information to the provider.
		/// </remarks>
		// Token: 0x1700303C RID: 12348
		// (get) Token: 0x06009881 RID: 39041 RVA: 0x0022156F File Offset: 0x0021F76F
		// (set) Token: 0x06009882 RID: 39042 RVA: 0x00221577 File Offset: 0x0021F777
		public ISchedulerInfo SchedulerInfo { get; set; }

		// Token: 0x06009883 RID: 39043 RVA: 0x00221580 File Offset: 0x0021F780
		public AppointmentInsertEventArgs(Appointment appointment, ISchedulerInfo schedulerInfo)
			: base(appointment)
		{
			this.SchedulerInfo = schedulerInfo;
		}
	}
}
