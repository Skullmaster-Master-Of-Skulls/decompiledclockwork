using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire.States
{
	// Token: 0x0200005D RID: 93
	public class StateMachine : IStateMachine
	{
		// Token: 0x06000324 RID: 804 RVA: 0x00007EE0 File Offset: 0x000060E0
		public StateMachine([NotNull] IJobFilterProvider filterProvider)
			: this(filterProvider, new CoreStateMachine())
		{
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00007EF0 File Offset: 0x000060F0
		internal StateMachine([NotNull] IJobFilterProvider filterProvider, [NotNull] IStateMachine innerStateMachine)
		{
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			if (innerStateMachine == null)
			{
				throw new ArgumentNullException("innerStateMachine");
			}
			this._filterProvider = filterProvider;
			this._innerStateMachine = innerStateMachine;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00007F28 File Offset: 0x00006128
		public IState ApplyState(ApplyStateContext initialContext)
		{
			JobFilterInfo filters = this.GetFilters(initialContext.BackgroundJob.Job);
			IList<IElectStateFilter> electStateFilters = filters.ElectStateFilters;
			IList<IApplyStateFilter> applyStateFilters = filters.ApplyStateFilters;
			ElectStateContext electStateContext = new ElectStateContext(initialContext);
			foreach (IElectStateFilter electStateFilter in electStateFilters)
			{
				electStateFilter.OnStateElection(electStateContext);
			}
			foreach (IState state in electStateContext.TraversedStates)
			{
				initialContext.Transaction.AddJobState(electStateContext.BackgroundJob.Id, state);
			}
			ApplyStateContext applyStateContext = new ApplyStateContext(initialContext.Transaction, electStateContext)
			{
				JobExpirationTimeout = initialContext.JobExpirationTimeout
			};
			foreach (IApplyStateFilter applyStateFilter in applyStateFilters)
			{
				applyStateFilter.OnStateUnapplied(applyStateContext, applyStateContext.Transaction);
			}
			foreach (IApplyStateFilter applyStateFilter2 in applyStateFilters)
			{
				applyStateFilter2.OnStateApplied(applyStateContext, applyStateContext.Transaction);
			}
			return this._innerStateMachine.ApplyState(applyStateContext);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000809C File Offset: 0x0000629C
		private JobFilterInfo GetFilters(Job job)
		{
			return new JobFilterInfo(this._filterProvider.GetFilters(job));
		}

		// Token: 0x040000D9 RID: 217
		private readonly IJobFilterProvider _filterProvider;

		// Token: 0x040000DA RID: 218
		private readonly IStateMachine _innerStateMachine;
	}
}
