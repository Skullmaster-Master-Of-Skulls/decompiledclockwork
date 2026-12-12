using System;

namespace log4net.Core
{
	/// <summary>
	/// An evaluator that triggers after specified number of seconds.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This evaluator will trigger if the specified time period 
	/// <see cref="P:log4net.Core.TimeEvaluator.Interval" /> has passed since last check.
	/// </para>
	/// </remarks>
	/// <author>Robert Sevcik</author>
	// Token: 0x02000077 RID: 119
	public class TimeEvaluator : ITriggeringEventEvaluator
	{
		/// <summary>
		/// Create a new evaluator using the <see cref="F:log4net.Core.TimeEvaluator.DEFAULT_INTERVAL" /> time threshold in seconds.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Create a new evaluator using the <see cref="F:log4net.Core.TimeEvaluator.DEFAULT_INTERVAL" /> time threshold in seconds.
		/// </para>
		/// <para>
		/// This evaluator will trigger if the specified time period 
		/// <see cref="P:log4net.Core.TimeEvaluator.Interval" /> has passed since last check.
		/// </para>
		/// </remarks>
		// Token: 0x06000443 RID: 1091 RVA: 0x0000E0AD File Offset: 0x0000C2AD
		public TimeEvaluator()
			: this(0)
		{
		}

		/// <summary>
		/// Create a new evaluator using the specified time threshold in seconds.
		/// </summary>
		/// <param name="interval">
		/// The time threshold in seconds to trigger after.
		/// Zero means it won't trigger at all.
		/// </param>
		/// <remarks>
		/// <para>
		/// Create a new evaluator using the specified time threshold in seconds.
		/// </para>
		/// <para>
		/// This evaluator will trigger if the specified time period 
		/// <see cref="P:log4net.Core.TimeEvaluator.Interval" /> has passed since last check.
		/// </para>
		/// </remarks>
		// Token: 0x06000444 RID: 1092 RVA: 0x0000E0B6 File Offset: 0x0000C2B6
		public TimeEvaluator(int interval)
		{
			this.m_interval = interval;
			this.m_lastTimeUtc = DateTime.UtcNow;
		}

		/// <summary>
		/// The time threshold in seconds to trigger after
		/// </summary>
		/// <value>
		/// The time threshold in seconds to trigger after.
		/// Zero means it won't trigger at all.
		/// </value>
		/// <remarks>
		/// <para>
		/// This evaluator will trigger if the specified time period 
		/// <see cref="P:log4net.Core.TimeEvaluator.Interval" /> has passed since last check.
		/// </para>
		/// </remarks>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
		public int Interval
		{
			get
			{
				return this.m_interval;
			}
			set
			{
				this.m_interval = value;
			}
		}

		/// <summary>
		/// Is this <paramref name="loggingEvent" /> the triggering event?
		/// </summary>
		/// <param name="loggingEvent">The event to check</param>
		/// <returns>This method returns <c>true</c>, if the specified time period 
		/// <see cref="P:log4net.Core.TimeEvaluator.Interval" /> has passed since last check.. 
		/// Otherwise it returns <c>false</c></returns>
		/// <remarks>
		/// <para>
		/// This evaluator will trigger if the specified time period 
		/// <see cref="P:log4net.Core.TimeEvaluator.Interval" /> has passed since last check.
		/// </para>
		/// </remarks>
		// Token: 0x06000447 RID: 1095 RVA: 0x0000E0E4 File Offset: 0x0000C2E4
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_interval == 0)
			{
				return false;
			}
			bool flag2;
			lock (this)
			{
				if (DateTime.UtcNow.Subtract(this.m_lastTimeUtc).TotalSeconds > (double)this.m_interval)
				{
					this.m_lastTimeUtc = DateTime.UtcNow;
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		/// <summary>
		/// The default time threshold for triggering in seconds. Zero means it won't trigger at all.
		/// </summary>
		// Token: 0x040001D4 RID: 468
		private const int DEFAULT_INTERVAL = 0;

		/// <summary>
		/// The time threshold for triggering in seconds. Zero means it won't trigger at all.
		/// </summary>
		// Token: 0x040001D5 RID: 469
		private int m_interval;

		/// <summary>
		/// The UTC time of last check. This gets updated when the object is created and when the evaluator triggers.
		/// </summary>
		// Token: 0x040001D6 RID: 470
		private DateTime m_lastTimeUtc;
	}
}
