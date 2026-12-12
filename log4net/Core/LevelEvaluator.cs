using System;

namespace log4net.Core
{
	/// <summary>
	/// An evaluator that triggers at a threshold level
	/// </summary>
	/// <remarks>
	/// <para>
	/// This evaluator will trigger if the level of the event
	/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
	/// is equal to or greater than the <see cref="P:log4net.Core.LevelEvaluator.Threshold" />
	/// level.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000069 RID: 105
	public class LevelEvaluator : ITriggeringEventEvaluator
	{
		/// <summary>
		/// Create a new evaluator using the <see cref="F:log4net.Core.Level.Off" /> threshold.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Create a new evaluator using the <see cref="F:log4net.Core.Level.Off" /> threshold.
		/// </para>
		/// <para>
		/// This evaluator will trigger if the level of the event
		/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
		/// is equal to or greater than the <see cref="P:log4net.Core.LevelEvaluator.Threshold" />
		/// level.
		/// </para>
		/// </remarks>
		// Token: 0x06000379 RID: 889 RVA: 0x0000BEF7 File Offset: 0x0000A0F7
		public LevelEvaluator()
			: this(Level.Off)
		{
		}

		/// <summary>
		/// Create a new evaluator using the specified <see cref="T:log4net.Core.Level" /> threshold.
		/// </summary>
		/// <param name="threshold">the threshold to trigger at</param>
		/// <remarks>
		/// <para>
		/// Create a new evaluator using the specified <see cref="T:log4net.Core.Level" /> threshold.
		/// </para>
		/// <para>
		/// This evaluator will trigger if the level of the event
		/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
		/// is equal to or greater than the <see cref="P:log4net.Core.LevelEvaluator.Threshold" />
		/// level.
		/// </para>
		/// </remarks>
		// Token: 0x0600037A RID: 890 RVA: 0x0000BF04 File Offset: 0x0000A104
		public LevelEvaluator(Level threshold)
		{
			if (threshold == null)
			{
				throw new ArgumentNullException("threshold");
			}
			this.m_threshold = threshold;
		}

		/// <summary>
		/// the threshold to trigger at
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Core.Level" /> that will cause this evaluator to trigger
		/// </value>
		/// <remarks>
		/// <para>
		/// This evaluator will trigger if the level of the event
		/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
		/// is equal to or greater than the <see cref="P:log4net.Core.LevelEvaluator.Threshold" />
		/// level.
		/// </para>
		/// </remarks>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000BF27 File Offset: 0x0000A127
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0000BF2F File Offset: 0x0000A12F
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		/// <summary>
		/// Is this <paramref name="loggingEvent" /> the triggering event?
		/// </summary>
		/// <param name="loggingEvent">The event to check</param>
		/// <returns>This method returns <c>true</c>, if the event level
		/// is equal or higher than the <see cref="P:log4net.Core.LevelEvaluator.Threshold" />. 
		/// Otherwise it returns <c>false</c></returns>
		/// <remarks>
		/// <para>
		/// This evaluator will trigger if the level of the event
		/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
		/// is equal to or greater than the <see cref="P:log4net.Core.LevelEvaluator.Threshold" />
		/// level.
		/// </para>
		/// </remarks>
		// Token: 0x0600037D RID: 893 RVA: 0x0000BF38 File Offset: 0x0000A138
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			return loggingEvent.Level >= this.m_threshold;
		}

		/// <summary>
		/// The threshold for triggering
		/// </summary>
		// Token: 0x0400018E RID: 398
		private Level m_threshold;
	}
}
