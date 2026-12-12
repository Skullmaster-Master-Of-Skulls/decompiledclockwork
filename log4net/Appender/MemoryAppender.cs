using System;
using System.Collections;
using log4net.Core;

namespace log4net.Appender
{
	/// <summary>
	/// Stores logging events in an array.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The memory appender stores all the logging events
	/// that are appended in an in-memory array.
	/// </para>
	/// <para>
	/// Use the <see cref="M:PopAllEvents()" /> method to get
	/// and clear the current list of events that have been appended.
	/// </para>
	/// <para>
	/// Use the <see cref="M:GetEvents()" /> method to get the current
	/// list of events that have been appended.  Note there is a
	/// race-condition when calling <see cref="M:GetEvents()" /> and
	/// <see cref="M:Clear()" /> in pairs, you better use <see mref="M:PopAllEvents()" /> in that case.
	/// </para>
	/// <para>
	/// Use the <see cref="M:Clear()" /> method to clear the
	/// current list of events.  Note there is a
	/// race-condition when calling <see cref="M:GetEvents()" /> and
	/// <see cref="M:Clear()" /> in pairs, you better use <see mref="M:PopAllEvents()" /> in that case.
	/// </para>
	/// </remarks>
	/// <author>Julian Biddle</author>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000031 RID: 49
	public class MemoryAppender : AppenderSkeleton
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.MemoryAppender" /> class.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor.
		/// </para>
		/// </remarks>
		// Token: 0x060001BC RID: 444 RVA: 0x00005FAA File Offset: 0x000041AA
		public MemoryAppender()
		{
			this.m_eventsList = new ArrayList();
		}

		/// <summary>
		/// Gets the events that have been logged.
		/// </summary>
		/// <returns>The events that have been logged</returns>
		/// <remarks>
		/// <para>
		/// Gets the events that have been logged.
		/// </para>
		/// </remarks>
		// Token: 0x060001BD RID: 445 RVA: 0x00005FC8 File Offset: 0x000041C8
		public virtual LoggingEvent[] GetEvents()
		{
			LoggingEvent[] array;
			lock (this.m_eventsList.SyncRoot)
			{
				array = (LoggingEvent[])this.m_eventsList.ToArray(typeof(LoggingEvent));
			}
			return array;
		}

		/// <summary>
		/// Gets or sets a value indicating whether only part of the logging event 
		/// data should be fixed.
		/// </summary>
		/// <value>
		/// <c>true</c> if the appender should only fix part of the logging event 
		/// data, otherwise <c>false</c>. The default is <c>false</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// Setting this property to <c>true</c> will cause only part of the event 
		/// data to be fixed and stored in the appender, hereby improving performance. 
		/// </para>
		/// <para>
		/// See <see cref="M:LoggingEvent.FixVolatileData(bool)" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00006024 File Offset: 0x00004224
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00006033 File Offset: 0x00004233
		[Obsolete("Use Fix property")]
		public virtual bool OnlyFixPartialEventData
		{
			get
			{
				return this.Fix == FixFlags.Partial;
			}
			set
			{
				if (value)
				{
					this.Fix = FixFlags.Partial;
					return;
				}
				this.Fix = FixFlags.All;
			}
		}

		/// <summary>
		/// Gets or sets the fields that will be fixed in the event
		/// </summary>
		/// <remarks>
		/// <para>
		/// The logging event needs to have certain thread specific values 
		/// captured before it can be buffered. See <see cref="P:log4net.Core.LoggingEvent.Fix" />
		/// for details.
		/// </para>
		/// </remarks>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000604F File Offset: 0x0000424F
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00006057 File Offset: 0x00004257
		public virtual FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.m_fixFlags = value;
			}
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent)" /> method. 
		/// </summary>
		/// <param name="loggingEvent">the event to log</param>
		/// <remarks>
		/// <para>Stores the <paramref name="loggingEvent" /> in the events list.</para>
		/// </remarks>
		// Token: 0x060001C2 RID: 450 RVA: 0x00006060 File Offset: 0x00004260
		protected override void Append(LoggingEvent loggingEvent)
		{
			loggingEvent.Fix = this.Fix;
			lock (this.m_eventsList.SyncRoot)
			{
				this.m_eventsList.Add(loggingEvent);
			}
		}

		/// <summary>
		/// Clear the list of events
		/// </summary>
		/// <remarks>
		/// Clear the list of events
		/// </remarks>
		// Token: 0x060001C3 RID: 451 RVA: 0x000060B8 File Offset: 0x000042B8
		public virtual void Clear()
		{
			lock (this.m_eventsList.SyncRoot)
			{
				this.m_eventsList.Clear();
			}
		}

		/// <summary>
		/// Gets the events that have been logged and clears the list of events.
		/// </summary>
		/// <returns>The events that have been logged</returns>
		/// <remarks>
		/// <para>
		/// Gets the events that have been logged and clears the list of events.
		/// </para>
		/// </remarks>
		// Token: 0x060001C4 RID: 452 RVA: 0x00006104 File Offset: 0x00004304
		public virtual LoggingEvent[] PopAllEvents()
		{
			LoggingEvent[] array2;
			lock (this.m_eventsList.SyncRoot)
			{
				LoggingEvent[] array = (LoggingEvent[])this.m_eventsList.ToArray(typeof(LoggingEvent));
				this.m_eventsList.Clear();
				array2 = array;
			}
			return array2;
		}

		/// <summary>
		/// The list of events that have been appended.
		/// </summary>
		// Token: 0x040000C7 RID: 199
		protected ArrayList m_eventsList;

		/// <summary>
		/// Value indicating which fields in the event should be fixed
		/// </summary>
		/// <remarks>
		/// By default all fields are fixed
		/// </remarks>
		// Token: 0x040000C8 RID: 200
		protected FixFlags m_fixFlags = FixFlags.All;
	}
}
