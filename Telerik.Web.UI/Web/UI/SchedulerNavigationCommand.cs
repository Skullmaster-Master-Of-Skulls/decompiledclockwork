using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the type of navigation commands that are supported by RadScheduler.
	/// </summary>
	/// <see cref="E:Telerik.Web.UI.RadScheduler.NavigationCommand" />
	/// <see cref="E:Telerik.Web.UI.RadScheduler.NavigationComplete" />
	// Token: 0x020012D5 RID: 4821
	public enum SchedulerNavigationCommand
	{
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Day View as a result of user interaction.
		/// </summary>
		// Token: 0x0400351B RID: 13595
		SwitchToDayView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Week View as a result of user interaction.
		/// </summary>
		// Token: 0x0400351C RID: 13596
		SwitchToWeekView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Month View as a result of user interaction.
		/// </summary>
		// Token: 0x0400351D RID: 13597
		SwitchToMonthView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Timeline View as a result of user interaction.
		/// </summary>
		// Token: 0x0400351E RID: 13598
		SwitchToTimelineView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Multi-day View as a result of user interaction.
		/// </summary>
		// Token: 0x0400351F RID: 13599
		SwitchToMultiDayView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Agenda View as a result of user interaction.
		/// </summary>
		// Token: 0x04003520 RID: 13600
		SwitchToAgendaView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to Year View as a result of user interaction.
		/// </summary>
		// Token: 0x04003521 RID: 13601
		SwitchToYearView,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to the next time period as a result of user interaction.
		/// </summary>
		// Token: 0x04003522 RID: 13602
		NavigateToNextPeriod,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to the previous time period as a result of user interaction.
		/// </summary>
		// Token: 0x04003523 RID: 13603
		NavigateToPreviousPeriod,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to a given date.
		/// </summary>
		/// <remarks>
		/// This command occurs when:
		/// <list type="bullet">
		/// 	<item>The "today" link in the header is clicked.</item>
		/// 	<item>A day header is clicked in Month View.</item>
		/// </list>
		/// </remarks>
		// Token: 0x04003524 RID: 13604
		SwitchToSelectedDay,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to a given month.
		/// </summary>
		/// <remarks>
		/// This command occurs when:
		/// <list type="bullet">
		/// 	<item>A month header is clicked in Year View.</item>
		/// </list>
		/// </remarks>
		// Token: 0x04003525 RID: 13605
		SwitchToSelectedMonth,
		/// <summary>
		/// Indicates that RadScheduler is about to switch from/to 24-hour view as a result of user interaction.
		/// </summary>
		/// <remarks>
		/// Only applicable in Day and Week views.
		/// The current mode can be determined by inspecting the 
		/// <see cref="P:Telerik.Web.UI.RadScheduler.ShowFullTime">ShowFullTime</see> property.
		/// </remarks>
		// Token: 0x04003526 RID: 13606
		SwitchFullTime,
		/// <summary>
		/// Indicates that RadScheduler is about to adjust its visible range, so the next appointment segment
		/// becomes visible.
		/// </summary>
		/// <remarks>
		/// This command is a result of the user clicking the bottom arrow of an appointment.
		/// Depending on the current view RadScheduler will either switch to the next
		/// time period or to 24-hour view.
		/// </remarks>
		// Token: 0x04003527 RID: 13607
		DisplayNextAppointmentSegment,
		/// <summary>
		/// Indicates that RadScheduler is about to adjust its visible range, so the previous appointment segment
		/// becomes visible.
		/// </summary>
		/// <remarks>
		/// This command is a result of the user clicking the top arrow of an appointment.
		/// Depending on the current view RadScheduler will either switch to the previous
		/// time period or to 24-hour view.
		/// </remarks>
		// Token: 0x04003528 RID: 13608
		DisplayPreviousAppointmentSegment,
		/// <summary>
		/// Indicates that RadScheduler is about to switch to a different date that the
		/// user has selected from the integrated date picker.
		/// </summary>
		// Token: 0x04003529 RID: 13609
		NavigateToSelectedDate
	}
}
