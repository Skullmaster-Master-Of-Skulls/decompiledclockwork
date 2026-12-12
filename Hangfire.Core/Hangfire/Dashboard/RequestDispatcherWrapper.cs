using System;
using System.Threading.Tasks;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000AC RID: 172
	[Obsolete("Use IDashboardDispatcher-based dispatchers instead. Will be removed in 2.0.0.")]
	public class RequestDispatcherWrapper : IDashboardDispatcher
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x0000B748 File Offset: 0x00009948
		public RequestDispatcherWrapper([NotNull] IRequestDispatcher dispatcher)
		{
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			this._dispatcher = dispatcher;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000B768 File Offset: 0x00009968
		public Task Dispatch(DashboardContext context)
		{
			return this._dispatcher.Dispatch(RequestDispatcherContext.FromDashboardContext(context));
		}

		// Token: 0x04000178 RID: 376
		private readonly IRequestDispatcher _dispatcher;
	}
}
