using System;

namespace NLog.Targets
{
	/// <summary>
	/// Action that should be taken if the message is greater than
	/// the max message size allowed by the Event Log.
	/// </summary>
	// Token: 0x02000159 RID: 345
	public enum EventLogTargetOverflowAction
	{
		/// <summary>
		/// Truncate the message before writing to the Event Log.
		/// </summary>
		// Token: 0x04000338 RID: 824
		Truncate,
		/// <summary>
		/// Split the message and write multiple entries to the Event Log.
		/// </summary>
		// Token: 0x04000339 RID: 825
		Split,
		/// <summary>
		/// Discard of the message. It will not be written to the Event Log.
		/// </summary>
		// Token: 0x0400033A RID: 826
		Discard
	}
}
