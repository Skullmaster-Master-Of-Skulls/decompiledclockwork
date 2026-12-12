using System;
using Hangfire.Annotations;

namespace Hangfire.SqlServer
{
	// Token: 0x0200002A RID: 42
	internal class SqlServerJobQueueProvider : IPersistentJobQueueProvider
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00005E74 File Offset: 0x00004074
		public SqlServerJobQueueProvider([NotNull] SqlServerStorage storage, [NotNull] SqlServerStorageOptions options)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._jobQueue = new SqlServerJobQueue(storage, options);
			this._monitoringApi = new SqlServerJobQueueMonitoringApi(storage);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005EC8 File Offset: 0x000040C8
		public IPersistentJobQueue GetJobQueue()
		{
			return this._jobQueue;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005ED0 File Offset: 0x000040D0
		public IPersistentJobQueueMonitoringApi GetJobQueueMonitoringApi()
		{
			return this._monitoringApi;
		}

		// Token: 0x04000075 RID: 117
		private readonly IPersistentJobQueue _jobQueue;

		// Token: 0x04000076 RID: 118
		private readonly IPersistentJobQueueMonitoringApi _monitoringApi;
	}
}
