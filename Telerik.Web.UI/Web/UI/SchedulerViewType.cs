using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the view mode of a RadScheduler control.
	/// </summary>
	// Token: 0x020011C2 RID: 4546
	public enum SchedulerViewType
	{
		/// <summary>
		/// A view that spans a single day. All day-events are displayed in a separate row on
		/// top.
		/// </summary>
		// Token: 0x0400315C RID: 12636
		DayView,
		/// <summary>
		/// A view that spans seven days. Each day is displayed as in DayView mode and the
		/// current date is highlighted.
		/// </summary>
		// Token: 0x0400315D RID: 12637
		WeekView,
		/// <summary>
		/// A view that spans a whole month. The current date is highlighted.
		/// </summary>
		// Token: 0x0400315E RID: 12638
		MonthView,
		/// <summary>
		/// The Timeline view spans an arbitrary time period. It is divided in slots with
		/// user selectable duration.
		/// </summary>
		// Token: 0x0400315F RID: 12639
		TimelineView = 4,
		/// <summary>
		/// Similar to WeekView, but shows a fixed number of days and does not observe week boundaries.
		/// </summary>
		// Token: 0x04003160 RID: 12640
		MultiDayView,
		/// <summary>
		/// A view that shows all the appointments for a particular time period as a list.
		/// </summary>
		// Token: 0x04003161 RID: 12641
		AgendaView,
		/// <summary>
		/// A view that spans a whole year.
		/// </summary>
		// Token: 0x04003162 RID: 12642
		YearView
	}
}
