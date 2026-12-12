using System;
using System.Collections.Generic;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.States;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire
{
	// Token: 0x0200001E RID: 30
	public class ContinuationsSupportAttribute : JobFilterAttribute, IElectStateFilter, IApplyStateFilter
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x000046E8 File Offset: 0x000028E8
		public ContinuationsSupportAttribute()
			: this(new HashSet<string>
			{
				DeletedState.StateName,
				SucceededState.StateName
			})
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004710 File Offset: 0x00002910
		public ContinuationsSupportAttribute(HashSet<string> knownFinalStates)
			: this(knownFinalStates, new BackgroundJobStateChanger())
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004720 File Offset: 0x00002920
		public ContinuationsSupportAttribute([NotNull] HashSet<string> knownFinalStates, [NotNull] IBackgroundJobStateChanger stateChanger)
		{
			if (knownFinalStates == null)
			{
				throw new ArgumentNullException("knownFinalStates");
			}
			if (stateChanger == null)
			{
				throw new ArgumentNullException("stateChanger");
			}
			this._knownFinalStates = knownFinalStates;
			this._stateChanger = stateChanger;
			base.Order = 1000;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004774 File Offset: 0x00002974
		public void OnStateElection(ElectStateContext context)
		{
			AwaitingState awaitingState = context.CandidateState as AwaitingState;
			if (awaitingState != null)
			{
				this.AddContinuation(context, awaitingState);
				return;
			}
			if (this._knownFinalStates.Contains(context.CandidateState.Name))
			{
				this.ExecuteContinuationsIfExist(context);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000047C4 File Offset: 0x000029C4
		public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
			AwaitingState awaitingState = context.NewState as AwaitingState;
			if (awaitingState != null)
			{
				context.JobExpirationTimeout = awaitingState.Expiration;
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000047F4 File Offset: 0x000029F4
		private void AddContinuation(ElectStateContext context, AwaitingState awaitingState)
		{
			IStorageConnection connection = context.Connection;
			string parentId = awaitingState.ParentId;
			using (connection.AcquireDistributedJobLock(parentId, ContinuationsSupportAttribute.AddJobLockTimeout))
			{
				List<ContinuationsSupportAttribute.Continuation> continuations = ContinuationsSupportAttribute.GetContinuations(connection, parentId);
				if (!continuations.Exists((ContinuationsSupportAttribute.Continuation x) => x.JobId == context.BackgroundJob.Id))
				{
					continuations.Add(new ContinuationsSupportAttribute.Continuation
					{
						JobId = context.BackgroundJob.Id,
						Options = awaitingState.Options
					});
					ContinuationsSupportAttribute.SetContinuations(connection, parentId, continuations);
				}
				if (connection.GetJobData(parentId) == null)
				{
					throw new InvalidOperationException(string.Format("Can not add a continuation: parent background job '{0}' does not exist.", parentId));
				}
				StateData stateData = connection.GetStateData(parentId);
				if (stateData != null && this._knownFinalStates.Contains(stateData.Name))
				{
					bool flag = !awaitingState.Options.HasFlag(JobContinuationOptions.OnlyOnSucceededState) || stateData.Name == SucceededState.StateName;
					ElectStateContext context2 = context;
					IState state2;
					if (!flag)
					{
						IState state = new DeletedState
						{
							Reason = "Continuation condition was not met"
						};
						state2 = state;
					}
					else
					{
						state2 = awaitingState.NextState;
					}
					context2.CandidateState = state2;
				}
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004964 File Offset: 0x00002B64
		private void ExecuteContinuationsIfExist(ElectStateContext context)
		{
			List<ContinuationsSupportAttribute.Continuation> continuations = ContinuationsSupportAttribute.GetContinuations(context.Connection, context.BackgroundJob.Id);
			Dictionary<string, IState> dictionary = new Dictionary<string, IState>();
			foreach (ContinuationsSupportAttribute.Continuation continuation in continuations)
			{
				if (!string.IsNullOrWhiteSpace(continuation.JobId))
				{
					StateData continuaionState = ContinuationsSupportAttribute.GetContinuaionState(context, continuation.JobId, ContinuationsSupportAttribute.ContinuationStateFetchTimeout);
					if (continuaionState != null && !(continuaionState.Name != AwaitingState.StateName))
					{
						IState state;
						if (continuation.Options.HasFlag(JobContinuationOptions.OnlyOnSucceededState) && context.CandidateState.Name != SucceededState.StateName)
						{
							state = new DeletedState
							{
								Reason = "Continuation condition was not met"
							};
						}
						else
						{
							try
							{
								state = JsonConvert.DeserializeObject<IState>(continuaionState.Data["NextState"], new JsonSerializerSettings
								{
									TypeNameHandling = TypeNameHandling.Objects
								});
							}
							catch (Exception ex)
							{
								state = new FailedState(ex)
								{
									Reason = "An error occurred while deserializing the continuation"
								};
							}
						}
						if (!dictionary.ContainsKey(continuation.JobId))
						{
							dictionary.Add(continuation.JobId, state);
						}
					}
				}
			}
			foreach (KeyValuePair<string, IState> keyValuePair in dictionary)
			{
				this._stateChanger.ChangeState(new StateChangeContext(context.Storage, context.Connection, keyValuePair.Key, keyValuePair.Value, new string[] { AwaitingState.StateName }));
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004B64 File Offset: 0x00002D64
		private static StateData GetContinuaionState(ElectStateContext context, string continuationJobId, TimeSpan timeout)
		{
			StateData stateData = null;
			DateTime utcNow = DateTime.UtcNow;
			bool flag = true;
			for (;;)
			{
				JobData jobData = context.Connection.GetJobData(continuationJobId);
				if (jobData == null)
				{
					break;
				}
				stateData = context.Connection.GetStateData(continuationJobId);
				if (stateData != null)
				{
					return stateData;
				}
				if (DateTime.UtcNow - jobData.CreatedAt > ContinuationsSupportAttribute.ContinuationInvalidTimeout)
				{
					goto Block_3;
				}
				if (DateTime.UtcNow >= utcNow.Add(timeout))
				{
					goto Block_4;
				}
				Thread.Sleep(flag ? 0 : 1);
				flag = false;
			}
			ContinuationsSupportAttribute.Logger.Warn(string.Format("Can not start continuation '{0}' for background job '{1}': continuation does not exist.", continuationJobId, context.BackgroundJob.Id));
			return stateData;
			Block_3:
			ContinuationsSupportAttribute.Logger.Warn(string.Format("Continuation '{0}' has been ignored: it was deemed to be aborted, because its state is still non-initialized.", continuationJobId));
			return stateData;
			Block_4:
			throw new TimeoutException(string.Format("Can not start continuation '{0}' for background job '{1}': timeout expired while trying to fetch continuation state.", continuationJobId, context.BackgroundJob.Id));
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004C50 File Offset: 0x00002E50
		private static void SetContinuations(IStorageConnection connection, string jobId, List<ContinuationsSupportAttribute.Continuation> continuations)
		{
			connection.SetJobParameter(jobId, "Continuations", JobHelper.ToJson(continuations));
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004C64 File Offset: 0x00002E64
		private static List<ContinuationsSupportAttribute.Continuation> GetContinuations(IStorageConnection connection, string jobId)
		{
			return JobHelper.FromJson<List<ContinuationsSupportAttribute.Continuation>>(connection.GetJobParameter(jobId, "Continuations")) ?? new List<ContinuationsSupportAttribute.Continuation>();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00004C84 File Offset: 0x00002E84
		void IApplyStateFilter.OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
		}

		// Token: 0x0400004E RID: 78
		private static readonly TimeSpan AddJobLockTimeout = TimeSpan.FromMinutes(1.0);

		// Token: 0x0400004F RID: 79
		private static readonly TimeSpan ContinuationStateFetchTimeout = TimeSpan.FromSeconds(30.0);

		// Token: 0x04000050 RID: 80
		private static readonly TimeSpan ContinuationInvalidTimeout = TimeSpan.FromMinutes(15.0);

		// Token: 0x04000051 RID: 81
		private static readonly ILog Logger = LogProvider.For<ContinuationsSupportAttribute>();

		// Token: 0x04000052 RID: 82
		private readonly HashSet<string> _knownFinalStates;

		// Token: 0x04000053 RID: 83
		private readonly IBackgroundJobStateChanger _stateChanger;

		// Token: 0x02000189 RID: 393
		internal struct Continuation
		{
			// Token: 0x17000337 RID: 823
			// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00023088 File Offset: 0x00021288
			// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00023090 File Offset: 0x00021290
			public string JobId { get; set; }

			// Token: 0x17000338 RID: 824
			// (get) Token: 0x06000B40 RID: 2880 RVA: 0x0002309C File Offset: 0x0002129C
			// (set) Token: 0x06000B41 RID: 2881 RVA: 0x000230A4 File Offset: 0x000212A4
			public JobContinuationOptions Options { get; set; }
		}
	}
}
