using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// Describes the <strong>RadCalendar</strong> range selection modes. None - does not allow range selection. OnKeyHold - allow
	///  range selection by pressing [Shift] key and clicking on the date. ConsecutiveClicks - allow 
	/// range selection by clicking consecutively two dates.
	/// </summary>
	// Token: 0x02000A2D RID: 2605
	public enum RangeSelectionMode
	{
		/// <summary>
		/// Does not allow range selection.
		/// </summary>
		/// <value>1</value>
		// Token: 0x0400181C RID: 6172
		None,
		/// <summary>
		/// Allow range selection by pressing [Shift] key and clicking on the date.
		/// </summary>
		/// <value>2</value>
		// Token: 0x0400181D RID: 6173
		OnKeyHold,
		/// <summary>
		/// Allow range selection by clicking consecutively two dates.
		/// </summary>
		/// <value>3</value>
		// Token: 0x0400181E RID: 6174
		ConsecutiveClicks
	}
}
