using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Batches.States;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Batches
{
	// Token: 0x0200000F RID: 15
	internal sealed class BatchContinuationsForJobSupportAttribute : IElectBatchStateFilter, IApplyStateFilter
	{
		// Token: 0x06000048 RID: 72 RVA: 0x000034C5 File Offset: 0x000016C5
		public BatchContinuationsForJobSupportAttribute()
			: this(new HashSet<string>
			{
				DeletedState.StateName,
				SucceededState.StateName
			}, new BatchStateChanger())
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000034EF File Offset: 0x000016EF
		public BatchContinuationsForJobSupportAttribute([NotNull] HashSet<string> knownFinalStates, [NotNull] IBatchStateChanger process)
		{
			if (process == null)
			{
				throw new ArgumentNullException("process");
			}
			if (knownFinalStates == null)
			{
				throw new ArgumentNullException("knownFinalStates");
			}
			this._process = process;
			this._knownFinalStates = knownFinalStates;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003524 File Offset: 0x00001724
		public void OnStateElection(ElectBatchStateContext context)
		{
			BatchAwaitingJobState batchAwaitingJobState = context.CandidateState as BatchAwaitingJobState;
			if (batchAwaitingJobState != null)
			{
				this.AddContinuation(context, batchAwaitingJobState);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003548 File Offset: 0x00001748
		public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
			JobStorageTransaction jobStorageTransaction = context.Transaction.AsJobStorageTransaction();
			if (context.NewState.IsFinal)
			{
				this.ExecuteContinuationsIfExist(context);
				jobStorageTransaction.ExpireSet(string.Format("job:{0}:continuations:batch:succeeded", context.BackgroundJob.Id), context.JobExpirationTimeout);
				jobStorageTransaction.ExpireSet(string.Format("job:{0}:continuations:batch:finished", context.BackgroundJob.Id), context.JobExpirationTimeout);
				return;
			}
			if (!string.IsNullOrWhiteSpace(context.OldStateName) && !this.IsKnownNonFinalState(context.OldStateName))
			{
				jobStorageTransaction.PersistSet(string.Format("job:{0}:continuations:batch:succeeded", context.BackgroundJob.Id));
				jobStorageTransaction.PersistSet(string.Format("job:{0}:continuations:batch:finished", context.BackgroundJob.Id));
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000360C File Offset: 0x0000180C
		private bool IsKnownNonFinalState(string stateName)
		{
			return stateName == EnqueuedState.StateName || stateName == ScheduledState.StateName || stateName == AwaitingState.StateName || stateName == AwaitingBatchState.StateName || stateName == ProcessingState.StateName;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000365C File Offset: 0x0000185C
		private void AddContinuation(ElectBatchStateContext context, BatchAwaitingJobState awaitingState)
		{
			string antecedentId = awaitingState.AntecedentId;
			using (context.Connection.AcquireDistributedJobLock(antecedentId, BatchContinuationsForJobSupportAttribute.AddContinuationLockTimeout))
			{
				using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
				{
					string text = ((awaitingState.Options == BatchContinuationOptions.OnlyOnSucceededState) ? string.Format("job:{0}:continuations:batch:succeeded", antecedentId) : string.Format("job:{0}:continuations:batch:finished", antecedentId));
					writeOnlyTransaction.AddToSet(text, context.BatchId);
					if (context.Connection.GetJobData(antecedentId) == null)
					{
						throw new InvalidOperationException();
					}
					StateData stateData = context.Connection.GetStateData(antecedentId);
					if (stateData != null && this._knownFinalStates.Contains(stateData.Name))
					{
						if (awaitingState.Options != BatchContinuationOptions.OnlyOnSucceededState || stateData.Name == SucceededState.StateName)
						{
							context.CandidateState = new BatchStartedState
							{
								Reason = "Antecedent job was already finished"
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

		// Token: 0x0600004E RID: 78 RVA: 0x0000378C File Offset: 0x0000198C
		private void ExecuteContinuationsIfExist(ApplyStateContext context)
		{
			Dictionary<string, bool> dictionary = context.Connection.GetAllItemsFromSet(string.Format("job:{0}:continuations:batch:finished", context.BackgroundJob.Id)).ToDictionary<string, string, bool>((string x) => x, (string x) => true);
			foreach (string text in context.Connection.GetAllItemsFromSet(string.Format("job:{0}:continuations:batch:succeeded", context.BackgroundJob.Id)))
			{
				dictionary.Add(text, context.NewState.Name == SucceededState.StateName);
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
						Reason = "Antecedent job has finished"
					};
					batchState2 = batchState;
				}
				IBatchState batchState3 = batchState2;
				this._process.ChangeState(new BatchStateChangeContext(context.Storage, context.Connection.AsJobStorageConnection(), keyValuePair.Key, batchState3, new string[] { BatchAwaitingJobState.StateName }));
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003918 File Offset: 0x00001B18
		public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
		}

		// Token: 0x0400001F RID: 31
		private static readonly TimeSpan AddContinuationLockTimeout = TimeSpan.FromMinutes(1.0);

		// Token: 0x04000020 RID: 32
		private readonly IBatchStateChanger _process;

		// Token: 0x04000021 RID: 33
		private readonly HashSet<string> _knownFinalStates;
	}
}
