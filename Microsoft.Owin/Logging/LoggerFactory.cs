using System;

namespace Microsoft.Owin.Logging
{
	/// <summary>
	/// Provides a default ILoggerFactory.
	/// </summary>
	// Token: 0x02000042 RID: 66
	public static class LoggerFactory
	{
		/// <summary>
		/// Provides a default ILoggerFactory based on System.Diagnostics.TraceSorce.
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00006C7A File Offset: 0x00004E7A
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00006C81 File Offset: 0x00004E81
		public static ILoggerFactory Default { get; set; } = new DiagnosticsLoggerFactory();
	}
}
