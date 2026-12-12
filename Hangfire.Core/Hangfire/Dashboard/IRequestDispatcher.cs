using System;
using System.Threading.Tasks;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C7 RID: 199
	[Obsolete("Use the `IDashboardDispatcher` interface instead. Will be removed in 2.0.0.")]
	public interface IRequestDispatcher
	{
		// Token: 0x0600052B RID: 1323
		Task Dispatch(RequestDispatcherContext context);
	}
}
