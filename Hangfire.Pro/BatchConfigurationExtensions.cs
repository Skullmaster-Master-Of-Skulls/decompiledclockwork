using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Batches;
using Hangfire.Batches.Dashboard;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire
{
	// Token: 0x02000004 RID: 4
	public static class BatchConfigurationExtensions
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000022DD File Offset: 0x000004DD
		public static IGlobalConfiguration UseBatches([NotNull] this IGlobalConfiguration configuration)
		{
			return configuration.UseBatches(ApplyBatchStateContext.DefaultBatchExpirationTime, JobFilterProviders.Providers);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022EF File Offset: 0x000004EF
		public static IGlobalConfiguration UseBatches([NotNull] this IGlobalConfiguration configuration, TimeSpan expirationTime)
		{
			return configuration.UseBatches(expirationTime, JobFilterProviders.Providers);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002300 File Offset: 0x00000500
		public static IGlobalConfiguration UseBatches([NotNull] this IGlobalConfiguration configuration, TimeSpan expirationTime, [NotNull] IJobFilterProvider filterProvider)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			if (expirationTime.TotalMinutes < 1.0)
			{
				throw new ArgumentOutOfRangeException("expirationTime", "Batch expiration time should be at least 1 minute.");
			}
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			if (Interlocked.CompareExchange(ref BatchConfigurationExtensions._initialized, 1, 0) != 0)
			{
				return configuration;
			}
			ApplyBatchStateContext.DefaultBatchExpirationTime = expirationTime;
			GlobalBatchFilters.Initialize(filterProvider);
			GlobalJobFilters.Filters.Add(new BatchJobSupportAttribute());
			GlobalJobFilters.Filters.Add(new BatchContinuationsForJobSupportAttribute());
			GlobalBatchFilters.BatchFilters.Add(new BatchJobSupportAttribute());
			GlobalBatchFilters.BatchFilters.Add(new AwaitingBatchContinuationSupport(new BackgroundJobStateChanger(GlobalBatchFilters.JobFilters)));
			GlobalJobFilters.Filters.Add(new AwaitingBatchContinuationSupport(new BackgroundJobStateChanger(GlobalBatchFilters.JobFilters)));
			GlobalStateHandlers.Handlers.Add(new AwaitingBatchState.Handler());
			DashboardRoutes.Routes.AddBatchRoutes();
			DashboardRoutes.Routes.AddAwaitingBatchRoutes();
			return configuration;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000023EC File Offset: 0x000005EC
		private static void AddBatchRoutes(this RouteCollection routes)
		{
			NavigationMenu.Items.Insert(2, (RazorPage page) => new MenuItem("Batches", page.Url.To("/batches/started"))
			{
				Active = page.RequestPath.StartsWith("/batches"),
				Metric = BatchesSidebarMenu.BatchesStarted
			});
			routes.AddRazorPage("/batches/started", (Match x) => new StartedBatchesPage());
			routes.AddRazorPage("/batches/completed", (Match x) => new CompletedBatchesPage());
			routes.AddRazorPage("/batches/succeeded", (Match x) => new SucceededBatchesPage());
			routes.AddRazorPage("/batches/awaiting-batch", (Match x) => new AwaitingBatchesPage());
			routes.AddRazorPage("/batches/awaiting-job", (Match x) => new AwaitingJobBatchesPage());
			routes.AddRazorPage("/batches/deleted", (Match x) => new DeletedBatchesPage());
			routes.AddClientBatchCommand("/batches/requeue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.Requeue(jobId);
			});
			routes.AddClientBatchCommand("/batches/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.Delete(jobId);
			});
			routes.AddCommand("/batches/actions/cancel/(?<BatchId>.+)", (RequestDispatcherContext context) => new BatchJobClient(context.JobStorage).Cancel(context.UriMatch.Groups["BatchId"].Value));
			routes.AddRazorPage("/batches/(?<BatchId>.+)/created", (Match x) => new CreatedJobsPage(x.Groups["BatchId"].Value));
			routes.AddRazorPage("/batches/(?<BatchId>.+)/pending", (Match x) => new PendingJobsPage(x.Groups["BatchId"].Value));
			routes.AddRazorPage("/batches/(?<BatchId>.+)/processing", (Match x) => new ProcessingJobsPage(x.Groups["BatchId"].Value));
			routes.AddRazorPage("/batches/(?<BatchId>.+)/succeeded", (Match x) => new SucceededJobsPage(x.Groups["BatchId"].Value));
			routes.AddRazorPage("/batches/(?<BatchId>.+)/finished", (Match x) => new FinishedJobsPage(x.Groups["BatchId"].Value));
			routes.AddRazorPage("/batches/(?<BatchId>.+)", (Match x) => new BatchDetailsPage(x.Groups["BatchId"].Value));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000269C File Offset: 0x0000089C
		private static void AddAwaitingBatchRoutes(this RouteCollection routes)
		{
			JobHistoryRenderer.AddForegroundStateColor(AwaitingBatchState.StateName, "#999");
			JobHistoryRenderer.AddBackgroundStateColor(AwaitingBatchState.StateName, "#F5F5F5");
			JobHistoryRenderer.Register(AwaitingBatchState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(BatchConfigurationExtensions.AwaitingBatchRenderer));
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem("Awaiting Batch", page.Url.To("/jobs/awaitin-batch"))
			{
				Active = page.RequestPath.StartsWith("/jobs/awaitin-batch"),
				Metric = BatchConfigurationExtensions.AwaitingBatchCount
			});
			routes.AddRazorPage("/jobs/awaitin-batch", (Match x) => new AwaitingBatchJobsPage());
			routes.AddClientBatchCommand("/jobs/awaiting-batch/enqueue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, BatchConfigurationExtensions.CreateEnqueuedState(), AwaitingBatchState.StateName);
			});
			routes.AddClientBatchCommand("/jobs/awaiting-batch/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, BatchConfigurationExtensions.CreateDeletedState(), AwaitingBatchState.StateName);
			});
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002784 File Offset: 0x00000984
		private static DeletedState CreateDeletedState()
		{
			return new DeletedState
			{
				Reason = "Triggered via Dashboard UI"
			};
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002796 File Offset: 0x00000996
		private static EnqueuedState CreateEnqueuedState()
		{
			return new EnqueuedState
			{
				Reason = "Triggered via Dashboard UI"
			};
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000027A8 File Offset: 0x000009A8
		private static NonEscapedString AwaitingBatchRenderer(HtmlHelper helper, IDictionary<string, string> stateData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<dl class=\"dl-horizontal\">");
			if (stateData.ContainsKey("BatchId"))
			{
				stringBuilder.Append(string.Format("<dt>Antecedent</dt><dd>{0}</dd>", helper.BatchIdLink(stateData["BatchId"], false)));
			}
			if (stateData.ContainsKey("Options"))
			{
				stringBuilder.Append(string.Format("<dt>Options</dt><dd><code>{0}</code></dd>", helper.HtmlEncode(stateData["Options"])));
			}
			stringBuilder.Append("</dl>");
			return new NonEscapedString(stringBuilder.ToString());
		}

		// Token: 0x04000008 RID: 8
		private static int _initialized = 0;

		// Token: 0x04000009 RID: 9
		private static readonly DashboardMetric AwaitingBatchCount = new DashboardMetric("awaiting-batch:count", "Awaiting Batch", delegate(RazorPage page)
		{
			long num = -1L;
			using (IStorageConnection connection = page.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection != null)
				{
					num = jobStorageConnection.GetSetCount("awaiting-batch");
				}
			}
			return new Metric(num.ToString("N0"))
			{
				Style = ((num > 0L) ? MetricStyle.Info : MetricStyle.Default)
			};
		});
	}
}
