using System;

namespace NLog.Common
{
	/// <summary>
	/// Represents the logging event with asynchronous continuation.
	/// </summary>
	// Token: 0x02000026 RID: 38
	public struct AsyncLogEventInfo
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Common.AsyncLogEventInfo" /> struct.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x06000066 RID: 102 RVA: 0x000029E2 File Offset: 0x00000BE2
		public AsyncLogEventInfo(LogEventInfo logEvent, AsyncContinuation continuation)
		{
			this = default(AsyncLogEventInfo);
			this.LogEvent = logEvent;
			this.Continuation = continuation;
		}

		/// <summary>
		/// Gets the log event.
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000029F9 File Offset: 0x00000BF9
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002A01 File Offset: 0x00000C01
		public LogEventInfo LogEvent { get; private set; }

		/// <summary>
		/// Gets the continuation.
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002A0A File Offset: 0x00000C0A
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002A12 File Offset: 0x00000C12
		public AsyncContinuation Continuation { get; internal set; }

		/// <summary>
		/// Implements the operator ==.
		/// </summary>
		/// <param name="eventInfo1">The event info1.</param>
		/// <param name="eventInfo2">The event info2.</param>
		/// <returns>The result of the operator.</returns>
		// Token: 0x0600006B RID: 107 RVA: 0x00002A1B File Offset: 0x00000C1B
		public static bool operator ==(AsyncLogEventInfo eventInfo1, AsyncLogEventInfo eventInfo2)
		{
			return object.ReferenceEquals(eventInfo1.Continuation, eventInfo2.Continuation) && object.ReferenceEquals(eventInfo1.LogEvent, eventInfo2.LogEvent);
		}

		/// <summary>
		/// Implements the operator ==.
		/// </summary>
		/// <param name="eventInfo1">The event info1.</param>
		/// <param name="eventInfo2">The event info2.</param>
		/// <returns>The result of the operator.</returns>
		// Token: 0x0600006C RID: 108 RVA: 0x00002A47 File Offset: 0x00000C47
		public static bool operator !=(AsyncLogEventInfo eventInfo1, AsyncLogEventInfo eventInfo2)
		{
			return !object.ReferenceEquals(eventInfo1.Continuation, eventInfo2.Continuation) || !object.ReferenceEquals(eventInfo1.LogEvent, eventInfo2.LogEvent);
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to this instance.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with this instance.</param>
		/// <returns>
		/// A value of <c>true</c> if the specified <see cref="T:System.Object" /> is equal to this instance; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600006D RID: 109 RVA: 0x00002A78 File Offset: 0x00000C78
		public override bool Equals(object obj)
		{
			AsyncLogEventInfo asyncLogEventInfo = (AsyncLogEventInfo)obj;
			return this == asyncLogEventInfo;
		}

		/// <summary>
		/// Returns a hash code for this instance.
		/// </summary>
		/// <returns>
		/// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
		/// </returns>
		// Token: 0x0600006E RID: 110 RVA: 0x00002A98 File Offset: 0x00000C98
		public override int GetHashCode()
		{
			return this.LogEvent.GetHashCode() ^ this.Continuation.GetHashCode();
		}
	}
}
