using System;
using System.Collections.Generic;

namespace Hangfire.SqlServer
{
	// Token: 0x02000020 RID: 32
	public interface IPersistentJobQueueMonitoringApi
	{
		// Token: 0x060000A9 RID: 169
		IEnumerable<string> GetQueues();

		// Token: 0x060000AA RID: 170
		IEnumerable<int> GetEnqueuedJobIds(string queue, int from, int perPage);

		// Token: 0x060000AB RID: 171
		IEnumerable<int> GetFetchedJobIds(string queue, int from, int perPage);

		// Token: 0x060000AC RID: 172
		EnqueuedAndFetchedCountDto GetEnqueuedAndFetchedCount(string queue);
	}
}
