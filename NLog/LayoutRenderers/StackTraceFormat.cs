using System;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Format of the ${stacktrace} layout renderer output.
	/// </summary>
	// Token: 0x020000F0 RID: 240
	public enum StackTraceFormat
	{
		/// <summary>
		/// Raw format (multiline - as returned by StackFrame.ToString() method).
		/// </summary>
		// Token: 0x040001F6 RID: 502
		Raw,
		/// <summary>
		/// Flat format (class and method names displayed in a single line).
		/// </summary>
		// Token: 0x040001F7 RID: 503
		Flat,
		/// <summary>
		/// Detailed flat format (method signatures displayed in a single line).
		/// </summary>
		// Token: 0x040001F8 RID: 504
		DetailedFlat
	}
}
