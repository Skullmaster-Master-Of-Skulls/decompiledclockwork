using System;

namespace System.Diagnostics
{
	/// <summary>Specifies what messages to output for the <see cref="T:System.Diagnostics.Debug" />, <see cref="T:System.Diagnostics.Trace" /> and <see cref="T:System.Diagnostics.TraceSwitch" /> classes.</summary>
	// Token: 0x020004B0 RID: 1200
	public enum TraceLevel
	{
		/// <summary>Output no tracing and debugging messages.</summary>
		// Token: 0x040026CC RID: 9932
		Off,
		/// <summary>Output error-handling messages.</summary>
		// Token: 0x040026CD RID: 9933
		Error,
		/// <summary>Output warnings and error-handling messages.</summary>
		// Token: 0x040026CE RID: 9934
		Warning,
		/// <summary>Output informational messages, warnings, and error-handling messages.</summary>
		// Token: 0x040026CF RID: 9935
		Info,
		/// <summary>Output all debugging and tracing messages.</summary>
		// Token: 0x040026D0 RID: 9936
		Verbose
	}
}
