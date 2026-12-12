using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI
{
	/// <summary>Occurrences of this rule repeat on a daily basis.</summary>
	/// <example>
	/// 	<code lang="CS">
	/// using System;
	/// using Telerik.Web.UI;
	///
	/// namespace RecurrenceExamples
	/// {
	///     class DailyRecurrenceRuleExample1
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
	///             range.MaxOccurrences = 10;
	///
	///             // Creates a recurrence rule to repeat the appointment every two days.
	///             DailyRecurrenceRule rrule = new DailyRecurrenceRule(2, range);
	///
	///             Console.WriteLine("Appointment occurrs at the following times: ");
	///             int ix = 0;
	///             foreach (DateTime occurrence in rrule.Occurrences)
	///             {
	///                 ix = ix + 1;
	///                 Console.WriteLine("{0,2}: {1} ({2})", ix, occurrence.ToLocalTime(), occurrence.DayOfWeek);
	///             }
	///         }
	///     }
	/// }
	///
	/// /*
	/// This example produces the following results:
	///
	/// Appointment occurrs at the following times:
	///  1: 6/1/2007 3:30:00 PM (Friday)
	///  2: 6/3/2007 3:30:00 PM (Sunday)
	///  3: 6/5/2007 3:30:00 PM (Tuesday)
	///  4: 6/7/2007 3:30:00 PM (Thursday)
	///  5: 6/9/2007 3:30:00 PM (Saturday)
	///  6: 6/11/2007 3:30:00 PM (Monday)
	///  7: 6/13/2007 3:30:00 PM (Wednesday)
	///  8: 6/15/2007 3:30:00 PM (Friday)
	///  9: 6/17/2007 3:30:00 PM (Sunday)
	/// 10: 6/19/2007 3:30:00 PM (Tuesday)
	/// */
	///     </code>
	/// 	<code lang="VB">
	/// Imports System
	/// Imports Telerik.Web.UI
	///
	/// Namespace RecurrenceExamples
	///     Class DailyRecurrenceRuleExample1
	///         Shared Sub Main()
	///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
	///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
	///
	///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
	///             Dim range As New RecurrenceRange()
	///             range.Start = recurringAppointment.Start
	///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
	///             range.MaxOccurrences = 10
	///
	///             ' Creates a recurrence rule to repeat the appointment every two days.
	///             Dim rrule As New DailyRecurrenceRule(2, range)
	///
	///             Console.WriteLine("Appointment occurrs at the following times: ")
	///             Dim ix As Integer = 0
	///             For Each occurrence As DateTime In rrule.Occurrences
	///                 ix = ix + 1
	///                 Console.WriteLine("{0,2}: {1} ({2})", ix, occurrence.ToLocalTime(), occurrence.DayOfWeek)
	///             Next
	///         End Sub
	///     End Class
	/// End Namespace
	///
	/// '
	/// 'This example produces the following results:
	/// '
	/// 'Appointment occurrs at the following times:
	/// ' 1: 6/1/2007 3:30:00 PM (Friday)
	/// ' 2: 6/3/2007 3:30:00 PM (Sunday)
	/// ' 3: 6/5/2007 3:30:00 PM (Tuesday)
	/// ' 4: 6/7/2007 3:30:00 PM (Thursday)
	/// ' 5: 6/9/2007 3:30:00 PM (Saturday)
	/// ' 6: 6/11/2007 3:30:00 PM (Monday)
	/// ' 7: 6/13/2007 3:30:00 PM (Wednesday)
	/// ' 8: 6/15/2007 3:30:00 PM (Friday)
	/// ' 9: 6/17/2007 3:30:00 PM (Sunday)
	/// '10: 6/19/2007 3:30:00 PM (Tuesday)
	/// '
	///     </code>
	/// </example>
	// Token: 0x020012E4 RID: 4836
	[Serializable]
	public class DailyRecurrenceRule : RecurrenceRule
	{
		// Token: 0x0600CB1B RID: 51995 RVA: 0x002D6C24 File Offset: 0x002D4E24
		private DailyRecurrenceRule(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <example>
		/// 	<code lang="CS">
		/// using System;
		/// using Telerik.Web.UI;
		///
		/// namespace RecurrenceExamples
		/// {
		///     class DailyRecurrenceRuleExample1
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
		///             range.MaxOccurrences = 10;
		///
		///             // Creates a recurrence rule to repeat the appointment every two days.
		///             DailyRecurrenceRule rrule = new DailyRecurrenceRule(2, range);
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ");
		///             int ix = 0;
		///             foreach (DateTime occurrence in rrule.Occurrences)
		///             {
		///                 ix = ix + 1;
		///                 Console.WriteLine("{0,2}: {1} ({2})", ix, occurrence.ToLocalTime(), occurrence.DayOfWeek);
		///             }
		///         }
		///     }
		/// }
		///
		/// /*
		/// This example produces the following results:
		///
		/// Appointment occurrs at the following times:
		///  1: 6/1/2007 3:30:00 PM (Friday)
		///  2: 6/3/2007 3:30:00 PM (Sunday)
		///  3: 6/5/2007 3:30:00 PM (Tuesday)
		///  4: 6/7/2007 3:30:00 PM (Thursday)
		///  5: 6/9/2007 3:30:00 PM (Saturday)
		///  6: 6/11/2007 3:30:00 PM (Monday)
		///  7: 6/13/2007 3:30:00 PM (Wednesday)
		///  8: 6/15/2007 3:30:00 PM (Friday)
		///  9: 6/17/2007 3:30:00 PM (Sunday)
		/// 10: 6/19/2007 3:30:00 PM (Tuesday)
		/// */
		///     </code>
		/// 	<code lang="VB">
		/// Imports System
		/// Imports Telerik.Web.UI
		///
		/// Namespace RecurrenceExamples
		///     Class DailyRecurrenceRuleExample1
		///         Shared Sub Main()
		///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
		///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
		///
		///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
		///             Dim range As New RecurrenceRange()
		///             range.Start = recurringAppointment.Start
		///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
		///             range.MaxOccurrences = 10
		///
		///             ' Creates a recurrence rule to repeat the appointment every two days.
		///             Dim rrule As New DailyRecurrenceRule(2, range)
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ")
		///             Dim ix As Integer = 0
		///             For Each occurrence As DateTime In rrule.Occurrences
		///                 ix = ix + 1
		///                 Console.WriteLine("{0,2}: {1} ({2})", ix, occurrence.ToLocalTime(), occurrence.DayOfWeek)
		///             Next
		///         End Sub
		///     End Class
		/// End Namespace
		///
		/// '
		/// 'This example produces the following results:
		/// '
		/// 'Appointment occurrs at the following times:
		/// ' 1: 6/1/2007 3:30:00 PM (Friday)
		/// ' 2: 6/3/2007 3:30:00 PM (Sunday)
		/// ' 3: 6/5/2007 3:30:00 PM (Tuesday)
		/// ' 4: 6/7/2007 3:30:00 PM (Thursday)
		/// ' 5: 6/9/2007 3:30:00 PM (Saturday)
		/// ' 6: 6/11/2007 3:30:00 PM (Monday)
		/// ' 7: 6/13/2007 3:30:00 PM (Wednesday)
		/// ' 8: 6/15/2007 3:30:00 PM (Friday)
		/// ' 9: 6/17/2007 3:30:00 PM (Sunday)
		/// '10: 6/19/2007 3:30:00 PM (Tuesday)
		/// '
		///     </code>
		/// </example>
		/// <summary>
		///     Initializes a new instance of <see cref="T:Telerik.Web.UI.DailyRecurrenceRule" /> with the
		///     specified interval (in days) and <see cref="T:Telerik.Web.UI.RecurrenceRange" />.
		/// </summary>
		/// <param name="interval">The number of days between the occurrences.</param>
		/// <param name="range">
		/// 	The <see cref="T:Telerik.Web.UI.RecurrenceRange" /> instance that specifies the range of this
		///     recurrence rule.
		/// </param>
		// Token: 0x0600CB1C RID: 51996 RVA: 0x002D6C2E File Offset: 0x002D4E2E
		public DailyRecurrenceRule(int interval, RecurrenceRange range)
			: this(interval, RecurrenceDay.EveryDay, range)
		{
		}

		/// <example>
		/// 	<code lang="CS">
		/// using System;
		/// using Telerik.Web.UI;
		///
		/// namespace RecurrenceExamples
		/// {
		///     class DailyRecurrenceRuleExample2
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
		///             range.MaxOccurrences = 10;
		///
		///             // Creates a recurrence rule to repeat the appointment every week day.
		///             DailyRecurrenceRule rrule = new DailyRecurrenceRule(RecurrenceDay.WeekDays, range);
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ");
		///             int ix = 0;
		///             foreach (DateTime occurrence in rrule.Occurrences)
		///             {
		///                 ix = ix + 1;
		///                 Console.WriteLine("{0,2}: {1} ({2})", ix, occurrence.ToLocalTime(), occurrence.DayOfWeek);
		///             }
		///         }
		///     }
		/// }
		///
		/// /*
		/// This example produces the following results:
		///
		/// Appointment occurrs at the following times:
		///  1: 6/1/2007 3:30:00 PM (Friday)
		///  2: 6/4/2007 3:30:00 PM (Monday)
		///  3: 6/5/2007 3:30:00 PM (Tuesday)
		///  4: 6/6/2007 3:30:00 PM (Wednesday)
		///  5: 6/7/2007 3:30:00 PM (Thursday)
		///  6: 6/8/2007 3:30:00 PM (Friday)
		///  7: 6/11/2007 3:30:00 PM (Monday)
		///  8: 6/12/2007 3:30:00 PM (Tuesday)
		///  9: 6/13/2007 3:30:00 PM (Wednesday)
		/// 10: 6/14/2007 3:30:00 PM (Thursday)
		/// */
		///     </code>
		/// 	<code lang="VB">
		/// Imports System
		/// Imports Telerik.Web.UI
		///
		/// Namespace RecurrenceExamples
		///     Class DailyRecurrenceRuleExample2
		///         Shared Sub Main()
		///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM (local time) and lasts half an hour.
		///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
		///
		///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
		///             Dim range As New RecurrenceRange()
		///             range.Start = recurringAppointment.Start
		///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
		///             range.MaxOccurrences = 10
		///
		///             ' Creates a recurrence rule to repeat the appointment every week day.
		///             Dim rrule As New DailyRecurrenceRule(RecurrenceDay.WeekDays, range)
		///
		///             Console.WriteLine("Appointment occurrs at the following times: ")
		///             Dim ix As Integer = 0
		///             For Each occurrence As DateTime In rrule.Occurrences
		///                 ix = ix + 1
		///                 Console.WriteLine("{0,2}: {1} ({2})", ix, occurrence.ToLocalTime(), occurrence.DayOfWeek)
		///             Next
		///         End Sub
		///     End Class
		/// End Namespace
		///
		/// '
		/// 'This example produces the following results:
		/// '
		/// 'Appointment occurrs at the following times:
		/// ' 1: 6/1/2007 3:30:00 PM (Friday)
		/// ' 2: 6/4/2007 3:30:00 PM (Monday)
		/// ' 3: 6/5/2007 3:30:00 PM (Tuesday)
		/// ' 4: 6/6/2007 3:30:00 PM (Wednesday)
		/// ' 5: 6/7/2007 3:30:00 PM (Thursday)
		/// ' 6: 6/8/2007 3:30:00 PM (Friday)
		/// ' 7: 6/11/2007 3:30:00 PM (Monday)
		/// ' 8: 6/12/2007 3:30:00 PM (Tuesday)
		/// ' 9: 6/13/2007 3:30:00 PM (Wednesday)
		/// '10: 6/14/2007 3:30:00 PM (Thursday)
		/// '
		///     </code>
		/// </example>
		/// <summary>
		///     Initializes a new instance of <see cref="T:Telerik.Web.UI.DailyRecurrenceRule" /> with the
		///     specified days of week bit mask and <see cref="T:Telerik.Web.UI.RecurrenceRange" />.
		/// </summary>
		/// <param name="daysOfWeekMask">A bit mask that specifies the week days on which the event recurs.</param>
		/// <param name="range">
		/// 	The <see cref="T:Telerik.Web.UI.RecurrenceRange" /> instance that specifies the range of this
		///     recurrence rule.
		/// </param>
		// Token: 0x0600CB1D RID: 51997 RVA: 0x002D6C3A File Offset: 0x002D4E3A
		public DailyRecurrenceRule(RecurrenceDay daysOfWeekMask, RecurrenceRange range)
			: this(1, daysOfWeekMask, range)
		{
		}

		// Token: 0x0600CB1E RID: 51998 RVA: 0x002D6C48 File Offset: 0x002D4E48
		private DailyRecurrenceRule(int interval, RecurrenceDay daysOfWeekMask, RecurrenceRange range)
		{
			this.rulePattern.Frequency = RecurrenceFrequency.Daily;
			this.rulePattern.Interval = interval;
			this.rulePattern.DaysOfWeekMask = ((daysOfWeekMask == RecurrenceDay.None) ? RecurrenceDay.EveryDay : daysOfWeekMask);
			this.rulePattern.DayOfMonth = 0;
			this.rulePattern.DayOrdinal = 0;
			this.rulePattern.Month = RecurrenceMonth.None;
			this.ruleRange = range;
		}

		/// <summary>Gets the interval (in days) between the occurrences.</summary>
		/// <value>The interval (in days) between the occurrences.</value>
		// Token: 0x1700418C RID: 16780
		// (get) Token: 0x0600CB1F RID: 51999 RVA: 0x002D6CB1 File Offset: 0x002D4EB1
		public int Interval
		{
			get
			{
				return this.rulePattern.Interval;
			}
		}

		/// <summary>
		/// Gets or sets the bit mask that specifies the week days on which the event
		/// recurs.
		/// </summary>
		/// <seealso cref="T:Telerik.Web.UI.RecurrenceDay">RecurrenceDay Enumeration</seealso>
		/// <remarks>
		///     For additional information on how to create masks see the
		///     <see cref="T:Telerik.Web.UI.RecurrenceDay" /> documentation.
		/// </remarks>
		/// <value>A bit mask that specifies the week days on which the event recurs.</value>
		// Token: 0x1700418D RID: 16781
		// (get) Token: 0x0600CB20 RID: 52000 RVA: 0x002D6CBE File Offset: 0x002D4EBE
		// (set) Token: 0x0600CB21 RID: 52001 RVA: 0x002D6CCB File Offset: 0x002D4ECB
		public RecurrenceDay DaysOfWeekMask
		{
			get
			{
				return this.rulePattern.DaysOfWeekMask;
			}
			set
			{
				this.rulePattern.DaysOfWeekMask = value;
			}
		}

		// Token: 0x0600CB22 RID: 52002 RVA: 0x002D6CDC File Offset: 0x002D4EDC
		protected override DateTime GetOccurrenceStart(int index)
		{
			return this.ruleRange.Start.Add(new TimeSpan(index * this.rulePattern.Interval, 0, 0, 0));
		}

		// Token: 0x0600CB23 RID: 52003 RVA: 0x002D6D11 File Offset: 0x002D4F11
		protected override bool MatchAdvancedPattern(DateTime start)
		{
			return base.MatchDayOfWeekMask(start);
		}
	}
}
