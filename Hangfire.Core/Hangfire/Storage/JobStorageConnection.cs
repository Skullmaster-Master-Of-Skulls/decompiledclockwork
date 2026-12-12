using System;
using System.Collections.Generic;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Server;

namespace Hangfire.Storage
{
	// Token: 0x02000041 RID: 65
	public abstract class JobStorageConnection : IStorageConnection, IDisposable
	{
		// Token: 0x060001FB RID: 507 RVA: 0x0000710C File Offset: 0x0000530C
		public virtual void Dispose()
		{
		}

		// Token: 0x060001FC RID: 508
		public abstract IWriteOnlyTransaction CreateWriteTransaction();

		// Token: 0x060001FD RID: 509
		public abstract IDisposable AcquireDistributedLock(string resource, TimeSpan timeout);

		// Token: 0x060001FE RID: 510
		public abstract string CreateExpiredJob(Job job, IDictionary<string, string> parameters, DateTime createdAt, TimeSpan expireIn);

		// Token: 0x060001FF RID: 511
		public abstract IFetchedJob FetchNextJob(string[] queues, CancellationToken cancellationToken);

		// Token: 0x06000200 RID: 512
		public abstract void SetJobParameter(string id, string name, string value);

		// Token: 0x06000201 RID: 513
		public abstract string GetJobParameter(string id, string name);

		// Token: 0x06000202 RID: 514
		public abstract JobData GetJobData(string jobId);

		// Token: 0x06000203 RID: 515
		public abstract StateData GetStateData(string jobId);

		// Token: 0x06000204 RID: 516
		public abstract void AnnounceServer(string serverId, ServerContext context);

		// Token: 0x06000205 RID: 517
		public abstract void RemoveServer(string serverId);

		// Token: 0x06000206 RID: 518
		public abstract void Heartbeat(string serverId);

		// Token: 0x06000207 RID: 519
		public abstract int RemoveTimedOutServers(TimeSpan timeOut);

		// Token: 0x06000208 RID: 520
		public abstract HashSet<string> GetAllItemsFromSet(string key);

		// Token: 0x06000209 RID: 521
		public abstract string GetFirstByLowestScoreFromSet(string key, double fromScore, double toScore);

		// Token: 0x0600020A RID: 522 RVA: 0x00007110 File Offset: 0x00005310
		public virtual long GetSetCount([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00007118 File Offset: 0x00005318
		public virtual List<string> GetRangeFromSet([NotNull] string key, int startingFrom, int endingAt)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00007120 File Offset: 0x00005320
		public virtual TimeSpan GetSetTtl([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600020D RID: 525
		public abstract void SetRangeInHash(string key, IEnumerable<KeyValuePair<string, string>> keyValuePairs);

		// Token: 0x0600020E RID: 526
		public abstract Dictionary<string, string> GetAllEntriesFromHash(string key);

		// Token: 0x0600020F RID: 527 RVA: 0x00007128 File Offset: 0x00005328
		public virtual string GetValueFromHash([NotNull] string key, [NotNull] string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00007130 File Offset: 0x00005330
		public virtual long GetHashCount([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00007138 File Offset: 0x00005338
		public virtual TimeSpan GetHashTtl([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00007140 File Offset: 0x00005340
		public virtual long GetListCount([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00007148 File Offset: 0x00005348
		public virtual List<string> GetAllItemsFromList([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00007150 File Offset: 0x00005350
		public virtual List<string> GetRangeFromList([NotNull] string key, int startingFrom, int endingAt)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00007158 File Offset: 0x00005358
		public virtual TimeSpan GetListTtl([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00007160 File Offset: 0x00005360
		public virtual long GetCounter([NotNull] string key)
		{
			throw new NotSupportedException();
		}
	}
}
