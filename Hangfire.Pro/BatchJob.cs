using System;
using Hangfire.Annotations;
using Hangfire.Batches;

namespace Hangfire
{
	// Token: 0x02000005 RID: 5
	public static class BatchJob
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000286C File Offset: 0x00000A6C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000028B8 File Offset: 0x00000AB8
		internal static Func<IBatchJobClient> ClientFactory
		{
			get
			{
				object clientFactoryLock = BatchJob.ClientFactoryLock;
				Func<IBatchJobClient> func;
				lock (clientFactoryLock)
				{
					func = BatchJob._clientFactory ?? BatchJob.DefaultFactory;
				}
				return func;
			}
			set
			{
				object clientFactoryLock = BatchJob.ClientFactoryLock;
				lock (clientFactoryLock)
				{
					BatchJob._clientFactory = value;
				}
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000028F8 File Offset: 0x00000AF8
		public static string StartNew([NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null)
		{
			if (createAction == null)
			{
				throw new ArgumentNullException("createAction");
			}
			return BatchJob.ClientFactory().StartNew(createAction, description);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002919 File Offset: 0x00000B19
		public static bool Attach([NotNull] string batchId, [NotNull] [InstantHandle] Action<IBatchAction> attachAction)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (attachAction == null)
			{
				throw new ArgumentNullException("attachAction");
			}
			return BatchJob.ClientFactory().Attach(batchId, attachAction);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002948 File Offset: 0x00000B48
		public static bool Cancel([NotNull] string batchId)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			return BatchJob.ClientFactory().Cancel(batchId);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002968 File Offset: 0x00000B68
		[Obsolete("Please use the BatchJob.AwaitBatch method. Will be removed in 2.0.0.")]
		public static string ContinueWith([NotNull] string antecedentId, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (antecedentId == null)
			{
				throw new ArgumentNullException("antecedentId");
			}
			if (createAction == null)
			{
				throw new ArgumentNullException("createAction");
			}
			return BatchJob.ClientFactory().ContinueWith(antecedentId, createAction, description, options);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002999 File Offset: 0x00000B99
		public static string AwaitBatch([NotNull] string antecedentId, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (antecedentId == null)
			{
				throw new ArgumentNullException("antecedentId");
			}
			if (createAction == null)
			{
				throw new ArgumentNullException("createAction");
			}
			return BatchJob.ClientFactory().AwaitBatch(antecedentId, createAction, description, options);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029CA File Offset: 0x00000BCA
		public static string AwaitJob([NotNull] string antecedentId, [NotNull] [InstantHandle] Action<IBatchAction> createAction, [CanBeNull] string description = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (antecedentId == null)
			{
				throw new ArgumentNullException("antecedentId");
			}
			if (createAction == null)
			{
				throw new ArgumentNullException("createAction");
			}
			return BatchJob.ClientFactory().AwaitJob(antecedentId, createAction, description, options);
		}

		// Token: 0x0400000A RID: 10
		private static readonly Lazy<IBatchJobClient> CachedClient = new Lazy<IBatchJobClient>(() => new BatchJobClient());

		// Token: 0x0400000B RID: 11
		private static readonly Func<IBatchJobClient> DefaultFactory = () => BatchJob.CachedClient.Value;

		// Token: 0x0400000C RID: 12
		private static Func<IBatchJobClient> _clientFactory;

		// Token: 0x0400000D RID: 13
		private static readonly object ClientFactoryLock = new object();
	}
}
