using System;

namespace log4net.Core
{
	/// <summary>
	/// An evaluator that triggers on an Exception type
	/// </summary>
	/// <remarks>
	/// <para>
	/// This evaluator will trigger if the type of the Exception
	/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
	/// is equal to a Type in <see cref="P:log4net.Core.ExceptionEvaluator.ExceptionType" />.    /// 
	/// </para>
	/// </remarks>
	/// <author>Drew Schaeffer</author>
	// Token: 0x0200005C RID: 92
	public class ExceptionEvaluator : ITriggeringEventEvaluator
	{
		/// <summary>
		/// Default ctor to allow dynamic creation through a configurator.
		/// </summary>
		// Token: 0x06000307 RID: 775 RVA: 0x0000B2BA File Offset: 0x000094BA
		public ExceptionEvaluator()
		{
		}

		/// <summary>
		/// Constructs an evaluator and initializes to trigger on <paramref name="exType" />
		/// </summary>
		/// <param name="exType">the type that triggers this evaluator.</param>
		/// <param name="triggerOnSubClass">If true, this evaluator will trigger on subclasses of <see cref="P:log4net.Core.ExceptionEvaluator.ExceptionType" />.</param>
		// Token: 0x06000308 RID: 776 RVA: 0x0000B2C2 File Offset: 0x000094C2
		public ExceptionEvaluator(Type exType, bool triggerOnSubClass)
		{
			if (exType == null)
			{
				throw new ArgumentNullException("exType");
			}
			this.m_type = exType;
			this.m_triggerOnSubclass = triggerOnSubClass;
		}

		/// <summary>
		/// The type that triggers this evaluator.
		/// </summary>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000B2EC File Offset: 0x000094EC
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000B2F4 File Offset: 0x000094F4
		public Type ExceptionType
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		/// <summary>
		/// If true, this evaluator will trigger on subclasses of <see cref="P:log4net.Core.ExceptionEvaluator.ExceptionType" />.
		/// </summary>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000B2FD File Offset: 0x000094FD
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000B305 File Offset: 0x00009505
		public bool TriggerOnSubclass
		{
			get
			{
				return this.m_triggerOnSubclass;
			}
			set
			{
				this.m_triggerOnSubclass = value;
			}
		}

		/// <summary>
		/// Is this <paramref name="loggingEvent" /> the triggering event?
		/// </summary>
		/// <param name="loggingEvent">The event to check</param>
		/// <returns>This method returns <c>true</c>, if the logging event Exception 
		/// Type is <see cref="P:log4net.Core.ExceptionEvaluator.ExceptionType" />. 
		/// Otherwise it returns <c>false</c></returns>
		/// <remarks>
		/// <para>
		/// This evaluator will trigger if the Exception Type of the event
		/// passed to <see cref="M:IsTriggeringEvent(LoggingEvent)" />
		/// is <see cref="P:log4net.Core.ExceptionEvaluator.ExceptionType" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600030D RID: 781 RVA: 0x0000B310 File Offset: 0x00009510
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_triggerOnSubclass && loggingEvent.ExceptionObject != null)
			{
				Type type = loggingEvent.ExceptionObject.GetType();
				return type == this.m_type || type.IsSubclassOf(this.m_type);
			}
			return !this.m_triggerOnSubclass && loggingEvent.ExceptionObject != null && loggingEvent.ExceptionObject.GetType() == this.m_type;
		}

		/// <summary>
		/// The type that causes the trigger to fire.
		/// </summary>
		// Token: 0x0400016C RID: 364
		private Type m_type;

		/// <summary>
		/// Causes subclasses of <see cref="P:log4net.Core.ExceptionEvaluator.ExceptionType" /> to cause the trigger to fire.
		/// </summary>
		// Token: 0x0400016D RID: 365
		private bool m_triggerOnSubclass;
	}
}
