using System;
using System.Collections.Generic;
using Hangfire.Dashboard;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x02000030 RID: 48
	internal class BatchesSidebarMenu
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00008238 File Offset: 0x00006438
		static BatchesSidebarMenu()
		{
			DashboardMetrics.AddMetric(BatchesSidebarMenu.BatchesStarted);
			DashboardMetrics.AddMetric(BatchesSidebarMenu.BatchesSucceeded);
			DashboardMetrics.AddMetric(BatchesSidebarMenu.BatchesCompleted);
			DashboardMetrics.AddMetric(BatchesSidebarMenu.BatchesAwaiting);
			DashboardMetrics.AddMetric(BatchesSidebarMenu.BatchesDeleted);
			BatchesSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Started", page.Url.To("/batches/started"))
			{
				Active = page.RequestPath.StartsWith("/batches/started"),
				Metric = BatchesSidebarMenu.BatchesStarted
			});
			BatchesSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Succeeded", page.Url.To("/batches/succeeded"))
			{
				Active = page.RequestPath.StartsWith("/batches/succeeded"),
				Metric = BatchesSidebarMenu.BatchesSucceeded
			});
			BatchesSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Completed", page.Url.To("/batches/completed"))
			{
				Active = page.RequestPath.StartsWith("/batches/completed"),
				Metric = BatchesSidebarMenu.BatchesCompleted
			});
			BatchesSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Awaiting Batch", page.Url.To("/batches/awaiting-batch"))
			{
				Active = page.RequestPath.StartsWith("/batches/awaiting-batch"),
				Metric = BatchesSidebarMenu.BatchesAwaiting
			});
			BatchesSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Awaiting Job", page.Url.To("/batches/awaiting-job"))
			{
				Active = page.RequestPath.StartsWith("/batches/awaiting-job"),
				Metric = BatchesSidebarMenu.BatchesAwaitingJob
			});
			BatchesSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Deleted", page.Url.To("/batches/deleted"))
			{
				Active = page.RequestPath.StartsWith("/batches/deleted"),
				Metric = BatchesSidebarMenu.BatchesDeleted
			});
		}

		// Token: 0x04000070 RID: 112
		public static readonly List<Func<RazorPage, MenuItem>> Items = new List<Func<RazorPage, MenuItem>>();

		// Token: 0x04000071 RID: 113
		public static readonly DashboardMetric BatchesStarted = new DashboardMetric("batches:started", delegate(RazorPage page)
		{
			long num = -1L;
			using (IStorageConnection connection = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection != null)
				{
					num = jobStorageConnection.GetSetCount("batches:started");
				}
			}
			return new Metric(num.ToString("N0"))
			{
				Style = ((num > 0L) ? MetricStyle.Info : MetricStyle.Default)
			};
		});

		// Token: 0x04000072 RID: 114
		public static readonly DashboardMetric BatchesSucceeded = new DashboardMetric("batches:succeeded", delegate(RazorPage page)
		{
			long num2 = -1L;
			using (IStorageConnection connection2 = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection2 = connection2 as JobStorageConnection;
				if (jobStorageConnection2 != null)
				{
					num2 = jobStorageConnection2.GetCounter("batches:total:succeeded");
				}
			}
			return new Metric(num2.ToString("N0"));
		});

		// Token: 0x04000073 RID: 115
		public static readonly DashboardMetric BatchesCompleted = new DashboardMetric("batches:completed", delegate(RazorPage page)
		{
			long num3 = -1L;
			using (IStorageConnection connection3 = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection3 = connection3 as JobStorageConnection;
				if (jobStorageConnection3 != null)
				{
					num3 = jobStorageConnection3.GetCounter("batches:total:completed");
				}
			}
			return new Metric(num3.ToString("N0"));
		});

		// Token: 0x04000074 RID: 116
		public static readonly DashboardMetric BatchesAwaiting = new DashboardMetric("batches:awaiting", delegate(RazorPage page)
		{
			long num4 = -1L;
			using (IStorageConnection connection4 = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection4 = connection4 as JobStorageConnection;
				if (jobStorageConnection4 != null)
				{
					num4 = jobStorageConnection4.GetSetCount("batches:awaiting");
				}
			}
			return new Metric(num4.ToString("N0"))
			{
				Style = ((num4 > 0L) ? MetricStyle.Info : MetricStyle.Default)
			};
		});

		// Token: 0x04000075 RID: 117
		public static readonly DashboardMetric BatchesAwaitingJob = new DashboardMetric("batches:awaiting-job", delegate(RazorPage page)
		{
			long num5 = -1L;
			using (IStorageConnection connection5 = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection5 = connection5 as JobStorageConnection;
				if (jobStorageConnection5 != null)
				{
					num5 = jobStorageConnection5.GetSetCount("batches:awaiting-job");
				}
			}
			return new Metric(num5.ToString("N0"))
			{
				Style = ((num5 > 0L) ? MetricStyle.Info : MetricStyle.Default)
			};
		});

		// Token: 0x04000076 RID: 118
		public static readonly DashboardMetric BatchesDeleted = new DashboardMetric("batches:deleted", delegate(RazorPage page)
		{
			long num6 = -1L;
			using (IStorageConnection connection6 = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection6 = connection6 as JobStorageConnection;
				if (jobStorageConnection6 != null)
				{
					num6 = jobStorageConnection6.GetCounter("batches:total:deleted");
				}
			}
			return new Metric(num6.ToString("N0"));
		});
	}
}
