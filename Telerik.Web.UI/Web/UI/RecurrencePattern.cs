using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Specifies the pattern that <see cref="T:Telerik.Web.UI.RecurrenceRule" /> uses to evaluate the
	///     recurrence dates set.
	/// </summary>
	/// <remarks>
	/// 	<para>
	///         The properties of the <see cref="T:Telerik.Web.UI.RecurrencePattern" /> class work together
	///         to define a complete pattern definition to be used by the
	///         <see cref="T:Telerik.Web.UI.RecurrenceRule" /> engine.
	///     </para>
	/// 	<para>
	///         You should not need to work with it directly as specialized
	///         <see cref="T:Telerik.Web.UI.RecurrenceRule" /> classes are provided for the supported modes
	///         of recurrence. They take care of constructing appropriate
	///         <see cref="T:Telerik.Web.UI.RecurrencePattern" /> objects.
	///     </para>
	/// </remarks>
	/// <example>
	/// 	<code lang="CS">
	/// using System;
	/// using Telerik.Web.UI;
	///
	/// namespace RecurrenceExamples
	/// {
	///     class RecurrencePatternExample
	///     {
	///         static void Main()
	///         {
	///             // Creates a sample appointment that starts at 6/1/2007 3:30 PM and lasts half an hour.
	///             Appointment recurringAppointment = new Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"),
	///                 Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment");
	///
	///             // Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
	///             RecurrenceRange range = new RecurrenceRange();
	///             range.Start = recurringAppointment.Start;
	///             range.EventDuration = recurringAppointment.End - recurringAppointment.Start;
	///             range.MaxOccurrences = 10;
	///
	///             // Creates a recurrence rule for the appointment.
	///             DailyRecurrenceRule rrule = new DailyRecurrenceRule(1, range);
	///
	///             // Displays the relevant parts of the generated pattern:
	///             Console.WriteLine("The active recurrence pattern is:");
	///             Console.WriteLine("  Frequency: {0}", rrule.Pattern.Frequency);
	///             Console.WriteLine("  Interval: {0}", rrule.Pattern.Interval);
	///             Console.WriteLine("  Days of week: {0}\n", rrule.Pattern.DaysOfWeekMask);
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
	/// The active recurrence pattern is:
	///   Frequency: Daily
	///   Interval: 1
	///   Days of week: EveryDay
	///
	/// Appointment occurrs at the following times:
	///  1: 6/1/2007 3:30:00 PM
	///  2: 6/2/2007 3:30:00 PM
	///  3: 6/3/2007 3:30:00 PM
	///  4: 6/4/2007 3:30:00 PM
	///  5: 6/5/2007 3:30:00 PM
	///  6: 6/6/2007 3:30:00 PM
	///  7: 6/7/2007 3:30:00 PM
	///  8: 6/8/2007 3:30:00 PM
	///  9: 6/9/2007 3:30:00 PM
	/// 10: 6/10/2007 3:30:00 PM
	/// */
	///     </code>
	/// 	<code lang="VB">
	/// Imports System
	/// Imports Telerik.Web.UI
	///
	/// Namespace RecurrenceExamples
	///     Class RecurrencePatternExample
	///         Shared Sub Main()
	///             ' Creates a sample appointment that starts at 6/1/2007 3:30 PM and lasts half an hour.
	///             Dim recurringAppointment As New Appointment("1", Convert.ToDateTime("6/1/2007 3:30 PM"), Convert.ToDateTime("6/1/2007 4:00 PM"), "Sample appointment")
	///
	///             ' Creates a recurrence range, that specifies a limit of 10 occurrences for the appointment.
	///             Dim range As New RecurrenceRange()
	///             range.Start = recurringAppointment.Start
	///             range.EventDuration = recurringAppointment.[End] - recurringAppointment.Start
	///             range.MaxOccurrences = 10
	///
	///             ' Creates a recurrence rule for the appointment.
	///             Dim rrule As New DailyRecurrenceRule(1, range)
	///
	///             ' Displays the relevant parts of the generated pattern:
	///             Console.WriteLine("The active recurrence pattern is:")
	///             Console.WriteLine("  Frequency: {0}", rrule.Pattern.Frequency)
	///             Console.WriteLine("  Interval: {0}", rrule.Pattern.Interval)
	///             Console.WriteLine("  Days of week: {0}" &amp; Chr(10) &amp; "", rrule.Pattern.DaysOfWeekMask)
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
	/// 'The active recurrence pattern is:
	/// '  Frequency: Daily
	/// '  Interval: 1
	/// '  Days of week: EveryDay
	/// '
	/// 'Appointment occurrs at the following times:
	/// ' 1: 6/1/2007 3:30:00 PM
	/// ' 2: 6/2/2007 3:30:00 PM
	/// ' 3: 6/3/2007 3:30:00 PM
	/// ' 4: 6/4/2007 3:30:00 PM
	/// ' 5: 6/5/2007 3:30:00 PM
	/// ' 6: 6/6/2007 3:30:00 PM
	/// ' 7: 6/7/2007 3:30:00 PM
	/// ' 8: 6/8/2007 3:30:00 PM
	/// ' 9: 6/9/2007 3:30:00 PM
	/// '10: 6/10/2007 3:30:00 PM
	/// '
	///     </code>
	/// </example>
	// Token: 0x020012EA RID: 4842
	public class RecurrencePattern : IEquatable<RecurrencePattern>
	{
		/// <value>
		/// 	<para>
		///         A <see cref="T:Telerik.Web.UI.RecurrenceFrequency" /> enumerated constant that indicates the
		///         frequency of recurrence.
		///     </para>
		/// </value>
		/// <summary>Gets or sets the frequency of recurrence.</summary>
		/// <remarks>The default value is <see cref="F:Telerik.Web.UI.RecurrenceFrequency.None" />.</remarks>
		/// <seealso cref="T:Telerik.Web.UI.RecurrenceFrequency">RecurrenceFrequency Enumeration</seealso>
		// Token: 0x17004193 RID: 16787
		// (get) Token: 0x0600CB34 RID: 52020 RVA: 0x002D6F94 File Offset: 0x002D5194
		// (set) Token: 0x0600CB35 RID: 52021 RVA: 0x002D6F9C File Offset: 0x002D519C
		public RecurrenceFrequency Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = value;
			}
		}

		/// <summary>Gets or sets the interval of recurrence.</summary>
		/// <value>
		/// 	<para>
		///         A positive integer representing how often the recurrence rule repeats,
		///         expressed in <see cref="T:Telerik.Web.UI.RecurrenceFrequency" /> units.
		///     </para>
		/// </value>
		/// <remarks>The default value is 1.</remarks>
		// Token: 0x17004194 RID: 16788
		// (get) Token: 0x0600CB36 RID: 52022 RVA: 0x002D6FA5 File Offset: 0x002D51A5
		// (set) Token: 0x0600CB37 RID: 52023 RVA: 0x002D6FAD File Offset: 0x002D51AD
		public int Interval
		{
			get
			{
				return this._interval;
			}
			set
			{
				this._interval = value;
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
		// Token: 0x17004195 RID: 16789
		// (get) Token: 0x0600CB38 RID: 52024 RVA: 0x002D6FB6 File Offset: 0x002D51B6
		// (set) Token: 0x0600CB39 RID: 52025 RVA: 0x002D6FBE File Offset: 0x002D51BE
		public RecurrenceDay DaysOfWeekMask
		{
			get
			{
				return this._daysOfWeekMask;
			}
			set
			{
				this._daysOfWeekMask = value;
			}
		}

		/// <summary>Gets or sets the day month on which the event recurs.</summary>
		/// <value>The day month on which the event recurs.</value>
		// Token: 0x17004196 RID: 16790
		// (get) Token: 0x0600CB3A RID: 52026 RVA: 0x002D6FC7 File Offset: 0x002D51C7
		// (set) Token: 0x0600CB3B RID: 52027 RVA: 0x002D6FCF File Offset: 0x002D51CF
		public int DayOfMonth
		{
			get
			{
				return this._dayOfMonth;
			}
			set
			{
				this._dayOfMonth = value;
			}
		}

		/// <remarks>
		/// 	<para>
		///         This property is meaningful only when <see cref="T:Telerik.Web.UI.RecurrenceFrequency" /> is
		///         set to <see cref="F:Telerik.Web.UI.RecurrenceFrequency.Monthly" /> or
		///         <see cref="F:Telerik.Web.UI.RecurrenceFrequency.Yearly" /> and <see cref="P:Telerik.Web.UI.RecurrencePattern.DayOfMonth" />
		///         is not set.
		///     </para>
		/// 	<para>In such scenario it selects the n-th occurrence within the set of events
		///     specified by the rule. Valid values are from -31 to +31, 0 is ignored.</para>
		/// 	<para>For example with RecurrenceFrequency set to Monthly and DaysOfWeekMask set to
		///     Monday DayOfMonth is interpreted in the following way:</para>
		/// 	<list type="bullet">
		/// 		<item>
		/// 			<ul class="noindent">
		/// 				<li>1: Selects the first monday of the month.</li>
		/// 				<li>3: Selects the third monday of the month.</li>
		/// 				<li>-1: Selects the last monday of the month.</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	<para>
		///         For detailed examples see the documentation of the
		///         <see cref="T:Telerik.Web.UI.MonthlyRecurrenceRule" /> class.
		///     </para>
		/// </remarks>
		/// <seealso cref="T:Telerik.Web.UI.MonthlyRecurrenceRule">MonthlyRecurrenceRule Class</seealso>
		// Token: 0x17004197 RID: 16791
		// (get) Token: 0x0600CB3C RID: 52028 RVA: 0x002D6FD8 File Offset: 0x002D51D8
		// (set) Token: 0x0600CB3D RID: 52029 RVA: 0x002D6FE0 File Offset: 0x002D51E0
		public int DayOrdinal
		{
			get
			{
				return this._dayOrdinal;
			}
			set
			{
				this._dayOrdinal = value;
			}
		}

		/// <summary>Gets or sets the month on which the event recurs.</summary>
		/// <value>
		///     This property is only meaningful when <see cref="T:Telerik.Web.UI.RecurrenceFrequency" /> is set
		///     to <see cref="F:Telerik.Web.UI.RecurrenceFrequency.Yearly" />.
		/// </value>
		// Token: 0x17004198 RID: 16792
		// (get) Token: 0x0600CB3E RID: 52030 RVA: 0x002D6FE9 File Offset: 0x002D51E9
		// (set) Token: 0x0600CB3F RID: 52031 RVA: 0x002D6FF1 File Offset: 0x002D51F1
		public RecurrenceMonth Month
		{
			get
			{
				return this._month;
			}
			set
			{
				this._month = value;
			}
		}

		/// <summary>Gets or sets the day on which the week starts.</summary>
		/// <value>
		///     This property is only meaningful when <see cref="T:Telerik.Web.UI.RecurrenceFrequency" /> is set
		///     to <see cref="F:Telerik.Web.UI.RecurrenceFrequency.Weekly" /> and <see cref="P:Telerik.Web.UI.RecurrencePattern.Interval" /> is greater than 1.
		/// </value>
		// Token: 0x17004199 RID: 16793
		// (get) Token: 0x0600CB40 RID: 52032 RVA: 0x002D6FFA File Offset: 0x002D51FA
		// (set) Token: 0x0600CB41 RID: 52033 RVA: 0x002D7002 File Offset: 0x002D5202
		public DayOfWeek FirstDayOfWeek
		{
			get
			{
				return this._firstDayOfWeek;
			}
			set
			{
				this._firstDayOfWeek = value;
			}
		}

		/// <summary>
		/// Overloaded. Overridden. Returns a value indicating whether this instance is equal
		/// to a specified object.
		/// </summary>
		/// <returns>
		/// 	<strong>true</strong> if <i>value</i> is an instance of
		///     <see cref="T:Telerik.Web.UI.RecurrencePattern" /> and equals the value of this instance;
		///     otherwise, <b>false</b>.
		/// </returns>
		/// <param name="obj">An object to compare with this instance.</param>
		// Token: 0x0600CB42 RID: 52034 RVA: 0x002D700C File Offset: 0x002D520C
		public override bool Equals(object obj)
		{
			RecurrencePattern recurrencePattern = obj as RecurrencePattern;
			return obj != null && this.Equals(recurrencePattern);
		}

		/// <summary>Overriden. Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x0600CB43 RID: 52035 RVA: 0x002D702C File Offset: 0x002D522C
		public override int GetHashCode()
		{
			return this.Frequency.GetHashCode() ^ this.Interval.GetHashCode() ^ this.DaysOfWeekMask.GetHashCode() ^ this.DayOfMonth.GetHashCode() ^ this.DayOrdinal.GetHashCode() ^ this.Month.GetHashCode();
		}

		/// <summary>
		///     Overloaded. Overridden. Returns a value indicating whether this instance is equal
		///     to a specified <see cref="T:Telerik.Web.UI.RecurrencePattern" /> object.
		/// </summary>
		/// <returns>
		/// 	<strong>true</strong> if <i>value</i> equals the value of this instance;
		/// otherwise, <b>false</b>.
		/// </returns>
		/// <param name="other">An <see cref="T:Telerik.Web.UI.RecurrencePattern" /> object to compare with this instance.</param>
		// Token: 0x0600CB44 RID: 52036 RVA: 0x002D7098 File Offset: 0x002D5298
		public bool Equals(RecurrencePattern other)
		{
			return !(other == null) && (this.Frequency == other.Frequency && this.Interval == other.Interval && this.DaysOfWeekMask == other.DaysOfWeekMask && this.DayOfMonth == other.DayOfMonth && this.DayOrdinal == other.DayOrdinal) && this.Month == other.Month;
		}

		/// <summary>
		///     Determines whether two specified <see cref="T:Telerik.Web.UI.RecurrencePattern" /> objects have the
		///     same value.
		/// </summary>
		// Token: 0x0600CB45 RID: 52037 RVA: 0x002D7106 File Offset: 0x002D5306
		public static bool operator ==(RecurrencePattern o1, RecurrencePattern o2)
		{
			if (o1 != null)
			{
				return o1.Equals(o2);
			}
			return o2 == null;
		}

		/// <summary>
		///     Determines whether two specified <see cref="T:Telerik.Web.UI.RecurrencePattern" /> objects have
		///     different values.
		/// </summary>
		// Token: 0x0600CB46 RID: 52038 RVA: 0x002D7117 File Offset: 0x002D5317
		public static bool operator !=(RecurrencePattern o1, RecurrencePattern o2)
		{
			if (o1 != null)
			{
				return !o1.Equals(o2);
			}
			return o2 != null;
		}

		// Token: 0x0400356C RID: 13676
		private RecurrenceFrequency _frequency;

		// Token: 0x0400356D RID: 13677
		private int _interval;

		// Token: 0x0400356E RID: 13678
		private RecurrenceDay _daysOfWeekMask;

		// Token: 0x0400356F RID: 13679
		private int _dayOfMonth;

		// Token: 0x04003570 RID: 13680
		private int _dayOrdinal;

		// Token: 0x04003571 RID: 13681
		private RecurrenceMonth _month;

		// Token: 0x04003572 RID: 13682
		private DayOfWeek _firstDayOfWeek;
	}
}
