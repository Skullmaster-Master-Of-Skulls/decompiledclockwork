using System;
using Hangfire.Annotations;

namespace Hangfire.States
{
	// Token: 0x02000059 RID: 89
	internal class CoreStateMachine : IStateMachine
	{
		// Token: 0x06000315 RID: 789 RVA: 0x00007CF0 File Offset: 0x00005EF0
		public CoreStateMachine()
			: this(new Func<JobStorage, StateHandlerCollection>(CoreStateMachine.GetStateHandlers))
		{
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00007D04 File Offset: 0x00005F04
		internal CoreStateMachine([NotNull] Func<JobStorage, StateHandlerCollection> stateHandlersThunk)
		{
			if (stateHandlersThunk == null)
			{
				throw new ArgumentNullException("stateHandlersThunk");
			}
			this._stateHandlersThunk = stateHandlersThunk;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00007D24 File Offset: 0x00005F24
		public IState ApplyState(ApplyStateContext context)
		{
			StateHandlerCollection stateHandlerCollection = this._stateHandlersThunk(context.Storage);
			foreach (IStateHandler stateHandler in stateHandlerCollection.GetHandlers(context.OldStateName))
			{
				stateHandler.Unapply(context, context.Transaction);
			}
			context.Transaction.SetJobState(context.BackgroundJob.Id, context.NewState);
			foreach (IStateHandler stateHandler2 in stateHandlerCollection.GetHandlers(context.NewState.Name))
			{
				stateHandler2.Apply(context, context.Transaction);
			}
			if (context.NewState.IsFinal)
			{
				context.Transaction.ExpireJob(context.BackgroundJob.Id, context.JobExpirationTimeout);
			}
			else
			{
				context.Transaction.PersistJob(context.BackgroundJob.Id);
			}
			return context.NewState;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00007E54 File Offset: 0x00006054
		private static StateHandlerCollection GetStateHandlers(JobStorage storage)
		{
			StateHandlerCollection stateHandlerCollection = new StateHandlerCollection();
			stateHandlerCollection.AddRange(GlobalStateHandlers.Handlers);
			stateHandlerCollection.AddRange(storage.GetStateHandlers());
			return stateHandlerCollection;
		}

		// Token: 0x040000D5 RID: 213
		private readonly Func<JobStorage, StateHandlerCollection> _stateHandlersThunk;
	}
}
