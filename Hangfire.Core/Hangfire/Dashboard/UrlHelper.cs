using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Microsoft.Owin;

namespace Hangfire.Dashboard
{
	// Token: 0x020000CE RID: 206
	public class UrlHelper
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x0000ED9C File Offset: 0x0000CF9C
		[Obsolete("Please use UrlHelper(DashboardContext) instead. Will be removed in 2.0.0.")]
		public UrlHelper([NotNull] IDictionary<string, object> owinEnvironment)
		{
			if (owinEnvironment == null)
			{
				throw new ArgumentNullException("owinEnvironment");
			}
			this._owinContext = new OwinContext(owinEnvironment);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000EDC4 File Offset: 0x0000CFC4
		public UrlHelper([NotNull] DashboardContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this._context = context;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000EDE4 File Offset: 0x0000CFE4
		public string To(string relativePath)
		{
			OwinContext owinContext = this._owinContext;
			return ((owinContext != null) ? owinContext.Request.PathBase.Value : null) ?? (this._context.Request.PathBase + relativePath);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0000EE38 File Offset: 0x0000D038
		public string Home()
		{
			return this.To("/");
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0000EE48 File Offset: 0x0000D048
		public string JobDetails(string jobId)
		{
			return this.To("/jobs/details/" + jobId);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0000EE5C File Offset: 0x0000D05C
		public string LinkToQueues()
		{
			return this.To("/jobs/enqueued");
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000EE6C File Offset: 0x0000D06C
		public string Queue(string queue)
		{
			return this.To("/jobs/enqueued/" + queue);
		}

		// Token: 0x040001E9 RID: 489
		private readonly OwinContext _owinContext;

		// Token: 0x040001EA RID: 490
		private readonly DashboardContext _context;
	}
}
