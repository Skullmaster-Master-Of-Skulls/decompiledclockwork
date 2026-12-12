using System;
using System.ComponentModel;

namespace Telerik.Web.UI.Gantt
{
	// Token: 0x02000332 RID: 818
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum GanttNavigationCommand
	{
		/// <summary>
		/// Indicates that RadGantt is about to switch to Day View as a result of user interaction.
		/// </summary>
		// Token: 0x0400072F RID: 1839
		SwitchToDayView,
		/// <summary>
		/// Indicates that RadGantt is about to switch to Week View as a result of user interaction.
		/// </summary>
		// Token: 0x04000730 RID: 1840
		SwitchToWeekView,
		/// <summary>
		/// Indicates that RadGantt is about to switch to Month View as a result of user interaction.
		/// </summary>
		// Token: 0x04000731 RID: 1841
		SwitchToMonthView,
		/// <summary>
		/// Indicates that RadGantt is about to switch to Year View as a result of user interaction.
		/// </summary>
		// Token: 0x04000732 RID: 1842
		SwitchToYearView
	}
}
