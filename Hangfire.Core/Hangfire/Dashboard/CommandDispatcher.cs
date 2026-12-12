using System;
using System.Threading.Tasks;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B1 RID: 177
	internal class CommandDispatcher : IDashboardDispatcher
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x0000B8E0 File Offset: 0x00009AE0
		public CommandDispatcher(Func<DashboardContext, bool> command)
		{
			this._command = command;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0000B8F0 File Offset: 0x00009AF0
		[Obsolete("Use the `CommandDispatcher(Func<DashboardContext, bool>)` ctor instead. Will be removed in 2.0.0.")]
		public CommandDispatcher(Func<RequestDispatcherContext, bool> command)
		{
			this._command = (DashboardContext context) => command(RequestDispatcherContext.FromDashboardContext(context));
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000B928 File Offset: 0x00009B28
		public Task Dispatch(DashboardContext context)
		{
			DashboardRequest request = context.Request;
			DashboardResponse response = context.Response;
			if (!"POST".Equals(request.Method, StringComparison.OrdinalIgnoreCase))
			{
				response.StatusCode = 405;
				return Task.FromResult<bool>(false);
			}
			if (this._command(context))
			{
				response.StatusCode = 204;
			}
			else
			{
				response.StatusCode = 422;
			}
			return Task.FromResult<bool>(true);
		}

		// Token: 0x0400017E RID: 382
		private readonly Func<DashboardContext, bool> _command;
	}
}
