using System;
using System.Collections.Generic;
using Microsoft.Owin;

namespace Hangfire.Dashboard
{
	// Token: 0x020000BA RID: 186
	public class LocalRequestsOnlyAuthorizationFilter : IDashboardAuthorizationFilter, IAuthorizationFilter
	{
		// Token: 0x060004D4 RID: 1236 RVA: 0x0000C198 File Offset: 0x0000A398
		public bool Authorize(DashboardContext context)
		{
			return !string.IsNullOrEmpty(context.Request.RemoteIpAddress) && (context.Request.RemoteIpAddress == "127.0.0.1" || context.Request.RemoteIpAddress == "::1" || context.Request.RemoteIpAddress == context.Request.LocalIpAddress);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000C21C File Offset: 0x0000A41C
		public bool Authorize(IDictionary<string, object> owinEnvironment)
		{
			OwinContext owinContext = new OwinContext(owinEnvironment);
			return !string.IsNullOrEmpty(owinContext.Request.RemoteIpAddress) && (owinContext.Request.RemoteIpAddress == "127.0.0.1" || owinContext.Request.RemoteIpAddress == "::1" || owinContext.Request.RemoteIpAddress == owinContext.Request.LocalIpAddress);
		}
	}
}
