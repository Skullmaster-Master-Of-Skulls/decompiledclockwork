using System;
using System.Diagnostics;

namespace Microsoft.Owin.Logging
{
	// Token: 0x02000166 RID: 358
	internal interface ILogger
	{
		// Token: 0x060009DE RID: 2526
		bool WriteCore(TraceEventType eventType, int eventId, object state, Exception exception, Func<object, Exception, string> formatter);
	}
}
