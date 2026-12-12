using System;
using System.Collections.Generic;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Server;

namespace Hangfire.Storage
{
	// Token: 0x02000044 RID: 68
	public interface IStorageConnection : IDisposable
	{
		// Token: 0x06000246 RID: 582
		IWriteOnlyTransaction CreateWriteTransaction();

		// Token: 0x06000247 RID: 583
		IDisposable AcquireDistributedLock(string resource, TimeSpan timeout);

		// Token: 0x06000248 RID: 584
		string CreateExpiredJob(Job job, IDictionary<string, string> parameters, DateTime createdAt, TimeSpan expireIn);

		// Token: 0x06000249 RID: 585
		IFetchedJob FetchNextJob(string[] queues, CancellationToken cancellationToken);

		// Token: 0x0600024A RID: 586
		void SetJobParameter(string id, string name, string value);

		// Token: 0x0600024B RID: 587
		string GetJobParameter(string id, string name);

		// Token: 0x0600024C RID: 588
		[CanBeNull]
		JobData GetJobData([NotNull] string jobId);

		// Token: 0x0600024D RID: 589
		[CanBeNull]
		StateData GetStateData([NotNull] string jobId);

		// Token: 0x0600024E RID: 590
		void AnnounceServer(string serverId, ServerContext context);

		// Token: 0x0600024F RID: 591
		void RemoveServer(string serverId);

		// Token: 0x06000250 RID: 592
		void Heartbeat(string serverId);

		// Token: 0x06000251 RID: 593
		int RemoveTimedOutServers(TimeSpan timeOut);

		// Token: 0x06000252 RID: 594
		[NotNull]
		HashSet<string> GetAllItemsFromSet([NotNull] string key);

		// Token: 0x06000253 RID: 595
		string GetFirstByLowestScoreFromSet(string key, double fromScore, double toScore);

		// Token: 0x06000254 RID: 596
		void SetRangeInHash([NotNull] string key, [NotNull] IEnumerable<KeyValuePair<string, string>> keyValuePairs);

		// Token: 0x06000255 RID: 597
		[CanBeNull]
		Dictionary<string, string> GetAllEntriesFromHash([NotNull] string key);
	}
}
