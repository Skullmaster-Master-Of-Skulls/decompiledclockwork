using System;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000125 RID: 293
	internal class SyncSessionlessHandler : WebServiceHandler, IHttpHandler
	{
		// Token: 0x060009F7 RID: 2551 RVA: 0x0004501A File Offset: 0x0004321A
		internal SyncSessionlessHandler(ServerProtocol protocol)
			: base(protocol)
		{
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00007222 File Offset: 0x00005422
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00045024 File Offset: 0x00043224
		public void ProcessRequest(HttpContext context)
		{
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "ProcessRequest", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter("IHttpHandler.ProcessRequest", traceMethod, Tracing.Details(context.Request));
			}
			base.CoreProcessRequest();
			if (Tracing.On)
			{
				Tracing.Exit("IHttpHandler.ProcessRequest", traceMethod);
			}
		}
	}
}
