using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Batches
{
	// Token: 0x02000016 RID: 22
	public sealed class BatchJobSupportAttribute : JobFilterAttribute, IApplyStateFilter, IApplyBatchStateFilter, IElectStateFilter
	{
		// Token: 0x0600007A RID: 122 RVA: 0x000041E6 File Offset: 0x000023E6
		public BatchJobSupportAttribute()
			: this(new BatchStateChanger())
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000041F3 File Offset: 0x000023F3
		internal BatchJobSupportAttribute([NotNull] IBatchStateChanger stateChanger)
		{
			if (stateChanger == null)
			{
				throw new ArgumentNullException("stateChanger");
			}
			this._stateChanger = stateChanger;
			base.Order = 2000;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000421C File Offset: 0x0000241C
		public void OnStateElection(ElectStateContext context)
		{
			if (context.CandidateState is ProcessingState)
			{
				string jobParameter = context.GetJobParameter<string>("BatchId");
				if (string.IsNullOrWhiteSpace(jobParameter))
				{
					return;
				}
				IBatchState batchState = context.Connection.AsJobStorageConnection().GetBatchState(jobParameter);
				if (batchState == null)
				{
					return;
				}
				if (batchState is BatchDeletedState)
				{
					context.CandidateState = new DeletedState
					{
						Reason = "Batch was canceled"
					};
				}
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004280 File Offset: 0x00002480
		public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction outerTransaction)
		{
			if (string.IsNullOrWhiteSpace(context.OldStateName))
			{
				return;
			}
			string text = JobHelper.FromJson<string>(context.Connection.GetJobParameter(context.BackgroundJob.Id, "BatchId"));
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			context.JobExpirationTimeout = ApplyBatchStateContext.DefaultBatchExpirationTime;
			using (context.Connection.AcquireDistributedBatchLock(text, TimeSpan.FromMinutes(5.0)))
			{
				string text2;
				using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
				{
					text2 = BatchHelper.GetPendingJobsSetKey(text);
					if (context.NewState.IsFinal)
					{
						text2 = BatchHelper.GetFinishedJobsSetKey(text);
					}
					if (context.NewState is ProcessingState)
					{
						text2 = BatchHelper.GetProcessingJobsSetKey(text);
					}
					if (context.NewState is SucceededState)
					{
						text2 = BatchHelper.GetSucceededJobsSetKey(text);
					}
					HashSet<string> hashSet = new HashSet<string>();
					hashSet.Add(BatchHelper.GetPendingJobsSetKey(text));
					hashSet.Add(BatchHelper.GetProcessingJobsSetKey(text));
					hashSet.Add(BatchHelper.GetSucceededJobsSetKey(text));
					hashSet.Add(BatchHelper.GetFinishedJobsSetKey(text));
					hashSet.Remove(text2);
					foreach (string text3 in hashSet)
					{
						writeOnlyTransaction.RemoveFromSet(text3, context.BackgroundJob.Id);
					}
					writeOnlyTransaction.AddToSet(text2, context.BackgroundJob.Id);
					writeOnlyTransaction.Commit();
				}
				JobStorageConnection jobStorageConnection = context.Connection.AsJobStorageConnection();
				if (!context.NewState.IsFinal)
				{
					this.TryRestartBatch(context.Storage, jobStorageConnection, text);
				}
				else
				{
					this.TryFinishBatch(context.Storage, jobStorageConnection, context.Transaction.AsJobStorageTransaction(), text, text2);
				}
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004480 File Offset: 0x00002680
		public void OnStateApplied(ApplyBatchStateContext context)
		{
			if (context.OldState == null)
			{
				return;
			}
			if (!context.Batch.ContainsKey("ParentId"))
			{
				return;
			}
			string text = context.Batch["ParentId"];
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			using (context.Connection.AcquireDistributedBatchLock(text, TimeSpan.FromMinutes(5.0)))
			{
				string text2;
				using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
				{
					text2 = BatchHelper.GetPendingBatchesSetKey(text);
					if (context.NewState.IsFinal)
					{
						text2 = BatchHelper.GetFinishedBatchesSetKey(text);
					}
					if (context.NewState is BatchSucceededState)
					{
						text2 = BatchHelper.GetSucceededBatchesSetKey(text);
					}
					if (context.NewState is BatchStartedState)
					{
						text2 = BatchHelper.GetProcessingBatchesSetKey(text);
					}
					HashSet<string> hashSet = new HashSet<string>();
					hashSet.Add(BatchHelper.GetPendingBatchesSetKey(text));
					hashSet.Add(BatchHelper.GetProcessingBatchesSetKey(text));
					hashSet.Add(BatchHelper.GetSucceededBatchesSetKey(text));
					hashSet.Add(BatchHelper.GetFinishedBatchesSetKey(text));
					hashSet.Remove(text2);
					foreach (string text3 in hashSet)
					{
						writeOnlyTransaction.RemoveFromSet(text3, context.BatchId);
					}
					writeOnlyTransaction.AddToSet(text2, context.BatchId);
					writeOnlyTransaction.Commit();
				}
				if (!context.NewState.IsFinal)
				{
					this.TryRestartBatch(context.Storage, context.Connection, text);
				}
				else
				{
					this.TryFinishBatch(context.Storage, context.Connection, context.Transaction, text, text2);
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000465C File Offset: 0x0000285C
		public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004660 File Offset: 0x00002860
		private void TryFinishBatch(JobStorage storage, JobStorageConnection connection, JobStorageTransaction transaction, string batchId, string setToExpire)
		{
			if (connection.GetSetCount(BatchHelper.GetPendingJobsSetKey(batchId)) > 0L)
			{
				return;
			}
			if (connection.GetSetCount(BatchHelper.GetProcessingJobsSetKey(batchId)) > 0L)
			{
				return;
			}
			if (connection.GetSetCount(BatchHelper.GetPendingBatchesSetKey(batchId)) > 0L)
			{
				return;
			}
			if (connection.GetSetCount(BatchHelper.GetProcessingBatchesSetKey(batchId)) > 0L)
			{
				return;
			}
			long setCount = connection.GetSetCount(BatchHelper.GetFinishedJobsSetKey(batchId));
			long setCount2 = connection.GetSetCount(BatchHelper.GetFinishedBatchesSetKey(batchId));
			IBatchState batchState2;
			if (setCount + setCount2 <= 0L)
			{
				IBatchState batchState = new BatchSucceededState();
				batchState2 = batchState;
			}
			else
			{
				IBatchState batchState = new BatchCompletedState();
				batchState2 = batchState;
			}
			IBatchState batchState3 = batchState2;
			IBatchState batchState4 = this._stateChanger.ChangeState(new BatchStateChangeContext(storage, connection, batchId, batchState3, new string[] { BatchStartedState.StateName }));
			if (batchState4 == null)
			{
				throw new InvalidOperationException(string.Format("Could not move a parent batch '{0}' to a final state: it does not exist", batchId));
			}
			if (batchState4.IsFinal)
			{
				transaction.ExpireSet(setToExpire, ApplyBatchStateContext.DefaultBatchExpirationTime);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004734 File Offset: 0x00002934
		private void TryRestartBatch(JobStorage storage, JobStorageConnection connection, string batchId)
		{
			if (this._stateChanger.ChangeState(new BatchStateChangeContext(storage, connection, batchId, new BatchStartedState(), new string[]
			{
				BatchCompletedState.StateName,
				BatchSucceededState.StateName
			})) == null)
			{
				throw new InvalidOperationException(string.Format("Could not restart the parent batch '{0}': it does not exist", batchId));
			}
		}

		// Token: 0x0400002C RID: 44
		private readonly IBatchStateChanger _stateChanger;

		// Token: 0x02000049 RID: 73
		internal class BatchFilter : IApplyBatchStateFilter
		{
			// Token: 0x060001AC RID: 428 RVA: 0x0000B96C File Offset: 0x00009B6C
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				JobStorageTransaction transaction = context.Transaction;
				if (context.NewState.IsFinal && (context.OldState == null || !context.OldState.IsFinal))
				{
					transaction.ExpireSet(BatchHelper.GetSucceededJobsSetKey(context.BatchId), context.ExpirationTimeout);
					transaction.ExpireSet(BatchHelper.GetFinishedJobsSetKey(context.BatchId), context.ExpirationTimeout);
					transaction.ExpireSet(BatchHelper.GetSucceededBatchesSetKey(context.BatchId), context.ExpirationTimeout);
					transaction.ExpireSet(BatchHelper.GetFinishedBatchesSetKey(context.BatchId), context.ExpirationTimeout);
					return;
				}
				if (context.OldState != null && context.OldState.IsFinal)
				{
					transaction.PersistSet(BatchHelper.GetSucceededJobsSetKey(context.BatchId));
					transaction.PersistSet(BatchHelper.GetFinishedJobsSetKey(context.BatchId));
					transaction.PersistSet(BatchHelper.GetSucceededBatchesSetKey(context.BatchId));
					transaction.PersistSet(BatchHelper.GetFinishedBatchesSetKey(context.BatchId));
				}
			}
		}
	}
}
