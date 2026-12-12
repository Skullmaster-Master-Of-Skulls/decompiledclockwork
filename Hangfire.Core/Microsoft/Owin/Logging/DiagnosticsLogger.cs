using System;
using System.Diagnostics;

namespace Microsoft.Owin.Logging
{
	// Token: 0x0200017B RID: 379
	internal class DiagnosticsLogger : ILogger
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x00022320 File Offset: 0x00020520
		public DiagnosticsLogger(TraceSource traceSource)
		{
			this._traceSource = traceSource;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00022330 File Offset: 0x00020530
		public bool WriteCore(TraceEventType eventType, int eventId, object state, Exception exception, Func<object, Exception, string> formatter)
		{
			if (!this._traceSource.Switch.ShouldTrace(eventType))
			{
				return false;
			}
			if (formatter != null)
			{
				this._traceSource.TraceEvent(eventType, eventId, formatter(state, exception));
			}
			return true;
		}

		// Token: 0x04000339 RID: 825
		private readonly TraceSource _traceSource;
	}
}
