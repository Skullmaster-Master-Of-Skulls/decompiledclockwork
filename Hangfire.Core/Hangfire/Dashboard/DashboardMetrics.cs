using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B3 RID: 179
	public static class DashboardMetrics
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		static DashboardMetrics()
		{
			DashboardMetrics.AddMetric(DashboardMetrics.ServerCount);
			DashboardMetrics.AddMetric(DashboardMetrics.RecurringJobCount);
			DashboardMetrics.AddMetric(DashboardMetrics.RetriesCount);
			DashboardMetrics.AddMetric(DashboardMetrics.EnqueuedCountOrNull);
			DashboardMetrics.AddMetric(DashboardMetrics.FailedCountOrNull);
			DashboardMetrics.AddMetric(DashboardMetrics.EnqueuedAndQueueCount);
			DashboardMetrics.AddMetric(DashboardMetrics.ScheduledCount);
			DashboardMetrics.AddMetric(DashboardMetrics.ProcessingCount);
			DashboardMetrics.AddMetric(DashboardMetrics.SucceededCount);
			DashboardMetrics.AddMetric(DashboardMetrics.FailedCount);
			DashboardMetrics.AddMetric(DashboardMetrics.DeletedCount);
			DashboardMetrics.AddMetric(DashboardMetrics.AwaitingCount);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0000BC38 File Offset: 0x00009E38
		public static void AddMetric([NotNull] DashboardMetric metric)
		{
			if (metric == null)
			{
				throw new ArgumentNullException("metric");
			}
			Dictionary<string, DashboardMetric> metrics = DashboardMetrics.Metrics;
			lock (metrics)
			{
				DashboardMetrics.Metrics[metric.Name] = metric;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000BC9C File Offset: 0x00009E9C
		public static IEnumerable<DashboardMetric> GetMetrics()
		{
			Dictionary<string, DashboardMetric> metrics = DashboardMetrics.Metrics;
			IEnumerable<DashboardMetric> enumerable;
			lock (metrics)
			{
				enumerable = DashboardMetrics.Metrics.Values.ToList<DashboardMetric>();
			}
			return enumerable;
		}

		// Token: 0x04000182 RID: 386
		private static readonly Dictionary<string, DashboardMetric> Metrics = new Dictionary<string, DashboardMetric>();

		// Token: 0x04000183 RID: 387
		public static readonly DashboardMetric ServerCount = new DashboardMetric("servers:count", "Metrics_Servers", (RazorPage page) => new Metric(page.Statistics.Servers)
		{
			Style = ((page.Statistics.Servers == 0L) ? MetricStyle.Warning : MetricStyle.Default),
			Highlighted = (page.Statistics.Servers == 0L),
			Title = ((page.Statistics.Servers == 0L) ? "No active servers found. Jobs will not be processed." : null)
		});

		// Token: 0x04000184 RID: 388
		public static readonly DashboardMetric RecurringJobCount = new DashboardMetric("recurring:count", "Metrics_RecurringJobs", (RazorPage page) => new Metric(page.Statistics.Recurring));

		// Token: 0x04000185 RID: 389
		public static readonly DashboardMetric RetriesCount = new DashboardMetric("retries:count", "Metrics_Retries", delegate(RazorPage page)
		{
			long setCount;
			using (IStorageConnection connection = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection == null)
				{
					return null;
				}
				setCount = jobStorageConnection.GetSetCount("retries");
			}
			return new Metric(setCount)
			{
				Style = ((setCount > 0L) ? MetricStyle.Warning : MetricStyle.Default)
			};
		});

		// Token: 0x04000186 RID: 390
		public static readonly DashboardMetric EnqueuedCountOrNull = new DashboardMetric("enqueued:count-or-null", "Metrics_EnqueuedCountOrNull", delegate(RazorPage page)
		{
			if (page.Statistics.Enqueued <= 0L && page.Statistics.Failed != 0L)
			{
				return null;
			}
			return new Metric(page.Statistics.Enqueued)
			{
				Style = ((page.Statistics.Enqueued > 0L) ? MetricStyle.Info : MetricStyle.Default),
				Highlighted = (page.Statistics.Enqueued > 0L && page.Statistics.Failed == 0L)
			};
		});

		// Token: 0x04000187 RID: 391
		public static readonly DashboardMetric FailedCountOrNull = new DashboardMetric("failed:count-or-null", "Metrics_FailedJobs", delegate(RazorPage page)
		{
			if (page.Statistics.Failed <= 0L)
			{
				return null;
			}
			return new Metric(page.Statistics.Failed)
			{
				Style = MetricStyle.Danger,
				Highlighted = true,
				Title = string.Format(Strings.Metrics_FailedCountOrNull, page.Statistics.Failed)
			};
		});

		// Token: 0x04000188 RID: 392
		public static readonly DashboardMetric EnqueuedAndQueueCount = new DashboardMetric("enqueued-queues:count", "Metrics_EnqueuedQueuesCount", (RazorPage page) => new Metric(string.Format("{0:N0} / {1:N0}", page.Statistics.Enqueued, page.Statistics.Queues))
		{
			IntValue = page.Statistics.Enqueued,
			Style = ((page.Statistics.Enqueued > 0L) ? MetricStyle.Info : MetricStyle.Default),
			Highlighted = (page.Statistics.Enqueued > 0L)
		});

		// Token: 0x04000189 RID: 393
		public static readonly DashboardMetric ScheduledCount = new DashboardMetric("scheduled:count", "Metrics_ScheduledJobs", (RazorPage page) => new Metric(page.Statistics.Scheduled)
		{
			Style = ((page.Statistics.Scheduled > 0L) ? MetricStyle.Info : MetricStyle.Default)
		});

		// Token: 0x0400018A RID: 394
		public static readonly DashboardMetric ProcessingCount = new DashboardMetric("processing:count", "Metrics_ProcessingJobs", (RazorPage page) => new Metric(page.Statistics.Processing)
		{
			Style = ((page.Statistics.Processing > 0L) ? MetricStyle.Warning : MetricStyle.Default)
		});

		// Token: 0x0400018B RID: 395
		public static readonly DashboardMetric SucceededCount = new DashboardMetric("succeeded:count", "Metrics_SucceededJobs", (RazorPage page) => new Metric(page.Statistics.Succeeded));

		// Token: 0x0400018C RID: 396
		public static readonly DashboardMetric FailedCount = new DashboardMetric("failed:count", "Metrics_FailedJobs", (RazorPage page) => new Metric(page.Statistics.Failed)
		{
			Style = ((page.Statistics.Failed > 0L) ? MetricStyle.Danger : MetricStyle.Default),
			Highlighted = (page.Statistics.Failed > 0L)
		});

		// Token: 0x0400018D RID: 397
		public static readonly DashboardMetric DeletedCount = new DashboardMetric("deleted:count", "Metrics_DeletedJobs", (RazorPage page) => new Metric(page.Statistics.Deleted));

		// Token: 0x0400018E RID: 398
		public static readonly DashboardMetric AwaitingCount = new DashboardMetric("awaiting:count", "Metrics_AwaitingCount", delegate(RazorPage page)
		{
			long num = -1L;
			using (IStorageConnection connection2 = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection2 = connection2 as JobStorageConnection;
				if (jobStorageConnection2 != null)
				{
					num = jobStorageConnection2.GetSetCount("awaiting");
				}
			}
			return new Metric(num)
			{
				Style = ((num > 0L) ? MetricStyle.Info : MetricStyle.Default)
			};
		});
	}
}
