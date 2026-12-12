using System;
using Hangfire.Annotations;
using Hangfire.Batches;
using Hangfire.Batches.States;

namespace Hangfire
{
	// Token: 0x02000007 RID: 7
	public static class BatchJobClientExtensions
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002E3E File Offset: 0x0000103E
		public static string Create([NotNull] this IBatchJobClient client, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [NotNull] IBatchState state)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(createAction, state, null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002E57 File Offset: 0x00001057
		public static string StartNew([NotNull] this IBatchJobClient client, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(createAction, new BatchStartedState(), description);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002E74 File Offset: 0x00001074
		[Obsolete("Please use the IBatchJobClient.AwaitBatch method. Will be removed in 2.0.0.")]
		public static string ContinueWith([NotNull] this IBatchJobClient client, [NotNull] string antecedentId, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(createAction, new BatchAwaitingState(antecedentId, options), description);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002E94 File Offset: 0x00001094
		public static string AwaitBatch([NotNull] this IBatchJobClient client, [NotNull] string antecedentId, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(createAction, new BatchAwaitingState(antecedentId, options), description);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002EB4 File Offset: 0x000010B4
		public static string AwaitJob([NotNull] this IBatchJobClient client, [NotNull] string antecedentId, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(createAction, new BatchAwaitingJobState(antecedentId, options), description);
		}
	}
}
