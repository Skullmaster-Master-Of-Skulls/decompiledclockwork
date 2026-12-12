using System;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire
{
	// Token: 0x02000019 RID: 25
	public interface IRecurringJobManager
	{
		// Token: 0x060000CC RID: 204
		void AddOrUpdate([NotNull] string recurringJobId, [NotNull] Job job, [NotNull] string cronExpression, [NotNull] RecurringJobOptions options);

		// Token: 0x060000CD RID: 205
		void Trigger([NotNull] string recurringJobId);

		// Token: 0x060000CE RID: 206
		void RemoveIfExists([NotNull] string recurringJobId);
	}
}
