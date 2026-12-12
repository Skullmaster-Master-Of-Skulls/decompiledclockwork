using System;
using System.Diagnostics;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x0200001A RID: 26
	internal static class TraceExtensions
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00004B20 File Offset: 0x00002D20
		public static void WriteError(this ITrace trace, string message, Exception error)
		{
			trace.Write(TraceEventType.Error, "{0}\r\n{1}", new object[] { message, error });
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004B4C File Offset: 0x00002D4C
		public static void WriteWarning(this ITrace trace, string message, Exception error)
		{
			trace.Write(TraceEventType.Warning, "{0}\r\n{1}", new object[] { message, error });
		}
	}
}
