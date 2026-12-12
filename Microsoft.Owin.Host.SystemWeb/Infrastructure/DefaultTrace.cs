using System;
using System.Diagnostics;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x02000015 RID: 21
	internal class DefaultTrace : ITrace
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00004978 File Offset: 0x00002B78
		public DefaultTrace(TraceSource traceSource)
		{
			this._traceSource = traceSource;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004987 File Offset: 0x00002B87
		public void Write(TraceEventType eventType, string format, params object[] args)
		{
			this._traceSource.TraceEvent(eventType, 0, format, args);
		}

		// Token: 0x0400004B RID: 75
		private readonly TraceSource _traceSource;
	}
}
