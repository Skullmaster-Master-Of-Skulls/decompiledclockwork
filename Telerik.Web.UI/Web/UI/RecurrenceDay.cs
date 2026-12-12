using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>Specifies the days of the week. Members might be combined using bitwise
	///     operations to specify multiple days.</para>
	/// </summary>
	/// <remarks>
	///     The constants in the <see cref="T:Telerik.Web.UI.RecurrenceDay" /> enumeration might be combined
	///     with bitwise operations to represent any combination of days. It is designed to be
	///     used in conjunction with the <see cref="T:Telerik.Web.UI.RecurrencePattern" /> class to filter
	///     the days of the week for which the recurrence pattern applies.
	/// </remarks>
	/// <example>
	/// 	<para>Consider the following example that demonstrates the basic usage pattern of
	///     RecurrenceDay. The most common operators used for manipulating bit fields
	///     are:</para>
	/// 	<list type="bullet">
	/// 		<item>Bitwise OR: Turns a flag on.</item>
	/// 		<item>Bitwise XOR: Toggles a flag.</item>
	/// 		<item>Bitwise AND: Checks if a flag is turned on.</item>
	/// 		<item>Bitwise NOT: Turns a flag off.</item>
	/// 	</list>
	/// 	<code lang="CS">
	/// using System;
	/// using Telerik.Web.UI;
	///
	/// namespace RecurrenceExamples
	/// {
	///     class RecurrenceDayExample
	///     {
	///         static void Main()
	///         {
	///             // Selects Friday, Saturday and Sunday.
	///             RecurrenceDay dayMask = RecurrenceDay.Friday | RecurrenceDay.WeekendDays;
	///             PrintSelectedDays(dayMask);
	///
	///             // Selects all days, except Thursday.
	///             dayMask = RecurrenceDay.EveryDay ^ RecurrenceDay.Thursday;
	///             PrintSelectedDays(dayMask);
	///         }
	///
	///         static void PrintSelectedDays(RecurrenceDay dayMask)
	///         {
	///             Console.WriteLine("Value: {0,3} - {1}", (int) dayMask, dayMask);
	///         }
	///     }
	/// }
	///
	/// /*
	/// This example produces the following results:
	///
	/// Value: 112 - Friday, WeekendDays
	/// Value: 119 - Monday, Tuesday, Wednesday, Friday, WeekendDays
	/// */
	///     </code>
	/// 	<code lang="VB">
	/// Imports System
	/// Imports Telerik.Web.UI
	///
	/// Namespace RecurrenceExamples
	///     Class RecurrenceDayExample
	///         Shared Sub Main()
	///             ' Selects Friday, Saturday and Sunday.
	///             Dim dayMask As RecurrenceDay = RecurrenceDay.Friday Or RecurrenceDay.WeekendDays
	///             PrintSelectedDays(dayMask)
	///
	///             ' Selects all days, except Thursday.
	///             dayMask = RecurrenceDay.EveryDay Xor RecurrenceDay.Thursday
	///             PrintSelectedDays(dayMask)
	///         End Sub
	///
	///         Shared Sub PrintSelectedDays(ByVal dayMask As RecurrenceDay)
	///             Console.WriteLine("Value: {0,3} - {1}", DirectCast(dayMask, Integer), dayMask)
	///         End Sub
	///     End Class
	/// End Namespace
	///
	/// '
	/// 'This example produces the following results:
	/// '
	/// 'Value: 112 - Friday, WeekendDays
	/// 'Value: 119 - Monday, Tuesday, Wednesday, Friday, WeekendDays
	/// '
	///     </code>
	/// </example>
	// Token: 0x020012E7 RID: 4839
	[Flags]
	public enum RecurrenceDay
	{
		/// <summary>Indicates no selected day.</summary>
		// Token: 0x0400354C RID: 13644
		None = 0,
		/// <summary>Indicates Monday.</summary>
		// Token: 0x0400354D RID: 13645
		Sunday = 1,
		/// <summary>Indicates Tuesday.</summary>
		// Token: 0x0400354E RID: 13646
		Monday = 2,
		/// <summary>Indicates Wednesday.</summary>
		// Token: 0x0400354F RID: 13647
		Tuesday = 4,
		/// <summary>Indicates Thursday.</summary>
		// Token: 0x04003550 RID: 13648
		Wednesday = 8,
		/// <summary>Indicates Friday.</summary>
		// Token: 0x04003551 RID: 13649
		Thursday = 16,
		/// <summary>Indicates Saturday.</summary>
		// Token: 0x04003552 RID: 13650
		Friday = 32,
		/// <summary>Indicates Sunday.</summary>
		// Token: 0x04003553 RID: 13651
		Saturday = 64,
		/// <summary><para>Indicates the range from Sunday to Saturday inclusive.</para></summary>
		// Token: 0x04003554 RID: 13652
		EveryDay = 127,
		/// <summary>Indicates the range from Monday to Friday inclusive.</summary>
		// Token: 0x04003555 RID: 13653
		WeekDays = 62,
		/// <summary>Indicates the range from Saturday to Sunday inclusive.</summary>
		// Token: 0x04003556 RID: 13654
		WeekendDays = 65
	}
}
