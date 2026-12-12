using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Batches.Client;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Batches.States
{
	// Token: 0x02000022 RID: 34
	public sealed class BatchStateChanger : IBatchStateChanger
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x00004F68 File Offset: 0x00003168
		public BatchStateChanger()
			: this(new BatchStateMachine(GlobalBatchFilters.BatchFilters, new StateMachine(GlobalBatchFilters.JobFilters)), new BatchFactory(new BatchStateMachine(GlobalBatchFilters.BatchFilters, new StateMachine(GlobalBatchFilters.JobFilters))))
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004F9D File Offset: 0x0000319D
		internal BatchStateChanger([NotNull] IBatchStateMachine stateMachine, [NotNull] IBatchFactory factory)
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			this._stateMachine = stateMachine;
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			this._factory = factory;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004FD4 File Offset: 0x000031D4
		public IBatchState ChangeState(BatchStateChangeContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			IBatchState batchState;
			using (context.Connection.AcquireDistributedBatchLock(context.BatchId, BatchStateChanger.ChangeBatchStateLockTimeout))
			{
				Dictionary<string, string> allEntriesFromHash = context.Connection.GetAllEntriesFromHash(string.Format("batch:{0}", context.BatchId));
				if (allEntriesFromHash == null || allEntriesFromHash.Count == 0)
				{
					batchState = null;
				}
				else
				{
					IBatchState batchState2 = context.Connection.GetBatchState(context.BatchId);
					if (batchState2 != null && batchState2.Name == context.NewState.Name)
					{
						batchState = batchState2;
					}
					else if (context.ExpectedStates != null && context.ExpectedStates.Length != 0 && batchState2 != null && !context.ExpectedStates.Contains(batchState2.Name, StringComparer.OrdinalIgnoreCase))
					{
						batchState = batchState2;
					}
					else if (batchState2 != null && batchState2.Action == CreatedJobAction.Expire)
					{
						batchState = null;
					}
					else
					{
						TimeSpan batchTtl = context.Connection.GetBatchTtl(context.BatchId);
						if (batchState2 != null && batchState2.IsFinal && batchTtl != TimeSpan.FromSeconds(-1.0) && batchTtl < BatchStateChanger.MinimumBatchExpirationTime)
						{
							throw new InvalidOperationException("Can't change state of a batch, that is about to expire.");
						}
						using (JobStorageTransaction jobStorageTransaction = context.Connection.CreateWriteTransaction().AsJobStorageTransaction())
						{
							Dictionary<string, IState> dictionary = new Dictionary<string, IState>();
							Dictionary<string, IBatchState> dictionary2 = new Dictionary<string, IBatchState>();
							IBatchState batchState3 = this._stateMachine.ApplyState(new ApplyBatchStateContext(context, new CachedStateConnection(context.Connection, dictionary, dictionary2), jobStorageTransaction.AsJobStorageTransaction(), allEntriesFromHash, batchState2));
							jobStorageTransaction.Commit();
							batchState = batchState3;
						}
					}
				}
			}
			return batchState;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000051A0 File Offset: 0x000033A0
		public bool Attach(BatchAttachContext context)
		{
			bool flag;
			using (context.Connection.AcquireDistributedBatchLock(context.BatchId, BatchStateChanger.ChangeBatchStateLockTimeout))
			{
				Dictionary<string, string> allEntriesFromHash = context.Connection.GetAllEntriesFromHash(string.Format("batch:{0}", context.BatchId));
				if (allEntriesFromHash == null || allEntriesFromHash.Count == 0)
				{
					flag = false;
				}
				else
				{
					IBatchState batchState = context.Connection.GetBatchState(context.BatchId);
					if (batchState == null)
					{
						flag = false;
					}
					else if (batchState.Action == CreatedJobAction.Expire)
					{
						flag = false;
					}
					else
					{
						TimeSpan batchTtl = context.Connection.GetBatchTtl(context.BatchId);
						if (batchState.IsFinal && batchTtl != TimeSpan.FromSeconds(-1.0) && batchTtl < BatchStateChanger.MinimumBatchExpirationTime)
						{
							throw new InvalidOperationException("Can't attach background jobs or child batches a batch, that is about to expire.");
						}
						using (JobStorageTransaction jobStorageTransaction = context.Connection.CreateWriteTransaction().AsJobStorageTransaction())
						{
							Dictionary<string, IState> dictionary = new Dictionary<string, IState>();
							Dictionary<string, IBatchState> dictionary2 = new Dictionary<string, IBatchState>();
							foreach (BatchedBatch batchedBatch in context.BatchedBatches)
							{
								this._factory.Create(new BatchCreateContext(context.Storage, context.Connection, jobStorageTransaction.AsJobStorageTransaction(), batchedBatch.BatchId, batchedBatch.Batch, batchedBatch.BatchedJobs, batchedBatch.BatchedBatches, batchedBatch.InitialState, dictionary, dictionary2));
							}
							IBatchStateMachine stateMachine = this._stateMachine;
							JobStorage storage = context.Storage;
							CachedStateConnection cachedStateConnection = new CachedStateConnection(context.Connection, dictionary, dictionary2);
							JobStorageTransaction jobStorageTransaction2 = jobStorageTransaction.AsJobStorageTransaction();
							string batchId = context.BatchId;
							IReadOnlyDictionary<string, string> readOnlyDictionary = allEntriesFromHash;
							IBatchState batchState2 = batchState;
							IBatchState batchState3;
							if (!batchState.IsFinal)
							{
								batchState3 = batchState;
							}
							else
							{
								IBatchState batchState4 = new BatchStartedState
								{
									Reason = string.Format("Attached {0} new item(s)", context.BatchedJobs.Count + context.BatchedBatches.Count)
								};
								batchState3 = batchState4;
							}
							stateMachine.ApplyState(new ApplyBatchStateContext(storage, cachedStateConnection, jobStorageTransaction2, batchId, readOnlyDictionary, batchState2, batchState3, context.BatchedJobs, context.BatchedBatches));
							jobStorageTransaction.Commit();
							flag = true;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0400005A RID: 90
		private static readonly TimeSpan MinimumBatchExpirationTime = TimeSpan.FromMinutes(1.0);

		// Token: 0x0400005B RID: 91
		private static readonly TimeSpan ChangeBatchStateLockTimeout = TimeSpan.FromMinutes(30.0);

		// Token: 0x0400005C RID: 92
		private readonly IBatchStateMachine _stateMachine;

		// Token: 0x0400005D RID: 93
		private readonly IBatchFactory _factory;
	}
}
