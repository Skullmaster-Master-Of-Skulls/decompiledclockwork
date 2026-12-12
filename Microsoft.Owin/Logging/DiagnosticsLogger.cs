using System;
using System.Diagnostics;

namespace Microsoft.Owin.Logging
{
	// Token: 0x02000051 RID: 81
	internal class DiagnosticsLogger : ILogger
	{
		// Token: 0x060002B1 RID: 689 RVA: 0x00008763 File Offset: 0x00006963
		public DiagnosticsLogger(TraceSource traceSource)
		{
			this._traceSource = traceSource;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00008772 File Offset: 0x00006972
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

		// Token: 0x040000D0 RID: 208
		private readonly TraceSource _traceSource;
	}
}
