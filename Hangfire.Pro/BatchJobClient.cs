using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Batches;
using Hangfire.Batches.Client;
using Hangfire.Batches.States;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire
{
	// Token: 0x02000006 RID: 6
	public sealed class BatchJobClient : IBatchJobClient
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002A36 File Offset: 0x00000C36
		public BatchJobClient()
			: this(JobStorage.Current)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002A43 File Offset: 0x00000C43
		public BatchJobClient([NotNull] JobStorage storage)
			: this(storage, new BatchFactory(), new BackgroundJobFactory(GlobalBatchFilters.JobFilters))
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002A5B File Offset: 0x00000C5B
		public BatchJobClient([NotNull] JobStorage storage, [NotNull] IBatchFactory batchFactory, [NotNull] IBackgroundJobFactory jobFactory)
			: this(storage, batchFactory, jobFactory, new BatchStateChanger())
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002A6C File Offset: 0x00000C6C
		internal BatchJobClient([NotNull] JobStorage storage, [NotNull] IBatchFactory batchFactory, [NotNull] IBackgroundJobFactory jobFactory, [NotNull] IBatchStateChanger batchChanger)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (batchFactory == null)
			{
				throw new ArgumentNullException("batchFactory");
			}
			if (jobFactory == null)
			{
				throw new ArgumentNullException("jobFactory");
			}
			if (batchChanger == null)
			{
				throw new ArgumentNullException("batchChanger");
			}
			this._storage = storage;
			this._batchFactory = batchFactory;
			this._jobFactory = jobFactory;
			this._batchChanger = batchChanger;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002AD8 File Offset: 0x00000CD8
		public string Create([NotNull] Action<IBatchAction> createAction, [NotNull] IBatchState state, [CanBeNull] string description)
		{
			if (createAction == null)
			{
				throw new ArgumentNullException("createAction");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			string text3;
			try
			{
				string text = Guid.NewGuid().ToString();
				Dictionary<string, string> dictionary = new Dictionary<string, string> { 
				{
					"CreatedAt",
					JobHelper.SerializeDateTime(DateTime.UtcNow)
				} };
				if (!string.IsNullOrWhiteSpace(description))
				{
					dictionary.Add("Description", description);
				}
				BatchAction batchAction = new BatchAction(text, dictionary, state, this._storage, this._jobFactory);
				createAction(batchAction);
				List<BatchedJob> list = batchAction.BatchedJobs.ToList<BatchedJob>();
				IReadOnlyCollection<BatchedBatch> nestedBatches = BatchJobClient.GetNestedBatches(batchAction);
				using (IStorageConnection connection = this._storage.GetConnection())
				{
					using (connection.AcquireDistributedBatchLock(text, BatchJobClient.CreateBatchLockTimeout))
					{
						using (IWriteOnlyTransaction writeOnlyTransaction = connection.CreateWriteTransaction())
						{
							Dictionary<string, IState> dictionary2 = new Dictionary<string, IState>();
							Dictionary<string, IBatchState> dictionary3 = new Dictionary<string, IBatchState>();
							IBatchFactory batchFactory = this._batchFactory;
							JobStorage storage = this._storage;
							JobStorageConnection jobStorageConnection = connection.AsJobStorageConnection();
							JobStorageTransaction jobStorageTransaction = writeOnlyTransaction.AsJobStorageTransaction();
							string text2 = text;
							IReadOnlyDictionary<string, string> readOnlyDictionary = dictionary;
							IReadOnlyCollection<BatchedJob> readOnlyCollection = list;
							IReadOnlyCollection<BatchedBatch> readOnlyCollection2 = nestedBatches;
							IBatchState batchState2;
							if (list.Count + nestedBatches.Count <= 0)
							{
								IBatchState batchState = new BatchCompletedState();
								batchState2 = batchState;
							}
							else
							{
								batchState2 = state;
							}
							batchFactory.Create(new BatchCreateContext(storage, jobStorageConnection, jobStorageTransaction, text2, readOnlyDictionary, readOnlyCollection, readOnlyCollection2, batchState2, dictionary2, dictionary3));
							writeOnlyTransaction.Commit();
						}
					}
				}
				text3 = text;
			}
			catch (Exception ex)
			{
				throw new CreateBatchFailedException("An exception occurred while creating the batch. See the inner exception for details.", ex);
			}
			return text3;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002CA0 File Offset: 0x00000EA0
		public bool Attach([NotNull] string batchId, [NotNull] Action<IBatchAction> attachAction)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (attachAction == null)
			{
				throw new ArgumentNullException("attachAction");
			}
			bool flag;
			try
			{
				BatchAction batchAction = new BatchAction(batchId, null, null, this._storage, this._jobFactory);
				attachAction(batchAction);
				List<BatchedJob> list = batchAction.BatchedJobs.ToList<BatchedJob>();
				IReadOnlyCollection<BatchedBatch> nestedBatches = BatchJobClient.GetNestedBatches(batchAction);
				if (list.Count + nestedBatches.Count == 0)
				{
					flag = false;
				}
				else
				{
					using (IStorageConnection connection = this._storage.GetConnection())
					{
						flag = this._batchChanger.Attach(new BatchAttachContext(this._storage, connection.AsJobStorageConnection(), batchId, list, nestedBatches));
					}
				}
			}
			catch (Exception ex)
			{
				throw new CreateBatchFailedException(string.Format("Failed to attach new work to the batch '{0}'. Please see inner exception for details.", batchId), ex);
			}
			return flag;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D7C File Offset: 0x00000F7C
		public bool Cancel([NotNull] string batchId)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			bool flag;
			using (IStorageConnection connection = this._storage.GetConnection())
			{
				flag = this._batchChanger.ChangeState(new BatchStateChangeContext(this._storage, connection.AsJobStorageConnection(), batchId, new BatchDeletedState
				{
					Reason = "Batch cancellation requested"
				})) is BatchDeletedState;
			}
			return flag;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002DF8 File Offset: 0x00000FF8
		private static IReadOnlyCollection<BatchedBatch> GetNestedBatches(BatchAction client)
		{
			return client.ChildClients.Select<BatchAction, BatchedBatch>((BatchAction x) => new BatchedBatch(x.BatchId, x.Batch, x.InitialState, x.BatchedJobs.ToList<BatchedJob>(), BatchJobClient.GetNestedBatches(x))).ToList<BatchedBatch>();
		}

		// Token: 0x0400000E RID: 14
		private static readonly TimeSpan CreateBatchLockTimeout = TimeSpan.FromSeconds(30.0);

		// Token: 0x0400000F RID: 15
		private readonly JobStorage _storage;

		// Token: 0x04000010 RID: 16
		private readonly IBatchFactory _batchFactory;

		// Token: 0x04000011 RID: 17
		private readonly IBatchStateChanger _batchChanger;

		// Token: 0x04000012 RID: 18
		private readonly IBackgroundJobFactory _jobFactory;
	}
}
