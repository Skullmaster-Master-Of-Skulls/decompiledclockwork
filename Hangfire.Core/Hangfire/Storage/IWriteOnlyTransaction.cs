using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.States;

namespace Hangfire.Storage
{
	// Token: 0x02000043 RID: 67
	public interface IWriteOnlyTransaction : IDisposable
	{
		// Token: 0x06000234 RID: 564
		void ExpireJob([NotNull] string jobId, TimeSpan expireIn);

		// Token: 0x06000235 RID: 565
		void PersistJob([NotNull] string jobId);

		// Token: 0x06000236 RID: 566
		void SetJobState([NotNull] string jobId, [NotNull] IState state);

		// Token: 0x06000237 RID: 567
		void AddJobState([NotNull] string jobId, [NotNull] IState state);

		// Token: 0x06000238 RID: 568
		void AddToQueue([NotNull] string queue, [NotNull] string jobId);

		// Token: 0x06000239 RID: 569
		void IncrementCounter([NotNull] string key);

		// Token: 0x0600023A RID: 570
		void IncrementCounter([NotNull] string key, TimeSpan expireIn);

		// Token: 0x0600023B RID: 571
		void DecrementCounter([NotNull] string key);

		// Token: 0x0600023C RID: 572
		void DecrementCounter([NotNull] string key, TimeSpan expireIn);

		// Token: 0x0600023D RID: 573
		void AddToSet([NotNull] string key, [NotNull] string value);

		// Token: 0x0600023E RID: 574
		void AddToSet([NotNull] string key, [NotNull] string value, double score);

		// Token: 0x0600023F RID: 575
		void RemoveFromSet([NotNull] string key, [NotNull] string value);

		// Token: 0x06000240 RID: 576
		void InsertToList([NotNull] string key, [NotNull] string value);

		// Token: 0x06000241 RID: 577
		void RemoveFromList([NotNull] string key, [NotNull] string value);

		// Token: 0x06000242 RID: 578
		void TrimList([NotNull] string key, int keepStartingFrom, int keepEndingAt);

		// Token: 0x06000243 RID: 579
		void SetRangeInHash([NotNull] string key, [NotNull] IEnumerable<KeyValuePair<string, string>> keyValuePairs);

		// Token: 0x06000244 RID: 580
		void RemoveHash([NotNull] string key);

		// Token: 0x06000245 RID: 581
		void Commit();
	}
}
