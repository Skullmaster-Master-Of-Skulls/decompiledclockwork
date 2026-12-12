using System;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// A fixed size rolling buffer of logging events.
	/// </summary>
	/// <remarks>
	/// <para>
	/// An array backed fixed size leaky bucket.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000F6 RID: 246
	public class CyclicBuffer
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="maxSize">The maximum number of logging events in the buffer.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.CyclicBuffer" /> class with 
		/// the specified maximum number of buffered logging events.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="maxSize" /> argument is not a positive integer.</exception>
		// Token: 0x060006E7 RID: 1767 RVA: 0x00015E18 File Offset: 0x00014018
		public CyclicBuffer(int maxSize)
		{
			if (maxSize < 1)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("maxSize", maxSize, "Parameter: maxSize, Value: [" + maxSize + "] out of range. Non zero positive integer required");
			}
			this.m_maxSize = maxSize;
			this.m_events = new LoggingEvent[maxSize];
			this.m_first = 0;
			this.m_last = 0;
			this.m_numElems = 0;
		}

		/// <summary>
		/// Appends a <paramref name="loggingEvent" /> to the buffer.
		/// </summary>
		/// <param name="loggingEvent">The event to append to the buffer.</param>
		/// <returns>The event discarded from the buffer, if the buffer is full, otherwise <c>null</c>.</returns>
		/// <remarks>
		/// <para>
		/// Append an event to the buffer. If the buffer still contains free space then
		/// <c>null</c> is returned. If the buffer is full then an event will be dropped
		/// to make space for the new event, the event dropped is returned.
		/// </para>
		/// </remarks>
		// Token: 0x060006E8 RID: 1768 RVA: 0x00015E80 File Offset: 0x00014080
		public LoggingEvent Append(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			LoggingEvent loggingEvent3;
			lock (this)
			{
				LoggingEvent loggingEvent2 = this.m_events[this.m_last];
				this.m_events[this.m_last] = loggingEvent;
				if (++this.m_last == this.m_maxSize)
				{
					this.m_last = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					this.m_numElems++;
				}
				else if (++this.m_first == this.m_maxSize)
				{
					this.m_first = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					loggingEvent3 = null;
				}
				else
				{
					loggingEvent3 = loggingEvent2;
				}
			}
			return loggingEvent3;
		}

		/// <summary>
		/// Get and remove the oldest event in the buffer.
		/// </summary>
		/// <returns>The oldest logging event in the buffer</returns>
		/// <remarks>
		/// <para>
		/// Gets the oldest (first) logging event in the buffer and removes it 
		/// from the buffer.
		/// </para>
		/// </remarks>
		// Token: 0x060006E9 RID: 1769 RVA: 0x00015F58 File Offset: 0x00014158
		public LoggingEvent PopOldest()
		{
			LoggingEvent loggingEvent2;
			lock (this)
			{
				LoggingEvent loggingEvent = null;
				if (this.m_numElems > 0)
				{
					this.m_numElems--;
					loggingEvent = this.m_events[this.m_first];
					this.m_events[this.m_first] = null;
					if (++this.m_first == this.m_maxSize)
					{
						this.m_first = 0;
					}
				}
				loggingEvent2 = loggingEvent;
			}
			return loggingEvent2;
		}

		/// <summary>
		/// Pops all the logging events from the buffer into an array.
		/// </summary>
		/// <returns>An array of all the logging events in the buffer.</returns>
		/// <remarks>
		/// <para>
		/// Get all the events in the buffer and clear the buffer.
		/// </para>
		/// </remarks>
		// Token: 0x060006EA RID: 1770 RVA: 0x00015FE8 File Offset: 0x000141E8
		public LoggingEvent[] PopAll()
		{
			LoggingEvent[] array2;
			lock (this)
			{
				LoggingEvent[] array = new LoggingEvent[this.m_numElems];
				if (this.m_numElems > 0)
				{
					if (this.m_first < this.m_last)
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_numElems);
					}
					else
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_maxSize - this.m_first);
						Array.Copy(this.m_events, 0, array, this.m_maxSize - this.m_first, this.m_last);
					}
				}
				this.Clear();
				array2 = array;
			}
			return array2;
		}

		/// <summary>
		/// Clear the buffer
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clear the buffer of all events. The events in the buffer are lost.
		/// </para>
		/// </remarks>
		// Token: 0x060006EB RID: 1771 RVA: 0x000160A4 File Offset: 0x000142A4
		public void Clear()
		{
			lock (this)
			{
				Array.Clear(this.m_events, 0, this.m_events.Length);
				this.m_first = 0;
				this.m_last = 0;
				this.m_numElems = 0;
			}
		}

		/// <summary>
		/// Gets the <paramref name="i" />th oldest event currently in the buffer.
		/// </summary>
		/// <value>The <paramref name="i" />th oldest event currently in the buffer.</value>
		/// <remarks>
		/// <para>
		/// If <paramref name="i" /> is outside the range 0 to the number of events
		/// currently in the buffer, then <c>null</c> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x1700016A RID: 362
		public LoggingEvent this[int i]
		{
			get
			{
				LoggingEvent loggingEvent;
				lock (this)
				{
					if (i < 0 || i >= this.m_numElems)
					{
						loggingEvent = null;
					}
					else
					{
						loggingEvent = this.m_events[(this.m_first + i) % this.m_maxSize];
					}
				}
				return loggingEvent;
			}
		}

		/// <summary>
		/// Gets the maximum size of the buffer.
		/// </summary>
		/// <value>The maximum size of the buffer.</value>
		/// <remarks>
		/// <para>
		/// Gets the maximum size of the buffer
		/// </para>
		/// </remarks>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00016164 File Offset: 0x00014364
		public int MaxSize
		{
			get
			{
				int maxSize;
				lock (this)
				{
					maxSize = this.m_maxSize;
				}
				return maxSize;
			}
		}

		/// <summary>
		/// Gets the number of logging events in the buffer.
		/// </summary>
		/// <value>The number of logging events in the buffer.</value>
		/// <remarks>
		/// <para>
		/// This number is guaranteed to be in the range 0 to <see cref="P:log4net.Util.CyclicBuffer.MaxSize" />
		/// (inclusive).
		/// </para>
		/// </remarks>
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x000161A4 File Offset: 0x000143A4
		public int Length
		{
			get
			{
				int numElems;
				lock (this)
				{
					numElems = this.m_numElems;
				}
				return numElems;
			}
		}

		// Token: 0x040002A6 RID: 678
		private LoggingEvent[] m_events;

		// Token: 0x040002A7 RID: 679
		private int m_first;

		// Token: 0x040002A8 RID: 680
		private int m_last;

		// Token: 0x040002A9 RID: 681
		private int m_numElems;

		// Token: 0x040002AA RID: 682
		private int m_maxSize;
	}
}
