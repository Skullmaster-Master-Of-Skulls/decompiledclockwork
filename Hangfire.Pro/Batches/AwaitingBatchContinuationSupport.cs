using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Batches.States;
using Hangfire.States;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.Batches
{
	// Token: 0x0200000C RID: 12
	internal class AwaitingBatchContinuationSupport : IElectStateFilter, IApplyBatchStateFilter
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002FD4 File Offset: 0x000011D4
		public AwaitingBatchContinuationSupport([NotNull] IBackgroundJobStateChanger stateChanger)
		{
			if (stateChanger == null)
			{
				throw new ArgumentNullException("stateChanger");
			}
			this._stateChanger = stateChanger;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002FF4 File Offset: 0x000011F4
		public void OnStateApplied(ApplyBatchStateContext context)
		{
			if (context.NewState.IsFinal)
			{
				Dictionary<string, string> dictionary = context.Connection.AsJobStorageConnection().GetAllEntriesFromHash(string.Format("batch:{0}:continunations:finished:jobs", context.BatchId));
				dictionary = dictionary ?? new Dictionary<string, string>();
				foreach (KeyValuePair<string, string> keyValuePair in (context.Connection.AsJobStorageConnection().GetAllEntriesFromHash(string.Format("batch:{0}:continunations:succeeded:jobs", context.BatchId)) ?? new Dictionary<string, string>()))
				{
					dictionary.Add(keyValuePair.Key, (context.NewState is BatchSucceededState) ? keyValuePair.Value : null);
				}
				if (dictionary.Count == 0)
				{
					return;
				}
				foreach (KeyValuePair<string, string> keyValuePair2 in dictionary)
				{
					IState state;
					if (keyValuePair2.Value != null)
					{
						try
						{
							state = JsonConvert.DeserializeObject<IState>(keyValuePair2.Value, new JsonSerializerSettings
							{
								TypeNameHandling = TypeNameHandling.Objects
							});
							goto IL_011A;
						}
						catch (Exception ex)
						{
							state = new FailedState(ex)
							{
								Reason = "An error occurred while deserializing the continuation"
							};
							goto IL_011A;
						}
						goto IL_0108;
					}
					goto IL_0108;
					IL_011A:
					this._stateChanger.ChangeState(new StateChangeContext(context.Storage, context.Connection, keyValuePair2.Key, state, new string[] { AwaitingBatchState.StateName }));
					continue;
					IL_0108:
					state = new DeletedState
					{
						Reason = "Continuation condition was not satisfied"
					};
					goto IL_011A;
				}
			}
			if (context.NewState.IsFinal)
			{
				context.Transaction.ExpireHash(string.Format("batch:{0}:continunations:succeeded:jobs", context.BatchId), context.ExpirationTimeout);
				context.Transaction.ExpireHash(string.Format("batch:{0}:continunations:finished:jobs", context.BatchId), context.ExpirationTimeout);
				return;
			}
			context.Transaction.PersistHash(string.Format("batch:{0}:continunations:succeeded:jobs", context.BatchId));
			context.Transaction.PersistHash(string.Format("batch:{0}:continunations:finished:jobs", context.BatchId));
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000321C File Offset: 0x0000141C
		public void OnStateElection(ElectStateContext context)
		{
			AwaitingBatchState awaitingBatchState = context.CandidateState as AwaitingBatchState;
			if (awaitingBatchState == null)
			{
				return;
			}
			using (context.Connection.AcquireDistributedBatchLock(awaitingBatchState.BatchId, TimeSpan.FromMinutes(1.0)))
			{
				bool flag = false;
				IBatchState batchState = context.Connection.GetBatchState(awaitingBatchState.BatchId);
				if (batchState == null)
				{
					throw new InvalidOperationException(string.Format("Can't create a continuation for batch '{0}', because it doesn't exist!", awaitingBatchState.BatchId));
				}
				if (batchState.IsFinal)
				{
					flag = true;
					if (awaitingBatchState.Options != BatchContinuationOptions.OnlyOnSucceededState || batchState is BatchSucceededState)
					{
						context.CandidateState = awaitingBatchState.NextState;
					}
					else
					{
						context.CandidateState = new DeletedState
						{
							Reason = "Continuation condition was not satisfied"
						};
					}
				}
				using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
				{
					string text = ((awaitingBatchState.Options == BatchContinuationOptions.OnlyOnSucceededState) ? string.Format("batch:{0}:continunations:succeeded:jobs", awaitingBatchState.BatchId) : string.Format("batch:{0}:continunations:finished:jobs", awaitingBatchState.BatchId));
					writeOnlyTransaction.SetRangeInHash(text, new KeyValuePair<string, string>[]
					{
						new KeyValuePair<string, string>(context.BackgroundJob.Id, JsonConvert.SerializeObject(awaitingBatchState.NextState, Formatting.None, new JsonSerializerSettings
						{
							TypeNameHandling = TypeNameHandling.Objects
						}))
					});
					if (flag)
					{
						writeOnlyTransaction.AsJobStorageTransaction().ExpireHash(text, ApplyBatchStateContext.DefaultBatchExpirationTime);
					}
					writeOnlyTransaction.Commit();
				}
			}
		}

		// Token: 0x04000016 RID: 22
		private readonly IBackgroundJobStateChanger _stateChanger;
	}
}
