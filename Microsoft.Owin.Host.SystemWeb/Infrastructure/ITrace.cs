using System;
using System.Diagnostics;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x02000014 RID: 20
	internal interface ITrace
	{
		// Token: 0x0600009E RID: 158
		void Write(TraceEventType eventType, string format, params object[] args);
	}
}
