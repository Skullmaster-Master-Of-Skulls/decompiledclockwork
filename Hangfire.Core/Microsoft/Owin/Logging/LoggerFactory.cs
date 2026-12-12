using System;

namespace Microsoft.Owin.Logging
{
	// Token: 0x0200016C RID: 364
	internal static class LoggerFactory
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00020AC0 File Offset: 0x0001ECC0
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00020AC8 File Offset: 0x0001ECC8
		public static ILoggerFactory Default { get; set; } = new DiagnosticsLoggerFactory();
	}
}
