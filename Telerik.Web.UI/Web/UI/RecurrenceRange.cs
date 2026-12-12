using System;
using Telerik.Web.UI.Scheduling;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>
	///         Specifies the time frame for which given <see cref="T:Telerik.Web.UI.RecurrenceRule" /> is
	///         active. It consists of the start time of the event, it's duration and optional
	///         limits.
	///     </para>
	/// </summary>
	/// <remarks>
	/// 	<para>
	///         Limits for both occurrence count and end date can be specified via the
	///         <see cref="P:Telerik.Web.UI.RecurrenceRange.MaxOccurrences" /> and <see cref="P:Telerik.Web.UI.RecurrenceRange.RecursUntil" />
	///         properties.
	///     </para>
	/// 	<para>
	///         Start and EventDuration properties refer to the recurring event's start and
	///         duration. In the context of <see cref="T:Telerik.Web.UI.RadScheduler" /> they are usually
	///         derived from <see cref="P:Telerik.Web.UI.Appointment.Start" /> and <see cref="P:Telerik.Web.UI.Appointment.End" />.
	///     </para>
	/// </remarks>
	/// <example>
	/// 	<code lang="CS">
	/// using System;
	/// using Telerik.Web.UI;
	///
	/// namespace RecurrenceExamples
	/// {
	///     class RecurrenceRangeExample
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
	///             // Creates a daily recurrence rule for the appointment.
	///             DailyRecurrenceRule rrule = new DailyRecurrenceRule(1, range);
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
	///     Class RecurrenceRangeExample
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
	///             ' Creates a daily recurrence rule for the appointment.
	///             Dim rrule As New DailyRecurrenceRule(1, range)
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
	// Token: 0x020012EB RID: 4843
	public class RecurrenceRange : IEquatable<RecurrenceRange>
	{
		/// <summary>The start of the recurring event.</summary>
		// Token: 0x1700419A RID: 16794
		// (get) Token: 0x0600CB48 RID: 52040 RVA: 0x002D7136 File Offset: 0x002D5336
		// (set) Token: 0x0600CB49 RID: 52041 RVA: 0x002D713E File Offset: 0x002D533E
		public DateTime Start
		{
			get
			{
				return this._start;
			}
			set
			{
				this._start = DateHelper.AssumeUtc(value);
			}
		}

		/// <summary>The duration of the recurring event.</summary>
		// Token: 0x1700419B RID: 16795
		// (get) Token: 0x0600CB4A RID: 52042 RVA: 0x002D714C File Offset: 0x002D534C
		// (set) Token: 0x0600CB4B RID: 52043 RVA: 0x002D7154 File Offset: 0x002D5354
		public TimeSpan EventDuration
		{
			get
			{
				return this._eventDuration;
			}
			set
			{
				this._eventDuration = value;
			}
		}

		/// <summary>
		/// Optional end date for the recurring appointment. Defaults to no end date
		/// (DateTime.MaxValue).
		/// </summary>
		// Token: 0x1700419C RID: 16796
		// (get) Token: 0x0600CB4C RID: 52044 RVA: 0x002D715D File Offset: 0x002D535D
		// (set) Token: 0x0600CB4D RID: 52045 RVA: 0x002D7165 File Offset: 0x002D5365
		public DateTime RecursUntil
		{
			get
			{
				return this._recursUntil;
			}
			set
			{
				this._recursUntil = ((value < DateTime.MaxValue) ? DateHelper.AssumeUtc(value) : DateTime.MaxValue);
			}
		}

		/// <summary>
		/// Optional limit for the number of occurrences. Defaults to no limit
		/// (Int32.MaxInt).
		/// </summary>
		// Token: 0x1700419D RID: 16797
		// (get) Token: 0x0600CB4E RID: 52046 RVA: 0x002D7187 File Offset: 0x002D5387
		// (set) Token: 0x0600CB4F RID: 52047 RVA: 0x002D718F File Offset: 0x002D538F
		public int MaxOccurrences
		{
			get
			{
				return this._maxOccurrences;
			}
			set
			{
				this._maxOccurrences = value;
			}
		}

		/// <summary>
		///     Overloaded. Initializes a new instance of the <see cref="T:Telerik.Web.UI.RecurrenceRange" />
		///     class.
		/// </summary>
		// Token: 0x0600CB50 RID: 52048 RVA: 0x002D7198 File Offset: 0x002D5398
		public RecurrenceRange()
		{
		}

		/// <summary>
		///     Overloaded. Initializes a new instance of the <see cref="T:Telerik.Web.UI.RecurrenceRange" />
		///     class with to the specified Start, EventDuration, RecursUntil and MaxOccurrences
		///     values.
		/// </summary>
		/// <param name="start">The start of the recurring event.</param>
		/// <param name="duration">The duration of the recurring event.</param>
		/// <param name="recursUntil">
		/// Optional end date for the recurring appointment. Defaults to no end date
		/// (DateTime.MaxValue).
		/// </param>
		/// <param name="maxOccurrences">
		/// Optional limit for the number of occurrences. Defaults to no limit
		/// (Int32.MaxInt).
		/// </param>
		// Token: 0x0600CB51 RID: 52049 RVA: 0x002D71CC File Offset: 0x002D53CC
		public RecurrenceRange(DateTime start, TimeSpan duration, DateTime recursUntil, int maxOccurrences)
		{
			this._start = start;
			this._eventDuration = duration;
			this._recursUntil = recursUntil;
			this._maxOccurrences = maxOccurrences;
		}

		/// <summary>
		/// Overloaded. Overridden. Returns a value indicating whether this instance is equal
		/// to a specified object.
		/// </summary>
		/// <returns>
		/// 	<strong>true</strong> if <i>value</i> is an instance of
		///     <see cref="T:Telerik.Web.UI.RecurrenceRange" /> and equals the value of this instance;
		///     otherwise, <b>false</b>.
		/// </returns>
		/// <param name="obj">An object to compare with this instance.</param>
		// Token: 0x0600CB52 RID: 52050 RVA: 0x002D7228 File Offset: 0x002D5428
		public override bool Equals(object obj)
		{
			RecurrenceRange recurrenceRange = obj as RecurrenceRange;
			return obj != null && this.Equals(recurrenceRange);
		}

		/// <summary>Overriden. Returns the hash code for this instance.</summary>
		// Token: 0x0600CB53 RID: 52051 RVA: 0x002D7248 File Offset: 0x002D5448
		public override int GetHashCode()
		{
			return this._start.GetHashCode() ^ this._eventDuration.GetHashCode() ^ this._recursUntil.GetHashCode() ^ this._maxOccurrences.GetHashCode();
		}

		/// <summary>
		///     Overloaded. Overridden. Returns a value indicating whether this instance is equal
		///     to a specified <see cref="T:Telerik.Web.UI.RecurrenceRange" /> object.
		/// </summary>
		/// <returns>
		/// 	<strong>true</strong> if <i>value</i> equals the value of this instance;
		/// otherwise, <b>false</b>.
		/// </returns>
		/// <param name="other">An <see cref="T:Telerik.Web.UI.RecurrenceRange" /> object to compare with this instance.</param>
		// Token: 0x0600CB54 RID: 52052 RVA: 0x002D7298 File Offset: 0x002D5498
		public bool Equals(RecurrenceRange other)
		{
			return !(other == null) && (RecurrenceRange.DatesAreEqualIgnoringMillis(this._start, other.Start) && this._eventDuration == other.EventDuration && RecurrenceRange.DatesAreEqualIgnoringMillis(this._recursUntil, other.RecursUntil)) && this._maxOccurrences == other.MaxOccurrences;
		}

		/// <summary>
		///     Determines whether two specified <see cref="T:Telerik.Web.UI.RecurrenceRange" /> objects have the
		///     same value.
		/// </summary>
		// Token: 0x0600CB55 RID: 52053 RVA: 0x002D72F9 File Offset: 0x002D54F9
		public static bool operator ==(RecurrenceRange o1, RecurrenceRange o2)
		{
			if (o1 != null)
			{
				return o1.Equals(o2);
			}
			return o2 == null;
		}

		/// <summary>
		///     Determines whether two specified <see cref="T:Telerik.Web.UI.RecurrenceRange" /> objects have
		///     different values.
		/// </summary>
		// Token: 0x0600CB56 RID: 52054 RVA: 0x002D730A File Offset: 0x002D550A
		public static bool operator !=(RecurrenceRange o1, RecurrenceRange o2)
		{
			if (o1 != null)
			{
				return !o1.Equals(o2);
			}
			return o2 != null;
		}

		// Token: 0x0600CB57 RID: 52055 RVA: 0x002D7324 File Offset: 0x002D5524
		private static bool DatesAreEqualIgnoringMillis(DateTime first, DateTime second)
		{
			return first.Year == second.Year && first.Month == second.Month && first.Hour == second.Hour && first.Minute == second.Minute && first.Second == second.Second;
		}

		// Token: 0x04003573 RID: 13683
		private DateTime _start = DateTime.MinValue;

		// Token: 0x04003574 RID: 13684
		private TimeSpan _eventDuration = TimeSpan.Zero;

		// Token: 0x04003575 RID: 13685
		private DateTime _recursUntil = DateTime.MaxValue;

		// Token: 0x04003576 RID: 13686
		private int _maxOccurrences = int.MaxValue;
	}
}
