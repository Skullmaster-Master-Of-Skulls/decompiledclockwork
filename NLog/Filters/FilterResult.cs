using System;

namespace NLog.Filters
{
	/// <summary>
	/// Filter result.
	/// </summary>
	// Token: 0x0200005F RID: 95
	public enum FilterResult
	{
		/// <summary>
		/// The filter doesn't want to decide whether to log or discard the message.
		/// </summary>
		// Token: 0x040000BF RID: 191
		Neutral,
		/// <summary>
		/// The message should be logged.
		/// </summary>
		// Token: 0x040000C0 RID: 192
		Log,
		/// <summary>
		/// The message should not be logged.
		/// </summary>
		// Token: 0x040000C1 RID: 193
		Ignore,
		/// <summary>
		/// The message should be logged and processing should be finished.
		/// </summary>
		// Token: 0x040000C2 RID: 194
		LogFinal,
		/// <summary>
		/// The message should not be logged and processing should be finished.
		/// </summary>
		// Token: 0x040000C3 RID: 195
		IgnoreFinal
	}
}
