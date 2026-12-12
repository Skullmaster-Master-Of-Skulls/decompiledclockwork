using System;

namespace Hangfire.SqlServer
{
	// Token: 0x02000021 RID: 33
	public interface IPersistentJobQueueProvider
	{
		// Token: 0x060000AD RID: 173
		IPersistentJobQueue GetJobQueue();

		// Token: 0x060000AE RID: 174
		IPersistentJobQueueMonitoringApi GetJobQueueMonitoringApi();
	}
}
