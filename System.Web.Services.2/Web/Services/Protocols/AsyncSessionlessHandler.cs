using System;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000127 RID: 295
	internal class AsyncSessionlessHandler : SyncSessionlessHandler, IHttpAsyncHandler, IHttpHandler
	{
		// Token: 0x060009FB RID: 2555 RVA: 0x00045082 File Offset: 0x00043282
		internal AsyncSessionlessHandler(ServerProtocol protocol)
			: base(protocol)
		{
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0004508C File Offset: 0x0004328C
		public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback callback, object asyncState)
		{
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "BeginProcessRequest", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter("IHttpAsyncHandler.BeginProcessRequest", traceMethod, Tracing.Details(context.Request));
			}
			IAsyncResult asyncResult = base.BeginCoreProcessRequest(callback, asyncState);
			if (Tracing.On)
			{
				Tracing.Exit("IHttpAsyncHandler.BeginProcessRequest", traceMethod);
			}
			return asyncResult;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000450F0 File Offset: 0x000432F0
		public void EndProcessRequest(IAsyncResult asyncResult)
		{
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "EndProcessRequest", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter("IHttpAsyncHandler.EndProcessRequest", traceMethod);
			}
			base.EndCoreProcessRequest(asyncResult);
			if (Tracing.On)
			{
				Tracing.Exit("IHttpAsyncHandler.EndProcessRequest", traceMethod);
			}
		}
	}
}
