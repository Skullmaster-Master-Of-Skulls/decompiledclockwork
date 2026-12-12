using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.States;

namespace Hangfire.Storage
{
	// Token: 0x02000042 RID: 66
	public abstract class JobStorageTransaction : IWriteOnlyTransaction, IDisposable
	{
		// Token: 0x06000218 RID: 536 RVA: 0x00007170 File Offset: 0x00005370
		public virtual void Dispose()
		{
		}

		// Token: 0x06000219 RID: 537
		public abstract void ExpireJob(string jobId, TimeSpan expireIn);

		// Token: 0x0600021A RID: 538
		public abstract void PersistJob(string jobId);

		// Token: 0x0600021B RID: 539
		public abstract void SetJobState(string jobId, IState state);

		// Token: 0x0600021C RID: 540
		public abstract void AddJobState(string jobId, IState state);

		// Token: 0x0600021D RID: 541
		public abstract void AddToQueue(string queue, string jobId);

		// Token: 0x0600021E RID: 542
		public abstract void IncrementCounter(string key);

		// Token: 0x0600021F RID: 543
		public abstract void IncrementCounter(string key, TimeSpan expireIn);

		// Token: 0x06000220 RID: 544
		public abstract void DecrementCounter(string key);

		// Token: 0x06000221 RID: 545
		public abstract void DecrementCounter(string key, TimeSpan expireIn);

		// Token: 0x06000222 RID: 546
		public abstract void AddToSet(string key, string value);

		// Token: 0x06000223 RID: 547
		public abstract void AddToSet(string key, string value, double score);

		// Token: 0x06000224 RID: 548
		public abstract void RemoveFromSet(string key, string value);

		// Token: 0x06000225 RID: 549
		public abstract void InsertToList(string key, string value);

		// Token: 0x06000226 RID: 550
		public abstract void RemoveFromList(string key, string value);

		// Token: 0x06000227 RID: 551
		public abstract void TrimList(string key, int keepStartingFrom, int keepEndingAt);

		// Token: 0x06000228 RID: 552
		public abstract void SetRangeInHash(string key, IEnumerable<KeyValuePair<string, string>> keyValuePairs);

		// Token: 0x06000229 RID: 553
		public abstract void RemoveHash(string key);

		// Token: 0x0600022A RID: 554
		public abstract void Commit();

		// Token: 0x0600022B RID: 555 RVA: 0x00007174 File Offset: 0x00005374
		public virtual void ExpireSet([NotNull] string key, TimeSpan expireIn)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000717C File Offset: 0x0000537C
		public virtual void ExpireList([NotNull] string key, TimeSpan expireIn)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00007184 File Offset: 0x00005384
		public virtual void ExpireHash([NotNull] string key, TimeSpan expireIn)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000718C File Offset: 0x0000538C
		public virtual void PersistSet([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00007194 File Offset: 0x00005394
		public virtual void PersistList([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000719C File Offset: 0x0000539C
		public virtual void PersistHash([NotNull] string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000071A4 File Offset: 0x000053A4
		public virtual void AddRangeToSet([NotNull] string key, [NotNull] IList<string> items)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000071AC File Offset: 0x000053AC
		public virtual void RemoveSet([NotNull] string key)
		{
			throw new NotSupportedException();
		}
	}
}
