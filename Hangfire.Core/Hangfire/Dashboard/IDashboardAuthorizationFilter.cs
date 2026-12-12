using System;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A6 RID: 166
	public interface IDashboardAuthorizationFilter
	{
		// Token: 0x06000494 RID: 1172
		bool Authorize([NotNull] DashboardContext context);
	}
}
