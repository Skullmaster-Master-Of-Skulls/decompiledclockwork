using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Batches.States;
using Hangfire.Storage;

namespace Hangfire.Batches
{
	// Token: 0x02000010 RID: 16
	internal sealed class BatchContinuationsSupportAttribute : IElectBatchStateFilter, IApplyBatchStateFilter
	{
		// Token: 0x06000051 RID: 81 RVA: 0x0000392F File Offset: 0x00001B2F
		public BatchContinuationsSupportAttribute()
			: this(new BatchStateChanger())
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000393C File Offset: 0x00001B3C
		public BatchContinuationsSupportAttribute([NotNull] IBatchStateChanger process)
		{
			if (process == null)
			{
				throw new ArgumentNullException("process");
			}
			this._process = process;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000395C File Offset: 0x00001B5C
		public void OnStateElection(ElectBatchStateContext context)
		{
			BatchAwaitingState batchAwaitingState = context.CandidateState as BatchAwaitingState;
			if (batchAwaitingState != null)
			{
				BatchContinuationsSupportAttribute.AddContinuation(context, batchAwaitingState);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003980 File Offset: 0x00001B80
		public void OnStateApplied(ApplyBatchStateContext context)
		{
			if (context.NewState.IsFinal && (context.OldState == null || !context.OldState.IsFinal))
			{
				this.ExecuteContinuationsIfExist(context);
				context.Transaction.ExpireSet(string.Format("batch:{0}:continuations:succeeded", context.BatchId), context.ExpirationTimeout);
				context.Transaction.ExpireSet(string.Format("batch:{0}:continuations:finished", context.BatchId), context.ExpirationTimeout);
				return;
			}
			if (context.OldState != null && context.OldState.IsFinal)
			{
				context.Transaction.PersistSet(string.Format("batch:{0}:continuations:succeeded", context.BatchId));
				context.Transaction.PersistSet(string.Format("batch:{0}:continuations:finished", context.BatchId));
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003A44 File Offset: 0x00001C44
		private static void AddContinuation(ElectBatchStateContext context, BatchAwaitingState awaitingState)
		{
			string parentBatchId = awaitingState.ParentBatchId;
			using (context.Connection.AcquireDistributedBatchLock(parentBatchId, BatchContinuationsSupportAttribute.AddContinuationLockTimeout))
			{
				using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
				{
					string text = ((awaitingState.Options == BatchContinuationOptions.OnlyOnSucceededState) ? string.Format("batch:{0}:continuations:succeeded", parentBatchId) : string.Format("batch:{0}:continuations:finished", parentBatchId));
					writeOnlyTransaction.AddToSet(text, context.BatchId);
					IBatchState batchState = context.Connection.GetBatchState(parentBatchId);
					if (batchState == null)
					{
						throw new InvalidOperationException();
					}
					if (batchState.IsFinal)
					{
						if (awaitingState.Options != BatchContinuationOptions.OnlyOnSucceededState || batchState is BatchSucceededState)
						{
							context.CandidateState = new BatchStartedState
							{
								Reason = "Antecedent batch was already finished"
							};
						}
						else
						{
							context.CandidateState = new BatchDeletedState
							{
								Reason = "Continuation condition was not satisfied"
							};
						}
						writeOnlyTransaction.AsJobStorageTransaction().ExpireSet(text, ApplyBatchStateContext.DefaultBatchExpirationTime);
					}
					writeOnlyTransaction.Commit();
				}
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003B50 File Offset: 0x00001D50
		private void ExecuteContinuationsIfExist(ApplyBatchStateContext context)
		{
			Dictionary<string, bool> dictionary = context.Connection.GetAllItemsFromSet(string.Format("batch:{0}:continuations:finished", context.BatchId)).ToDictionary<string, string, bool>((string x) => x, (string x) => true);
			foreach (string text in context.Connection.GetAllItemsFromSet(string.Format("batch:{0}:continuations:succeeded", context.BatchId)))
			{
				dictionary.Add(text, context.NewState is BatchSucceededState);
			}
			foreach (KeyValuePair<string, bool> keyValuePair in dictionary)
			{
				IBatchState batchState2;
				if (!keyValuePair.Value)
				{
					IBatchState batchState = new BatchDeletedState
					{
						Reason = "Continuation condition was not satisfied"
					};
					batchState2 = batchState;
				}
				else
				{
					IBatchState batchState = new BatchStartedState
					{
						Reason = "Antecedent batch has finished"
					};
					batchState2 = batchState;
				}
				IBatchState batchState3 = batchState2;
				if (this._process.ChangeState(new BatchStateChangeContext(context.Storage, context.Connection, keyValuePair.Key, batchState3, new string[] { BatchAwaitingState.StateName })) == null)
				{
					throw new InvalidOperationException(string.Format("Could not start a continuation batch '{0}': it does not exist", keyValuePair.Key));
				}
			}
		}

		// Token: 0x04000022 RID: 34
		private static readonly TimeSpan AddContinuationLockTimeout = TimeSpan.FromMinutes(1.0);

		// Token: 0x04000023 RID: 35
		private readonly IBatchStateChanger _process;
	}
}
