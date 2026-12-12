using System;

namespace NLog.Config
{
	/// <summary>
	/// Value indicating how stack trace should be captured when processing the log event.
	/// </summary>
	// Token: 0x02000059 RID: 89
	public enum StackTraceUsage
	{
		/// <summary>
		/// Stack trace should not be captured.
		/// </summary>
		// Token: 0x040000AD RID: 173
		None,
		/// <summary>
		/// Stack trace should be captured without source-level information.
		/// </summary>
		// Token: 0x040000AE RID: 174
		WithoutSource,
		/// <summary>
		/// Stack trace should be captured including source-level information such as line numbers.
		/// </summary>
		// Token: 0x040000AF RID: 175
		WithSource,
		/// <summary>
		/// Capture maximum amount of the stack trace information supported on the platform.
		/// </summary>
		// Token: 0x040000B0 RID: 176
		Max = 2
	}
}
