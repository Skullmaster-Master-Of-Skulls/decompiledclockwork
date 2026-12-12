using System;

namespace Hangfire.Server
{
	// Token: 0x02000086 RID: 134
	public interface IBackgroundJobPerformer
	{
		// Token: 0x0600040E RID: 1038
		object Perform(PerformContext context);
	}
}
