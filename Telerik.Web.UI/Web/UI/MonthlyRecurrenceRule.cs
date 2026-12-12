using System;
using System.Runtime.Serialization;
using Telerik.Web.UI.Scheduling;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Occurrences of this rule repeat on a monthly basis.
	/// </summary>
	/// <example>
	/// 	<code lang="CS">
	/// using System;
	/// using Telerik.Web.UI;
	///
	/// namespace RecurrenceExamples
	/// {
	///     class MonthlyRecurrenceRuleExample1
	///     {
	///         static void Main()
	///         {
	///             // Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
	///             Appointment recurringAppointment = new Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"),
	///                 Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment");
	///
	///             // Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
	///             RecurrenceRange range = new RecurrenceRange();
	///             range.Start = recurringAppointment.Start;
	///             range.EventDuration = recurringAppointment.End - recurringAppointment.Start;
	///             range.MaxOccurrences = 5;
	///
	///             // Creates a recurrence rule to repeat the appointment on the 5th day of every month.
	///             MonthlyRecurrenceRule rrule = new MonthlyRecurrenceRule(5, 1, range);
	///
	///             Console.WriteLine("Appointment occurrs at the following times: ");
	///             int ix = 0;
	///             foreach (DateTime occurrence in rrule.Occurrences)
	///             {
	///                 ix = ix + 1;
	///                 Console.WriteLine("{0,2}: {1}", ix, occurrence.ToLocalTime());
	///             }
	///         }
	///     }
	/// }
	///
	/// /*
	/// This example produces the following results:
	///
	/// Appointment occurrs at the following times:
	///  1: 6/5/2007 3:30:00 PM
	///  2: 7/5/2007 3:30:00 PM
	///  3: 8/5/2007 3:30:00 PM
	///  4: 9/5/2007 3:30:00 PM
	///  5: 10/5/2007 3:30:00 PM
	/// */
	///     </code>
	/// 	<code lang="VB">
	/// Imports System
	/// Imports Telerik.Web.UI
	///
	/// Namespace RecurrenceExamples
	///     Class MonthlyRecurrenceRuleExample1
	///         Shared Sub Main()
	///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
	///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
	///
	///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
	///             Dim range As New RecurrenceRange()
	///             range.Start = recurringAppointment.Start
	///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
	///             range.MaxOccurrences = 5
	///
	///             ' Creates a recurrence rule to repeat the appointment on the 5th day of every month.
	///             Dim rrule As New MonthlyRecurrenceRule(5, 1, range)
	///
	///             Console.WriteLine("Appointment occurrs at the following times: ")
	///             Dim ix As Integer = 0
	///             For Each occurrence As DateTime In rrule.Occurrences
	///                 ix = ix + 1
	///                 Console.WriteLine("{0,2}: {1}", ix, occurrence.ToLocalTime())
	///             Next
	///         End Sub
	///     End Class
	/// End Namespace
	///
	/// '
	/// 'This example produces the following results:
	/// '
	/// 'Appointment occurrs at the following times:
	/// ' 1: 6/5/2007 3:30:00 PM
	/// ' 2: 7/5/2007 3:30:00 PM
	/// ' 3: 8/5/2007 3:30:00 PM
	/// ' 4: 9/5/2007 3:30:00 PM
	/// ' 5: 10/5/2007 3:30:00 PM
	/// '
	///     </code>
	/// </example>
	// Token: 0x020012E6 RID: 4838
	[Serializable]
	public class MonthlyRecurrenceRule : RecurrenceRule
	{
		// Token: 0x0600CB29 RID: 52009 RVA: 0x002D6DCB File Offset: 0x002D4FCB
		private MonthlyRecurrenceRule(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.MonthlyRecurrenceRule" /> class.
		/// </summary>
		/// <example>
		/// 	<code lang="CS">
		/// using System;
		/// using Telerik.Web.UI;
		///
		/// namespace RecurrenceExamples
		/// {
		///     class MonthlyRecurrenceRuleExample1
		///     {
		///         static void Main()
		///         {
		///             // Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
		///             Appointment recurringAppointment = new Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"),
		///                 Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment");
		///
		///             // Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
		///             RecurrenceRange range = new RecurrenceRange();
		///             range.Start = recurringAppointment.Start;
		///             range.EventDuration = recurringAppointment.End - recurringAppointment.Start;
		///             range.MaxOccurrences = 5;
		///
		///             // Creates a recurrence rule to repeat the appointment on the 5th day of every month.
		///             MonthlyRecurrenceRule rrule = new MonthlyRecurrenceRule(5, 1, range);
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ");
		///             int ix = 0;
		///             foreach (DateTime occurrence in rrule.Occurrences)
		///             {
		///                 ix = ix + 1;
		///                 Console.WriteLine("{0,2}: {1}", ix, occurrence.ToLocalTime());
		///             }
		///         }
		///     }
		/// }
		///
		/// /*
		/// This example produces the following results:
		///
		/// Appointment occurrs at the following times:
		///  1: 6/5/2007 3:30:00 PM
		///  2: 7/5/2007 3:30:00 PM
		///  3: 8/5/2007 3:30:00 PM
		///  4: 9/5/2007 3:30:00 PM
		///  5: 10/5/2007 3:30:00 PM
		/// */
		///     </code>
		/// 	<code lang="VB">
		/// Imports System
		/// Imports Telerik.Web.UI
		///
		/// Namespace RecurrenceExamples
		///     Class MonthlyRecurrenceRuleExample1
		///         Shared Sub Main()
		///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
		///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
		///
		///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
		///             Dim range As New RecurrenceRange()
		///             range.Start = recurringAppointment.Start
		///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
		///             range.MaxOccurrences = 5
		///
		///             ' Creates a recurrence rule to repeat the appointment on the 5th day of every month.
		///             Dim rrule As New MonthlyRecurrenceRule(5, 1, range)
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ")
		///             Dim ix As Integer = 0
		///             For Each occurrence As DateTime In rrule.Occurrences
		///                 ix = ix + 1
		///                 Console.WriteLine("{0,2}: {1}", ix, occurrence.ToLocalTime())
		///             Next
		///         End Sub
		///     End Class
		/// End Namespace
		///
		/// '
		/// 'This example produces the following results:
		/// '
		/// 'Appointment occurrs at the following times:
		/// ' 1: 6/5/2007 3:30:00 PM
		/// ' 2: 7/5/2007 3:30:00 PM
		/// ' 3: 8/5/2007 3:30:00 PM
		/// ' 4: 9/5/2007 3:30:00 PM
		/// ' 5: 10/5/2007 3:30:00 PM
		/// '
		///     </code>
		/// </example>
		/// <param name="dayOfMonth">The day of month on which the event recurs.</param>
		/// <param name="interval">The interval (in months) between the occurrences.</param>
		/// <param name="range">The <see cref="T:Telerik.Web.UI.RecurrenceRange" /> instance that specifies the range of this rule.</param>
		// Token: 0x0600CB2A RID: 52010 RVA: 0x002D6DD5 File Offset: 0x002D4FD5
		public MonthlyRecurrenceRule(int dayOfMonth, int interval, RecurrenceRange range)
			: this(dayOfMonth, interval, 0, RecurrenceDay.None, range)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.MonthlyRecurrenceRule" /> class.
		/// </summary>
		/// <example>
		/// 	<code lang="CS">
		/// using System;
		/// using Telerik.Web.UI;
		///
		/// namespace RecurrenceExamples
		/// {
		///     class MonthlyRecurrenceRuleExample2
		///     {
		///         static void Main()
		///         {
		///             // Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
		///             Appointment recurringAppointment = new Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"),
		///                 Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment");
		///
		///             // Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
		///             RecurrenceRange range = new RecurrenceRange();
		///             range.Start = recurringAppointment.Start;
		///             range.EventDuration = recurringAppointment.End - recurringAppointment.Start;
		///             range.MaxOccurrences = 5;
		///
		///             // Creates a recurrence rule to repeat the appointment on the last monday of every two months.
		///             MonthlyRecurrenceRule rrule = new MonthlyRecurrenceRule(-1, RecurrenceDay.Monday, 2, range);
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ");
		///             int ix = 0;
		///             foreach (DateTime occurrence in rrule.Occurrences)
		///             {
		///                 ix = ix + 1;
		///                 Console.WriteLine("{0,2}: {1}", ix, occurrence.ToLocalTime());
		///             }
		///         }
		///     }
		/// }
		///
		/// /*
		/// This example produces the following results:
		///
		/// Appointment occurrs at the following times:
		///  1: 6/25/2007 3:30:00 PM
		///  2: 8/27/2007 3:30:00 PM
		///  3: 10/29/2007 2:30:00 PM
		///  4: 12/31/2007 2:30:00 PM
		///  5: 2/25/2008 2:30:00 PM
		/// */
		///     </code>
		/// 	<code lang="VB">
		/// Imports System
		/// Imports Telerik.Web.UI
		///
		/// Namespace RecurrenceExamples
		///     Class MonthlyRecurrenceRuleExample2
		///         Shared Sub Main()
		///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
		///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
		///
		///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
		///             Dim range As New RecurrenceRange()
		///             range.Start = recurringAppointment.Start
		///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
		///             range.MaxOccurrences = 5
		///
		///             ' Creates a recurrence rule to repeat the appointment on the last monday of every two months.
		///             Dim rrule As New MonthlyRecurrenceRule(-1, RecurrenceDay.Monday, 2, range)
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ")
		///             Dim ix As Integer = 0
		///             For Each occurrence As DateTime In rrule.Occurrences
		///                 ix = ix + 1
		///                 Console.WriteLine("{0,2}: {1}", ix, occurrence.ToLocalTime())
		///             Next
		///         End Sub
		///     End Class
		/// End Namespace
		///
		/// '
		/// 'This example produces the following results:
		/// '
		/// 'Appointment occurrs at the following times:
		/// ' 1: 6/25/2007 3:30:00 PM
		/// ' 2: 8/27/2007 3:30:00 PM
		/// ' 3: 10/29/2007 2:30:00 PM
		/// ' 4: 12/31/2007 2:30:00 PM
		/// ' 5: 2/25/2008 2:30:00 PM
		/// '
		///     </code>
		/// </example>
		/// <param name="dayOrdinal">The day ordinal modifier. See <see cref="P:Telerik.Web.UI.RecurrencePattern.DayOrdinal" /> for additional information.</param>
		/// <param name="daysOfWeekMask">A bit mask that specifies the week days on which the event recurs.</param>
		/// <param name="interval">The interval (in months) between the occurrences.</param>
		/// <param name="range">The <see cref="T:Telerik.Web.UI.RecurrenceRange" /> instance that specifies the range of this rule.</param>
		// Token: 0x0600CB2B RID: 52011 RVA: 0x002D6DE2 File Offset: 0x002D4FE2
		public MonthlyRecurrenceRule(int dayOrdinal, RecurrenceDay daysOfWeekMask, int interval, RecurrenceRange range)
			: this(0, interval, dayOrdinal, daysOfWeekMask, range)
		{
		}

		// Token: 0x0600CB2C RID: 52012 RVA: 0x002D6DF0 File Offset: 0x002D4FF0
		private MonthlyRecurrenceRule(int dayOfMonth, int interval, int dayOrdinal, RecurrenceDay daysOfWeekMask, RecurrenceRange range)
		{
			this.rulePattern.Frequency = RecurrenceFrequency.Monthly;
			this.rulePattern.Interval = interval;
			this.rulePattern.DaysOfWeekMask = daysOfWeekMask;
			this.rulePattern.DayOfMonth = dayOfMonth;
			this.rulePattern.DayOrdinal = dayOrdinal;
			this.rulePattern.Month = RecurrenceMonth.None;
			this.ruleRange = range;
		}

		/// <summary>
		/// Gets the day of month on which the event recurs.
		/// </summary>
		/// <value>The day of month on which the event recurs.</value>
		// Token: 0x1700418F RID: 16783
		// (get) Token: 0x0600CB2D RID: 52013 RVA: 0x002D6E54 File Offset: 0x002D5054
		public int DayOfMonth
		{
			get
			{
				return this.rulePattern.DayOfMonth;
			}
		}

		/// <summary>
		/// Gets the day ordinal modifier. See <see cref="P:Telerik.Web.UI.RecurrencePattern.DayOrdinal" /> for additional information.
		/// </summary>
		/// <seealso cref="P:Telerik.Web.UI.RecurrencePattern.DayOrdinal" />
		/// <value>The day ordinal modifier.</value>
		// Token: 0x17004190 RID: 16784
		// (get) Token: 0x0600CB2E RID: 52014 RVA: 0x002D6E61 File Offset: 0x002D5061
		public int DayOrdinal
		{
			get
			{
				return this.rulePattern.DayOrdinal;
			}
		}

		/// <summary>
		/// Gets the month in which the event recurs.
		/// </summary>
		/// <value>The month in which the event recurs.</value>
		// Token: 0x17004191 RID: 16785
		// (get) Token: 0x0600CB2F RID: 52015 RVA: 0x002D6E6E File Offset: 0x002D506E
		public RecurrenceMonth Month
		{
			get
			{
				return this.rulePattern.Month;
			}
		}

		/// <summary>Gets the interval (in months) between the occurrences.</summary>
		/// <value>The interval (in months) between the occurrences.</value>
		// Token: 0x17004192 RID: 16786
		// (get) Token: 0x0600CB30 RID: 52016 RVA: 0x002D6E7B File Offset: 0x002D507B
		public int Interval
		{
			get
			{
				return this.rulePattern.Interval;
			}
		}

		// Token: 0x0600CB31 RID: 52017 RVA: 0x002D6E88 File Offset: 0x002D5088
		protected override DateTime GetOccurrenceStart(int index)
		{
			return this.ruleRange.Start.AddDays((double)index);
		}

		// Token: 0x0600CB32 RID: 52018 RVA: 0x002D6EAC File Offset: 0x002D50AC
		protected override bool MatchAdvancedPattern(DateTime start)
		{
			if (this.GetMonthIndex(start) % this.rulePattern.Interval != 0)
			{
				return false;
			}
			bool flag = 0 < this.rulePattern.DayOfMonth;
			if (flag)
			{
				int day = DateHelper.GetLastDayOfMonth(start).Day;
				bool flag2 = this.rulePattern.DayOfMonth > day;
				return start.Day == (flag2 ? day : this.rulePattern.DayOfMonth);
			}
			return base.MatchDayOfWeekMask(start) && base.MatchDayOrdinal(start);
		}

		// Token: 0x0600CB33 RID: 52019 RVA: 0x002D6F34 File Offset: 0x002D5134
		private int GetMonthIndex(DateTime start)
		{
			if (start < this.ruleRange.Start)
			{
				return 0;
			}
			int num = start.Month - this.ruleRange.Start.Month;
			int num2 = start.Year - this.ruleRange.Start.Year;
			return num + num2 * 12;
		}
	}
}
