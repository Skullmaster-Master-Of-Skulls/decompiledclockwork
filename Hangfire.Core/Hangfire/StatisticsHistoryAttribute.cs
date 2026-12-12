using System;
using System.Globalization;
using Hangfire.Common;
using Hangfire.States;

namespace Hangfire
{
	// Token: 0x0200003A RID: 58
	public sealed class StatisticsHistoryAttribute : JobFilterAttribute, IElectStateFilter
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x00006B88 File Offset: 0x00004D88
		public StatisticsHistoryAttribute()
		{
			base.Order = 30;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00006B98 File Offset: 0x00004D98
		public void OnStateElection(ElectStateContext context)
		{
			if (context.CandidateState.Name == SucceededState.StateName)
			{
				context.Transaction.IncrementCounter(string.Format("stats:succeeded:{0}", DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)), DateTime.UtcNow.AddMonths(1) - DateTime.UtcNow);
				context.Transaction.IncrementCounter(string.Format("stats:succeeded:{0}", DateTime.UtcNow.ToString("yyyy-MM-dd-HH")), TimeSpan.FromDays(1.0));
				return;
			}
			if (context.CandidateState.Name == FailedState.StateName)
			{
				context.Transaction.IncrementCounter(string.Format("stats:failed:{0}", DateTime.UtcNow.ToString("yyyy-MM-dd")), DateTime.UtcNow.AddMonths(1) - DateTime.UtcNow);
				context.Transaction.IncrementCounter(string.Format("stats:failed:{0}", DateTime.UtcNow.ToString("yyyy-MM-dd-HH")), TimeSpan.FromDays(1.0));
			}
		}
	}
}
