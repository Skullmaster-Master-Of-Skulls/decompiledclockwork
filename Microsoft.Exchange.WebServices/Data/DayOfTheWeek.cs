using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Specifies the day of the week.
	/// </summary>
	/// <remarks>
	/// For the standard days of the week (Sunday, Monday...) the DayOfTheWeek enum value is the same as the System.DayOfWeek 
	/// enum type. These values can be safely cast between the two enum types. The special days of the week (Day, Weekday and
	/// WeekendDay) are used for monthly and yearly recurrences and cannot be cast to System.DayOfWeek values.
	/// </remarks>
	// Token: 0x020001FB RID: 507
	public enum DayOfTheWeek
	{
		/// <summary>
		/// Sunday
		/// </summary>
		// Token: 0x04000DA1 RID: 3489
		Sunday,
		/// <summary>
		/// Monday
		/// </summary>
		// Token: 0x04000DA2 RID: 3490
		Monday,
		/// <summary>
		/// Tuesday
		/// </summary>
		// Token: 0x04000DA3 RID: 3491
		Tuesday,
		/// <summary>
		/// Wednesday
		/// </summary>
		// Token: 0x04000DA4 RID: 3492
		Wednesday,
		/// <summary>
		/// Thursday
		/// </summary>
		// Token: 0x04000DA5 RID: 3493
		Thursday,
		/// <summary>
		/// Friday
		/// </summary>
		// Token: 0x04000DA6 RID: 3494
		Friday,
		/// <summary>
		/// Saturday
		/// </summary>
		// Token: 0x04000DA7 RID: 3495
		Saturday,
		/// <summary>
		/// Any day of the week
		/// </summary>
		// Token: 0x04000DA8 RID: 3496
		Day,
		/// <summary>
		/// Any day of the usual business week (Monday-Friday)
		/// </summary>
		// Token: 0x04000DA9 RID: 3497
		Weekday,
		/// <summary>
		/// Any weekend day (Saturday or Sunday)
		/// </summary>
		// Token: 0x04000DAA RID: 3498
		WeekendDay
	}
}
