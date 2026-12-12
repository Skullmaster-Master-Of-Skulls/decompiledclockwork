using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the date selection mode of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
	// Token: 0x0200038E RID: 910
	public enum CalendarSelectionMode
	{
		/// <summary>No dates can be selected on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		// Token: 0x04001EC3 RID: 7875
		None,
		/// <summary>A single date can be selected on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		// Token: 0x04001EC4 RID: 7876
		Day,
		/// <summary>A single date or entire week can be selected on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		// Token: 0x04001EC5 RID: 7877
		DayWeek,
		/// <summary>A single date, week, or entire month can be selected on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		// Token: 0x04001EC6 RID: 7878
		DayWeekMonth
	}
}
