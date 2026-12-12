using System;
using System.Runtime.Serialization;
using Telerik.Web.UI.Scheduling;

namespace Telerik.Web.UI
{
	/// <summary>Occurrences of this rule repeat on a weekly basis.</summary>
	/// <example>
	/// 	<code lang="CS">
	/// using System;
	/// using Telerik.Web.UI;
	///
	/// namespace RecurrenceExamples
	/// {
	///     class WeeklyRecurrenceRuleExample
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
	///             // Creates a recurrence rule to repeat the appointment every two weeks on Mondays and Tuesdays.
	///             RecurrenceDay mask = RecurrenceDay.Monday | RecurrenceDay.Tuesday;
	///             WeeklyRecurrenceRule rrule = new WeeklyRecurrenceRule(2, mask, range);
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
	///  1: 6/4/2007 3:30:00 PM (Monday)
	///  2: 6/5/2007 3:30:00 PM (Tuesday)
	///  3: 6/18/2007 3:30:00 PM (Monday)
	///  4: 6/19/2007 3:30:00 PM (Tuesday)
	///  5: 7/2/2007 3:30:00 PM (Monday)
	///  6: 7/3/2007 3:30:00 PM (Tuesday)
	///  7: 7/16/2007 3:30:00 PM (Monday)
	///  8: 7/17/2007 3:30:00 PM (Tuesday)
	///  9: 7/30/2007 3:30:00 PM (Monday)
	/// 10: 7/31/2007 3:30:00 PM (Tuesday)
	/// */
	///     </code>
	/// 	<code lang="VB">
	/// Imports System
	/// Imports Telerik.Web.UI
	///
	/// Namespace RecurrenceExamples
	///     Class WeeklyRecurrenceRuleExample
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
	///             ' Creates a recurrence rule to repeat the appointment every two weeks on Mondays and Tuesdays.
	///             Dim mask As RecurrenceDay = RecurrenceDay.Monday Or RecurrenceDay.Tuesday
	///             Dim rrule As New WeeklyRecurrenceRule(2, mask, range)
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
	/// ' 1: 6/4/2007 3:30:00 PM (Monday)
	/// ' 2: 6/5/2007 3:30:00 PM (Tuesday)
	/// ' 3: 6/18/2007 3:30:00 PM (Monday)
	/// ' 4: 6/19/2007 3:30:00 PM (Tuesday)
	/// ' 5: 7/2/2007 3:30:00 PM (Monday)
	/// ' 6: 7/3/2007 3:30:00 PM (Tuesday)
	/// ' 7: 7/16/2007 3:30:00 PM (Monday)
	/// ' 8: 7/17/2007 3:30:00 PM (Tuesday)
	/// ' 9: 7/30/2007 3:30:00 PM (Monday)
	/// '10: 7/31/2007 3:30:00 PM (Tuesday)
	/// '
	///     </code>
	/// </example>
	// Token: 0x020012ED RID: 4845
	[Serializable]
	public class WeeklyRecurrenceRule : RecurrenceRule
	{
		// Token: 0x0600CB5E RID: 52062 RVA: 0x002D7481 File Offset: 0x002D5681
		private WeeklyRecurrenceRule(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		///     Initializes a new instance of <see cref="T:Telerik.Web.UI.WeeklyRecurrenceRule" /> with the
		///     specified interval, days of week bit mask and <see cref="T:Telerik.Web.UI.RecurrenceRange" />.
		/// </summary>
		/// <param name="interval">The number of weeks between the occurrences.</param>
		/// <param name="daysOfWeekMask">A bit mask that specifies the week days on which the event recurs.</param>
		/// <param name="range">
		/// 	The <see cref="T:Telerik.Web.UI.RecurrenceRange" /> instance that specifies the range of this rule.
		/// </param>
		// Token: 0x0600CB5F RID: 52063 RVA: 0x002D748C File Offset: 0x002D568C
		public WeeklyRecurrenceRule(int interval, RecurrenceDay daysOfWeekMask, RecurrenceRange range)
		{
			this.rulePattern.Frequency = RecurrenceFrequency.Weekly;
			this.rulePattern.Interval = interval;
			this.rulePattern.DaysOfWeekMask = daysOfWeekMask;
			this.rulePattern.DayOfMonth = 0;
			this.rulePattern.DayOrdinal = 0;
			this.rulePattern.Month = RecurrenceMonth.None;
			this.ruleRange = range;
		}

		/// <summary>
		///     Initializes a new instance of <see cref="T:Telerik.Web.UI.WeeklyRecurrenceRule" /> with the
		///     specified interval, days of week bit mask and <see cref="T:Telerik.Web.UI.RecurrenceRange" />.
		/// </summary>
		/// <param name="interval">The number of weeks between the occurrences.</param>
		/// <param name="daysOfWeekMask">A bit mask that specifies the week days on which the event recurs.</param>
		/// <param name="range">
		/// 	The <see cref="T:Telerik.Web.UI.RecurrenceRange" /> instance that specifies the range of this rule.
		/// </param>
		/// <param name="firstDayOfWeek">
		/// 	The first day of week to use for calculations.
		/// </param>
		// Token: 0x0600CB60 RID: 52064 RVA: 0x002D74EE File Offset: 0x002D56EE
		public WeeklyRecurrenceRule(int interval, RecurrenceDay daysOfWeekMask, RecurrenceRange range, DayOfWeek firstDayOfWeek)
			: this(interval, daysOfWeekMask, range)
		{
			base.Pattern.FirstDayOfWeek = firstDayOfWeek;
		}

		/// <summary>Gets the interval (in weeks) assigned to the current instance.</summary>
		/// <value>The interval (in weeks) assigned to the current instance.</value>
		// Token: 0x1700419E RID: 16798
		// (get) Token: 0x0600CB61 RID: 52065 RVA: 0x002D7506 File Offset: 0x002D5706
		public int Interval
		{
			get
			{
				return this.rulePattern.Interval;
			}
		}

		/// <summary>
		/// Gets the bit mask that specifies the week days on which the event
		/// recurs.
		/// </summary>
		/// <seealso cref="T:Telerik.Web.UI.RecurrenceDay">RecurrenceDay Enumeration</seealso>
		/// <remarks>
		///     For additional information on how to create masks see the
		///     <see cref="T:Telerik.Web.UI.RecurrenceDay" /> documentation.
		/// </remarks>
		/// <value>A bit mask that specifies the week days on which the event recurs.</value>
		// Token: 0x1700419F RID: 16799
		// (get) Token: 0x0600CB62 RID: 52066 RVA: 0x002D7513 File Offset: 0x002D5713
		public RecurrenceDay DaysOfWeekMask
		{
			get
			{
				return this.rulePattern.DaysOfWeekMask;
			}
		}

		// Token: 0x0600CB63 RID: 52067 RVA: 0x002D7520 File Offset: 0x002D5720
		protected override DateTime GetOccurrenceStart(int index)
		{
			return this.ruleRange.Start.Add(new TimeSpan(index, 0, 0, 0));
		}

		// Token: 0x0600CB64 RID: 52068 RVA: 0x002D7549 File Offset: 0x002D5749
		protected override bool MatchAdvancedPattern(DateTime start)
		{
			return this.GetWeekIndex(start) % this.rulePattern.Interval == 0 && base.MatchDayOfWeekMask(start);
		}

		// Token: 0x0600CB65 RID: 52069 RVA: 0x002D756C File Offset: 0x002D576C
		private int GetWeekIndex(DateTime current)
		{
			DateTime startOfWeek = DateHelper.GetStartOfWeek(this.ruleRange.Start, this.rulePattern.FirstDayOfWeek);
			return current.Subtract(startOfWeek).Days / 7;
		}
	}
}
