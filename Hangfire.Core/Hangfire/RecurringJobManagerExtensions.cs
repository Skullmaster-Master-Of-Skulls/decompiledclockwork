using System;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire
{
	// Token: 0x0200001C RID: 28
	public static class RecurringJobManagerExtensions
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00004600 File Offset: 0x00002800
		public static void AddOrUpdate([NotNull] this IRecurringJobManager manager, [NotNull] string recurringJobId, [NotNull] Job job, [NotNull] string cronExpression)
		{
			manager.AddOrUpdate(recurringJobId, job, cronExpression, TimeZoneInfo.Utc);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004610 File Offset: 0x00002810
		public static void AddOrUpdate([NotNull] this IRecurringJobManager manager, [NotNull] string recurringJobId, [NotNull] Job job, [NotNull] string cronExpression, [NotNull] TimeZoneInfo timeZone)
		{
			manager.AddOrUpdate(recurringJobId, job, cronExpression, timeZone, "default");
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004624 File Offset: 0x00002824
		public static void AddOrUpdate([NotNull] this IRecurringJobManager manager, [NotNull] string recurringJobId, [NotNull] Job job, [NotNull] string cronExpression, [NotNull] TimeZoneInfo timeZone, [NotNull] string queue)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (timeZone == null)
			{
				throw new ArgumentNullException("timeZone");
			}
			if (queue == null)
			{
				throw new ArgumentNullException("queue");
			}
			manager.AddOrUpdate(recurringJobId, job, cronExpression, new RecurringJobOptions
			{
				QueueName = queue,
				TimeZone = timeZone
			});
		}
	}
}
