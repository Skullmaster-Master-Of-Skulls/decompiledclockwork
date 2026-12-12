using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Hangfire.Annotations;
using Hangfire.States;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x02000023 RID: 35
	internal sealed class BatchStateMachine : IBatchStateMachine
	{
		// Token: 0x060000FE RID: 254 RVA: 0x0000541C File Offset: 0x0000361C
		public BatchStateMachine()
			: this(GlobalBatchFilters.BatchFilters, new StateMachine(GlobalBatchFilters.JobFilters))
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005433 File Offset: 0x00003633
		internal BatchStateMachine([NotNull] IBatchFilterProvider filterProvider, [NotNull] IStateMachine jobStateMachine)
		{
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			if (jobStateMachine == null)
			{
				throw new ArgumentNullException("jobStateMachine");
			}
			this._filterProvider = filterProvider;
			this._jobStateMachine = jobStateMachine;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005468 File Offset: 0x00003668
		public IBatchState ApplyState(ApplyBatchStateContext context)
		{
			ICollection<object> filters = this._filterProvider.GetFilters();
			List<IElectBatchStateFilter> list = filters.OfType<IElectBatchStateFilter>().ToList<IElectBatchStateFilter>();
			List<IApplyBatchStateFilter> list2 = filters.OfType<IApplyBatchStateFilter>().ToList<IApplyBatchStateFilter>();
			if (context.NewState != context.OldState && (context.OldState == null || !BatchStateMachine.IsInternalState(context.OldState)))
			{
				ElectBatchStateContext electBatchStateContext = new ElectBatchStateContext(context);
				foreach (IElectBatchStateFilter electBatchStateFilter in list)
				{
					electBatchStateFilter.OnStateElection(electBatchStateContext);
				}
				foreach (IBatchState batchState in electBatchStateContext.TraversedStates)
				{
					context.Transaction.AddBatchState(electBatchStateContext.BatchId, batchState);
				}
				context = new ApplyBatchStateContext(context.Storage, context.Connection, context.Transaction, context.BatchId, context.Batch, context.OldState, electBatchStateContext.CandidateState, context.BatchedJobs, context.BatchedBatches);
			}
			IBatchState batchState2 = this.RunStateAction(context);
			if (batchState2 != null && !batchState2.Name.Equals(context.NewState.Name, StringComparison.OrdinalIgnoreCase))
			{
				context = new ApplyBatchStateContext(context.Storage, context.Connection, context.Transaction, context.BatchId, context.Batch, context.OldState, batchState2, context.BatchedJobs, context.BatchedBatches);
			}
			if (context.OldState != context.NewState)
			{
				context.Transaction.AddBatchState(context.BatchId, context.NewState);
				context.Transaction.SetBatchState(context.BatchId, context.NewState);
				foreach (IApplyBatchStateFilter applyBatchStateFilter in list2)
				{
					applyBatchStateFilter.OnStateApplied(context);
				}
				if (context.NewState.IsFinal)
				{
					context.Transaction.ExpireBatch(context.BatchId, context.ExpirationTimeout);
				}
				else if (context.OldState != null)
				{
					context.Transaction.PersistBatch(context.BatchId);
				}
				if (!context.Connection.BatchStates.ContainsKey(context.BatchId))
				{
					context.Connection.BatchStates.Add(context.BatchId, context.NewState);
				}
				else
				{
					context.Connection.BatchStates[context.BatchId] = context.NewState;
				}
			}
			return context.NewState;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000056E8 File Offset: 0x000038E8
		private IBatchState RunStateAction(ApplyBatchStateContext context)
		{
			if (context.NewState.Action == CreatedJobAction.Start)
			{
				List<BatchedJob> list = new List<BatchedJob>();
				List<BatchedBatch> list2 = new List<BatchedBatch>();
				if (context.OldState != null || context.BatchedJobs == null)
				{
					list.AddRange(BatchStateMachine.GetCreatedJobs(context.Connection, context.BatchId));
				}
				if (context.OldState != null || context.BatchedBatches == null)
				{
					list2.AddRange(BatchStateMachine.GetCreatedBatches(context.Connection, context.BatchId));
				}
				if (context.BatchedJobs != null)
				{
					list.AddRange(context.BatchedJobs);
				}
				if (context.BatchedBatches != null)
				{
					list2.AddRange(context.BatchedBatches);
				}
				List<object> list3 = new List<object>(list.Count + list2.Count);
				list3.AddRange(list);
				list3.AddRange(list2);
				list3 = BatchStateMachine.SortContinuations(list3);
				Dictionary<string, IState> dictionary;
				Dictionary<string, IBatchState> dictionary2;
				this.ApplyStates(context, list3, out dictionary, out dictionary2);
				return BatchStateMachine.FillBatchSets(context, list, list2, dictionary, dictionary2);
			}
			if (context.NewState.Action == CreatedJobAction.Expire)
			{
				BatchStateMachine.FillCreatedJobsSet(context.Transaction, context.BatchId, context.NewState, context.BatchedJobs);
				BatchStateMachine.FillCreatedBatchesSet(context.Transaction, context.BatchId, context.NewState, context.BatchedBatches);
				BatchStateMachine.ExpireCreatedJobs(context.Connection, context.Transaction, context.BatchId, context.OldState, context.BatchedJobs, context.ExpirationTimeout);
				BatchStateMachine.ExpireCreatedBatches(context.Connection, context.Transaction, context.BatchId, context.OldState, context.BatchedBatches, context.ExpirationTimeout);
			}
			else
			{
				BatchStateMachine.FillCreatedJobsSet(context.Transaction, context.BatchId, context.NewState, context.BatchedJobs);
				BatchStateMachine.FillCreatedBatchesSet(context.Transaction, context.BatchId, context.NewState, context.BatchedBatches);
			}
			return null;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000058A4 File Offset: 0x00003AA4
		private static List<object> SortContinuations(List<object> createdItems)
		{
			BatchStateMachine.<>c__DisplayClass7_0 CS$<>8__locals1;
			CS$<>8__locals1.result = new List<object>(createdItems.Count);
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<string> hashSet2 = new HashSet<string>();
			CS$<>8__locals1.seenJobIds = new HashSet<string>();
			CS$<>8__locals1.seenBatchIds = new HashSet<string>();
			CS$<>8__locals1.pendingJobContinuations = new Dictionary<string, List<object>>();
			CS$<>8__locals1.pendingBatchContinuations = new Dictionary<string, List<object>>();
			foreach (object obj in createdItems)
			{
				BatchedJob batchedJob;
				BatchedBatch batchedBatch;
				if ((batchedJob = obj as BatchedJob) != null)
				{
					hashSet2.Add(batchedJob.BackgroundJob.Id);
				}
				else if ((batchedBatch = obj as BatchedBatch) != null)
				{
					hashSet.Add(batchedBatch.BatchId);
				}
			}
			foreach (object obj2 in createdItems)
			{
				BatchedJob batchedJob2;
				BatchedBatch batchedBatch2;
				if ((batchedJob2 = obj2 as BatchedJob) != null)
				{
					bool flag = true;
					AwaitingState awaitingState;
					AwaitingBatchState awaitingBatchState;
					if ((awaitingState = batchedJob2.InitialState as AwaitingState) != null)
					{
						if (hashSet2.Contains(awaitingState.ParentId) && !CS$<>8__locals1.seenJobIds.Contains(awaitingState.ParentId))
						{
							BatchStateMachine.<SortContinuations>g__AddJobContinuation7_2(awaitingState.ParentId, batchedJob2, ref CS$<>8__locals1);
							flag = false;
						}
					}
					else if ((awaitingBatchState = batchedJob2.InitialState as AwaitingBatchState) != null && hashSet.Contains(awaitingBatchState.BatchId) && !CS$<>8__locals1.seenBatchIds.Contains(awaitingBatchState.BatchId))
					{
						BatchStateMachine.<SortContinuations>g__AddBatchContinuation7_3(awaitingBatchState.BatchId, batchedJob2, ref CS$<>8__locals1);
						flag = false;
					}
					if (flag)
					{
						BatchStateMachine.<SortContinuations>g__AddJob7_1(batchedJob2, ref CS$<>8__locals1);
					}
				}
				else if ((batchedBatch2 = obj2 as BatchedBatch) != null)
				{
					bool flag2 = true;
					BatchAwaitingState batchAwaitingState;
					BatchAwaitingJobState batchAwaitingJobState;
					if ((batchAwaitingState = batchedBatch2.InitialState as BatchAwaitingState) != null)
					{
						if (hashSet.Contains(batchAwaitingState.ParentBatchId) && !CS$<>8__locals1.seenBatchIds.Contains(batchAwaitingState.ParentBatchId))
						{
							BatchStateMachine.<SortContinuations>g__AddBatchContinuation7_3(batchAwaitingState.ParentBatchId, batchedBatch2, ref CS$<>8__locals1);
							flag2 = false;
						}
					}
					else if ((batchAwaitingJobState = batchedBatch2.InitialState as BatchAwaitingJobState) != null && hashSet2.Contains(batchAwaitingJobState.AntecedentId) && !CS$<>8__locals1.seenJobIds.Contains(batchAwaitingJobState.AntecedentId))
					{
						BatchStateMachine.<SortContinuations>g__AddJobContinuation7_2(batchAwaitingJobState.AntecedentId, batchedBatch2, ref CS$<>8__locals1);
						flag2 = false;
					}
					if (flag2)
					{
						BatchStateMachine.<SortContinuations>g__AddBatch7_0(batchedBatch2, ref CS$<>8__locals1);
					}
				}
			}
			return CS$<>8__locals1.result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005B38 File Offset: 0x00003D38
		private void ApplyStates(ApplyBatchStateContext context, List<object> createdItems, out Dictionary<string, IState> appliedJobStates, out Dictionary<string, IBatchState> appliedBatchStates)
		{
			appliedJobStates = new Dictionary<string, IState>();
			appliedBatchStates = new Dictionary<string, IBatchState>();
			foreach (object obj in createdItems)
			{
				BatchedJob batchedJob;
				BatchedBatch batchedBatch;
				if ((batchedJob = obj as BatchedJob) != null)
				{
					IState state = this._jobStateMachine.ApplyState(new ApplyStateContext(context.Storage, context.Connection, context.Transaction, batchedJob.BackgroundJob, batchedJob.InitialState, null));
					if (!context.Connection.JobStates.ContainsKey(batchedJob.BackgroundJob.Id))
					{
						context.Connection.JobStates.Add(batchedJob.BackgroundJob.Id, state);
					}
					else
					{
						context.Connection.JobStates[batchedJob.BackgroundJob.Id] = state;
					}
					if (state != null)
					{
						appliedJobStates.Add(batchedJob.BackgroundJob.Id, state);
						if (state.IsFinal)
						{
							context.Transaction.ExpireJob(batchedJob.BackgroundJob.Id, context.ExpirationTimeout);
						}
					}
				}
				else if ((batchedBatch = obj as BatchedBatch) != null)
				{
					IBatchState batchState = this.ApplyState(new ApplyBatchStateContext(context.Storage, context.Connection, context.Transaction, batchedBatch.BatchId, batchedBatch.Batch, null, batchedBatch.InitialState, batchedBatch.BatchedJobs, batchedBatch.BatchedBatches));
					if (batchState != null)
					{
						appliedBatchStates.Add(batchedBatch.BatchId, batchState);
					}
				}
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005CDC File Offset: 0x00003EDC
		private static IBatchState FillBatchSets(ApplyBatchStateContext context, ICollection<BatchedJob> createdJobs, ICollection<BatchedBatch> createdBatches, Dictionary<string, IState> appliedJobStates, Dictionary<string, IBatchState> appliedBatchStates)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			List<string> list5 = new List<string>();
			List<string> list6 = new List<string>();
			List<string> list7 = new List<string>();
			List<string> list8 = new List<string>();
			foreach (BatchedJob batchedJob in createdJobs)
			{
				string id = batchedJob.BackgroundJob.Id;
				if (appliedJobStates.ContainsKey(id))
				{
					IState state = appliedJobStates[id];
					if (state.IsFinal)
					{
						if (state is SucceededState)
						{
							list3.Add(id);
						}
						else
						{
							list4.Add(id);
						}
					}
					else if (state is ProcessingState)
					{
						list2.Add(id);
					}
					else
					{
						list.Add(id);
					}
				}
			}
			foreach (BatchedBatch batchedBatch in createdBatches)
			{
				string batchId = batchedBatch.BatchId;
				if (appliedBatchStates.ContainsKey(batchId))
				{
					IBatchState batchState = appliedBatchStates[batchId];
					if (batchState.IsFinal)
					{
						if (batchState is BatchSucceededState)
						{
							list7.Add(batchId);
						}
						else
						{
							list8.Add(batchId);
						}
					}
					else if (batchState is BatchStartedState)
					{
						list6.Add(batchId);
					}
					else
					{
						list5.Add(batchId);
					}
				}
			}
			if (list.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetPendingJobsSetKey(context.BatchId), list);
			}
			if (list2.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetProcessingJobsSetKey(context.BatchId), list2);
			}
			if (list3.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetSucceededJobsSetKey(context.BatchId), list3);
			}
			if (list4.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetFinishedJobsSetKey(context.BatchId), list4);
			}
			if (list5.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetPendingBatchesSetKey(context.BatchId), list5);
			}
			if (list6.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetProcessingBatchesSetKey(context.BatchId), list6);
			}
			if (list7.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetSucceededBatchesSetKey(context.BatchId), list7);
			}
			if (list8.Count > 0)
			{
				context.Transaction.AddRangeToSet(BatchHelper.GetFinishedBatchesSetKey(context.BatchId), list8);
			}
			long num = (long)(list.Count + list5.Count);
			long num2 = (long)(list2.Count + list6.Count);
			long num3 = (long)(list3.Count + list7.Count);
			long num4 = (long)(list4.Count + list8.Count);
			if (!BatchStateMachine.IsInternalState(context.OldState) || context.BatchedJobs == null)
			{
				context.Transaction.RemoveSet(string.Format("batch:{0}:created", context.BatchId));
				context.Transaction.RemoveHash(string.Format("batch:{0}:next-states", context.BatchId));
			}
			if (!BatchStateMachine.IsInternalState(context.OldState) || context.BatchedBatches == null)
			{
				context.Transaction.RemoveSet(string.Format("batch:{0}:created:batches", context.BatchId));
				context.Transaction.RemoveHash(string.Format("batch:{0}:next-states:batches", context.BatchId));
			}
			return BatchStateMachine.GetActualBatchState(context, num, num2, num3, num4);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000603C File Offset: 0x0000423C
		private static IBatchState GetActualBatchState(ApplyBatchStateContext context, long pendingCount, long processingCount, long succeededCount, long finishedCount)
		{
			if (pendingCount > 0L || processingCount > 0L)
			{
				return BatchStateMachine.CreateStartedState();
			}
			if (BatchStateMachine.IsInternalState(context.OldState))
			{
				pendingCount = context.Connection.GetSetCount(BatchHelper.GetPendingJobsSetKey(context.BatchId));
				if (pendingCount > 0L)
				{
					return BatchStateMachine.CreateStartedState();
				}
				processingCount += context.Connection.GetSetCount(BatchHelper.GetProcessingJobsSetKey(context.BatchId));
				if (processingCount > 0L)
				{
					return BatchStateMachine.CreateStartedState();
				}
				pendingCount = context.Connection.GetSetCount(BatchHelper.GetPendingBatchesSetKey(context.BatchId));
				if (pendingCount > 0L)
				{
					return BatchStateMachine.CreateStartedState();
				}
				processingCount = context.Connection.GetSetCount(BatchHelper.GetProcessingBatchesSetKey(context.BatchId));
				if (processingCount > 0L)
				{
					return BatchStateMachine.CreateStartedState();
				}
				succeededCount += context.Connection.GetSetCount(BatchHelper.GetSucceededJobsSetKey(context.BatchId));
				finishedCount += context.Connection.GetSetCount(BatchHelper.GetFinishedJobsSetKey(context.BatchId));
				succeededCount += context.Connection.GetSetCount(BatchHelper.GetSucceededBatchesSetKey(context.BatchId));
				finishedCount += context.Connection.GetSetCount(BatchHelper.GetFinishedBatchesSetKey(context.BatchId));
			}
			if (succeededCount > 0L && finishedCount == 0L)
			{
				return new BatchSucceededState
				{
					Reason = "All jobs were succeeded before batch was started"
				};
			}
			return new BatchCompletedState
			{
				Reason = "All jobs were finished before batch was started"
			};
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000618B File Offset: 0x0000438B
		private static IBatchState CreateStartedState()
		{
			return new BatchStartedState
			{
				Reason = "New pending or processing jobs added"
			};
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000061A0 File Offset: 0x000043A0
		private static void ExpireCreatedJobs(JobStorageConnection connection, JobStorageTransaction transaction, string batchId, IBatchState oldState, IReadOnlyCollection<BatchedJob> batchedJobs, TimeSpan expirationTime)
		{
			List<BatchedJob> list = new List<BatchedJob>();
			if (!BatchStateMachine.IsInternalState(oldState) || batchedJobs == null)
			{
				list.AddRange(BatchStateMachine.GetCreatedJobs(connection, batchId));
			}
			if (batchedJobs != null)
			{
				list.AddRange(batchedJobs);
			}
			foreach (BatchedJob batchedJob in list)
			{
				transaction.ExpireJob(batchedJob.BackgroundJob.Id, expirationTime);
			}
			transaction.ExpireSet(string.Format("batch:{0}:created", batchId), expirationTime);
			transaction.ExpireHash(string.Format("batch:{0}:next-states", batchId), expirationTime);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000624C File Offset: 0x0000444C
		private static void ExpireCreatedBatches(JobStorageConnection connection, JobStorageTransaction transaction, string batchId, IBatchState oldState, IReadOnlyCollection<BatchedBatch> batchedBatches, TimeSpan expirationTime)
		{
			List<BatchedBatch> list = new List<BatchedBatch>();
			if (!BatchStateMachine.IsInternalState(oldState) || batchedBatches == null)
			{
				list.AddRange(BatchStateMachine.GetCreatedBatches(connection, batchId));
			}
			if (batchedBatches != null)
			{
				list.AddRange(batchedBatches);
			}
			foreach (BatchedBatch batchedBatch in list)
			{
				transaction.ExpireBatch(batchedBatch.BatchId, expirationTime);
				BatchStateMachine.ExpireCreatedJobs(connection, transaction, batchedBatch.BatchId, oldState, batchedBatch.BatchedJobs, expirationTime);
				BatchStateMachine.ExpireCreatedBatches(connection, transaction, batchedBatch.BatchId, oldState, batchedBatch.BatchedBatches, expirationTime);
			}
			transaction.ExpireSet(string.Format("batch:{0}:created:batches", batchId), expirationTime);
			transaction.ExpireHash(string.Format("batch:{0}:next-states:batches", batchId), expirationTime);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006320 File Offset: 0x00004520
		private static void FillCreatedJobsSet(JobStorageTransaction transaction, string batchId, IBatchState newState, IReadOnlyCollection<BatchedJob> batchedJobs)
		{
			if (batchedJobs == null || batchedJobs.Count == 0)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			List<string> list = new List<string>();
			foreach (BatchedJob batchedJob in batchedJobs)
			{
				string id = batchedJob.BackgroundJob.Id;
				list.Add(id);
				if (newState.Action != CreatedJobAction.Expire)
				{
					dictionary.Add(id, JsonConvert.SerializeObject(batchedJob.InitialState, BatchStateMachine.StateSerializerSettings));
					transaction.PersistJob(id);
				}
			}
			transaction.AddRangeToSet(string.Format("batch:{0}:created", batchId), list);
			if (newState.Action != CreatedJobAction.Expire)
			{
				transaction.SetRangeInHash(string.Format("batch:{0}:next-states", batchId), dictionary);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000063E4 File Offset: 0x000045E4
		private static void FillCreatedBatchesSet(JobStorageTransaction transaction, string batchId, IBatchState newState, IReadOnlyCollection<BatchedBatch> batchedBatches)
		{
			if (batchedBatches == null || batchedBatches.Count == 0)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(batchedBatches.Count);
			List<string> list = new List<string>();
			foreach (BatchedBatch batchedBatch in batchedBatches)
			{
				string batchId2 = batchedBatch.BatchId;
				list.Add(batchId2);
				if (newState.Action != CreatedJobAction.Expire)
				{
					dictionary.Add(batchId2, JsonConvert.SerializeObject(batchedBatch.InitialState, BatchStateMachine.StateSerializerSettings));
				}
				BatchStateMachine.FillCreatedJobsSet(transaction, batchId2, newState, batchedBatch.BatchedJobs);
				BatchStateMachine.FillCreatedBatchesSet(transaction, batchId2, newState, batchedBatch.BatchedBatches);
			}
			transaction.AddRangeToSet(string.Format("batch:{0}:created:batches", batchId), list);
			if (newState.Action != CreatedJobAction.Expire)
			{
				transaction.SetRangeInHash(string.Format("batch:{0}:next-states:batches", batchId), dictionary);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000064C0 File Offset: 0x000046C0
		private static bool IsInternalState(IBatchState state)
		{
			return state is BatchStartedState || state is BatchCompletedState || state is BatchSucceededState;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000064E0 File Offset: 0x000046E0
		private static IReadOnlyCollection<BatchedJob> GetCreatedJobs(JobStorageConnection connection, string batchId)
		{
			List<BatchedJob> list = new List<BatchedJob>();
			HashSet<string> allItemsFromSet = connection.GetAllItemsFromSet(string.Format("batch:{0}:created", batchId));
			if (allItemsFromSet == null || allItemsFromSet.Count == 0)
			{
				return list;
			}
			Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("batch:{0}:next-states", batchId));
			foreach (string text in allItemsFromSet)
			{
				if (allEntriesFromHash != null && allEntriesFromHash.ContainsKey(text))
				{
					string text2 = allEntriesFromHash[text];
					JobData jobData = connection.GetJobData(text);
					if (jobData != null && jobData.State == null)
					{
						IState state = JsonConvert.DeserializeObject<IState>(text2, BatchStateMachine.StateSerializerSettings);
						BackgroundJob backgroundJob = new BackgroundJob(text, jobData.Job, jobData.CreatedAt);
						list.Add(new BatchedJob(backgroundJob, state));
					}
				}
			}
			return list;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000065C4 File Offset: 0x000047C4
		private static IReadOnlyCollection<BatchedBatch> GetCreatedBatches(JobStorageConnection connection, string batchId)
		{
			List<BatchedBatch> list = new List<BatchedBatch>();
			HashSet<string> allItemsFromSet = connection.GetAllItemsFromSet(string.Format("batch:{0}:created:batches", batchId));
			if (allItemsFromSet == null || allItemsFromSet.Count == 0)
			{
				return list;
			}
			Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("batch:{0}:next-states:batches", batchId));
			foreach (string text in allItemsFromSet)
			{
				if (allEntriesFromHash != null && allEntriesFromHash.ContainsKey(text))
				{
					string text2 = allEntriesFromHash[text];
					IReadOnlyDictionary<string, string> batch = connection.GetBatch(text);
					IBatchState batchState = connection.GetBatchState(text);
					if (batch != null && batchState == null)
					{
						IBatchState batchState2 = JsonConvert.DeserializeObject<IBatchState>(text2, BatchStateMachine.StateSerializerSettings);
						list.Add(new BatchedBatch(text, batch, batchState2, null, null));
					}
				}
			}
			return list;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000066B4 File Offset: 0x000048B4
		[CompilerGenerated]
		internal static void <SortContinuations>g__AddBatch7_0(BatchedBatch batch, ref BatchStateMachine.<>c__DisplayClass7_0 A_1)
		{
			A_1.result.Add(batch);
			A_1.seenBatchIds.Add(batch.BatchId);
			if (A_1.pendingBatchContinuations.ContainsKey(batch.BatchId))
			{
				foreach (object obj in A_1.pendingBatchContinuations[batch.BatchId])
				{
					BatchedJob batchedJob;
					BatchedBatch batchedBatch;
					if ((batchedJob = obj as BatchedJob) != null)
					{
						BatchStateMachine.<SortContinuations>g__AddJob7_1(batchedJob, ref A_1);
					}
					else if ((batchedBatch = obj as BatchedBatch) != null)
					{
						BatchStateMachine.<SortContinuations>g__AddBatch7_0(batchedBatch, ref A_1);
					}
				}
				A_1.pendingBatchContinuations.Remove(batch.BatchId);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006774 File Offset: 0x00004974
		[CompilerGenerated]
		internal static void <SortContinuations>g__AddJob7_1(BatchedJob job, ref BatchStateMachine.<>c__DisplayClass7_0 A_1)
		{
			A_1.result.Add(job);
			A_1.seenJobIds.Add(job.BackgroundJob.Id);
			if (A_1.pendingJobContinuations.ContainsKey(job.BackgroundJob.Id))
			{
				foreach (object obj in A_1.pendingJobContinuations[job.BackgroundJob.Id])
				{
					BatchedJob batchedJob;
					BatchedBatch batchedBatch;
					if ((batchedJob = obj as BatchedJob) != null)
					{
						BatchStateMachine.<SortContinuations>g__AddJob7_1(batchedJob, ref A_1);
					}
					else if ((batchedBatch = obj as BatchedBatch) != null)
					{
						BatchStateMachine.<SortContinuations>g__AddBatch7_0(batchedBatch, ref A_1);
					}
				}
				A_1.pendingJobContinuations.Remove(job.BackgroundJob.Id);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006848 File Offset: 0x00004A48
		[CompilerGenerated]
		internal static void <SortContinuations>g__AddJobContinuation7_2(string parentId, object item, ref BatchStateMachine.<>c__DisplayClass7_0 A_2)
		{
			if (!A_2.pendingJobContinuations.ContainsKey(parentId))
			{
				A_2.pendingJobContinuations.Add(parentId, new List<object>());
			}
			A_2.pendingJobContinuations[parentId].Add(item);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000687B File Offset: 0x00004A7B
		[CompilerGenerated]
		internal static void <SortContinuations>g__AddBatchContinuation7_3(string parentId, object item, ref BatchStateMachine.<>c__DisplayClass7_0 A_2)
		{
			if (!A_2.pendingBatchContinuations.ContainsKey(parentId))
			{
				A_2.pendingBatchContinuations.Add(parentId, new List<object>());
			}
			A_2.pendingBatchContinuations[parentId].Add(item);
		}

		// Token: 0x0400005E RID: 94
		private static readonly JsonSerializerSettings StateSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.Objects,
			DefaultValueHandling = DefaultValueHandling.Ignore
		};

		// Token: 0x0400005F RID: 95
		private readonly IBatchFilterProvider _filterProvider;

		// Token: 0x04000060 RID: 96
		private readonly IStateMachine _jobStateMachine;
	}
}
