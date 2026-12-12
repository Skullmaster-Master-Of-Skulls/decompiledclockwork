using System;
using NLog.Config;

namespace NLog.Internal
{
	/// <summary>
	/// Allows components to request stack trace information to be provided in the <see cref="T:NLog.LogEventInfo" />.
	/// </summary>
	// Token: 0x02000095 RID: 149
	public interface IUsesStackTrace
	{
		/// <summary>
		/// Gets the level of stack trace information required by the implementing class.
		/// </summary>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060004C4 RID: 1220
		StackTraceUsage StackTraceUsage { get; }
	}
}
