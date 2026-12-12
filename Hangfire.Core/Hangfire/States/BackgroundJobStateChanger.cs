using System;
using System.Linq;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire.States
{
	// Token: 0x0200006B RID: 107
	public class BackgroundJobStateChanger : IBackgroundJobStateChanger
	{
		// Token: 0x06000388 RID: 904 RVA: 0x00008900 File Offset: 0x00006B00
		public BackgroundJobStateChanger()
			: this(JobFilterProviders.Providers)
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00008910 File Offset: 0x00006B10
		public BackgroundJobStateChanger([NotNull] IJobFilterProvider filterProvider)
			: this(filterProvider, new CoreStateMachine())
		{
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00008920 File Offset: 0x00006B20
		internal BackgroundJobStateChanger([NotNull] IJobFilterProvider filterProvider, [NotNull] IStateMachine stateMachine)
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			this._coreStateMachine = stateMachine;
			this._stateMachine = new StateMachine(filterProvider, stateMachine);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00008950 File Offset: 0x00006B50
		public IState ChangeState(StateChangeContext context)
		{
			IState state;
			using (context.Connection.AcquireDistributedJobLock(context.BackgroundJobId, BackgroundJobStateChanger.JobLockTimeout))
			{
				JobData jobData = BackgroundJobStateChanger.GetJobData(context);
				if (jobData == null)
				{
					state = null;
				}
				else if (context.ExpectedStates != null && !context.ExpectedStates.Contains(jobData.State, StringComparer.OrdinalIgnoreCase))
				{
					state = null;
				}
				else
				{
					IState state2 = context.NewState;
					try
					{
						jobData.EnsureLoaded();
					}
					catch (JobLoadException ex)
					{
						if (!state2.IgnoreJobLoadException)
						{
							state2 = new FailedState(ex.InnerException)
							{
								Reason = string.Format("Can not change the state to '{0}': target method was not found.", state2.Name)
							};
						}
					}
					BackgroundJob backgroundJob = new BackgroundJob(context.BackgroundJobId, jobData.Job, jobData.CreatedAt);
					state2 = this.ChangeState(context, backgroundJob, state2, jobData.State);
					state = state2;
				}
			}
			return state;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00008A58 File Offset: 0x00006C58
		private IState ChangeState(StateChangeContext context, BackgroundJob backgroundJob, IState toState, string oldStateName)
		{
			Exception ex = null;
			for (int i = 0; i < 10; i++)
			{
				try
				{
					using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
					{
						ApplyStateContext applyStateContext = new ApplyStateContext(context.Storage, context.Connection, writeOnlyTransaction, backgroundJob, toState, oldStateName);
						IState state = this._stateMachine.ApplyState(applyStateContext);
						writeOnlyTransaction.Commit();
						return state;
					}
				}
				catch (Exception ex)
				{
				}
			}
			FailedState failedState = new FailedState(ex)
			{
				Reason = string.Format("Failed to change state to a '{0}' one due to an exception after {1} retry attempts", toState.Name, 10)
			};
			using (IWriteOnlyTransaction writeOnlyTransaction2 = context.Connection.CreateWriteTransaction())
			{
				this._coreStateMachine.ApplyState(new ApplyStateContext(context.Storage, context.Connection, writeOnlyTransaction2, backgroundJob, failedState, oldStateName));
				writeOnlyTransaction2.Commit();
			}
			return failedState;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00008B68 File Offset: 0x00006D68
		private static JobData GetJobData(StateChangeContext context)
		{
			bool flag = true;
			JobData jobData;
			for (;;)
			{
				jobData = context.Connection.GetJobData(context.BackgroundJobId);
				if (!string.IsNullOrEmpty((jobData != null) ? jobData.State : null))
				{
					break;
				}
				if (context.CancellationToken.IsCancellationRequested || context.CancellationToken == CancellationToken.None)
				{
					goto IL_005A;
				}
				Thread.Sleep(flag ? 0 : 100);
				flag = false;
			}
			return jobData;
			IL_005A:
			return null;
		}

		// Token: 0x04000102 RID: 258
		private const int MaxStateChangeAttempts = 10;

		// Token: 0x04000103 RID: 259
		private static readonly TimeSpan JobLockTimeout = TimeSpan.FromMinutes(15.0);

		// Token: 0x04000104 RID: 260
		private readonly IStateMachine _coreStateMachine;

		// Token: 0x04000105 RID: 261
		private readonly IStateMachine _stateMachine;
	}
}
