using System;
using System.Threading.Tasks;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A7 RID: 167
	public interface IDashboardDispatcher
	{
		// Token: 0x06000495 RID: 1173
		Task Dispatch([NotNull] DashboardContext context);
	}
}
