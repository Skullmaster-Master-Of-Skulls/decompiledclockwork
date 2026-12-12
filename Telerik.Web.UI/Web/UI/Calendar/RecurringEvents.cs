using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// Summary description for RecurringEvents.
	/// DayInMonth - Only the day part of the date is taken into account. That gives the ability to serve events repeated every month on the same day.
	/// DayAndMonth - The month and the day part of the date is taken into account. That gives the ability to serve events repeated in a specific month on the same day.
	/// Today - gives the ability to control the visual appearance of today's date.
	/// None - Default value, means that the day in question is a single point event, no recurrences.
	/// </summary>
	// Token: 0x02000FF4 RID: 4084
	public enum RecurringEvents
	{
		/// <summary>
		/// Only the day part of the date is taken into account. That gives the ability to serve events repeated every month on the same day.
		/// </summary>
		/// <value>1</value>
		// Token: 0x04002CB5 RID: 11445
		DayInMonth = 1,
		/// <summary>
		/// The month and the day part of the date are taken into account. That gives the ability to serve events repeated in a specific month on the same day.
		/// </summary>
		/// <value>2</value>
		// Token: 0x04002CB6 RID: 11446
		DayAndMonth,
		/// <summary>
		/// The week day is taken into account. That gives the ability to serve events repeated in a specific day of the week.
		/// </summary>
		/// <value>4</value>
		// Token: 0x04002CB7 RID: 11447
		Week = 4,
		/// <summary>
		/// The week day and the month are taken into account. That gives the ability to serve events repeated in a specific week day in a specific month.
		/// </summary>
		/// <value>8</value>
		// Token: 0x04002CB8 RID: 11448
		WeekAndMonth = 8,
		/// <summary>
		///  Gives the ability to control the visual appearance of today's date.
		/// </summary>
		/// <value>16</value>
		// Token: 0x04002CB9 RID: 11449
		Today = 16,
		/// <summary>
		/// The week number, the weekday (Mon, Tue, etc.) and the month are taken into account. That gives the ability to serve public holiday events
		/// repeated each year (e.g. Martin Luther King Jr. Day is observed on the third Monday of January each year 
		/// so you would specify as a date Jan 21st, 2008 (or Jan 19th, 2009 -- it would have the same effect).
		/// </summary>
		/// <value>32</value>
		// Token: 0x04002CBA RID: 11450
		WeekDayWeekNumberAndMonth = 32,
		/// <summary>
		/// Default value, means that the day in question is a single point event, no recurrence.
		/// </summary>
		/// <value>64</value>
		// Token: 0x04002CBB RID: 11451
		None = 64
	}
}
