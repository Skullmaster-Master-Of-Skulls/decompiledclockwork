using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hangfire.Dashboard
{
	// Token: 0x020000AF RID: 175
	internal class BatchCommandDispatcher : IDashboardDispatcher
	{
		// Token: 0x060004AD RID: 1197 RVA: 0x0000B7D0 File Offset: 0x000099D0
		public BatchCommandDispatcher(Action<DashboardContext, string> command)
		{
			this._command = command;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0000B7E0 File Offset: 0x000099E0
		[Obsolete("Use the `BatchCommandDispatcher(Action<DashboardContext>, string)` instead. Will be removed in 2.0.0.")]
		public BatchCommandDispatcher(Action<RequestDispatcherContext, string> command)
		{
			this._command = delegate(DashboardContext context, string jobId)
			{
				command(RequestDispatcherContext.FromDashboardContext(context), jobId);
			};
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0000B818 File Offset: 0x00009A18
		public async Task Dispatch(DashboardContext context)
		{
			IList<string> list = await context.Request.GetFormValuesAsync("jobs[]");
			if (list.Count == 0)
			{
				context.Response.StatusCode = 422;
			}
			else
			{
				foreach (string text in list)
				{
					this._command(context, text);
				}
				context.Response.StatusCode = 204;
			}
		}

		// Token: 0x0400017A RID: 378
		private readonly Action<DashboardContext, string> _command;
	}
}
