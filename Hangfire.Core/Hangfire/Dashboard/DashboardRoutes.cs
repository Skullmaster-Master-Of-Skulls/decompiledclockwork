using System;
using System.Reflection;
using System.Text.RegularExpressions;
using Hangfire.Dashboard.Pages;
using Hangfire.States;

namespace Hangfire.Dashboard
{
	// Token: 0x020000BF RID: 191
	public static class DashboardRoutes
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x0000C86C File Offset: 0x0000AA6C
		static DashboardRoutes()
		{
			DashboardRoutes.Routes.AddRazorPage("/", (Match x) => new HomePage());
			DashboardRoutes.Routes.Add("/stats", new JsonStats());
			DashboardRoutes.Routes.Add("/js[0-9]+", new CombinedResourceDispatcher("application/javascript", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentFolderNamespace("js"), DashboardRoutes.Javascripts));
			DashboardRoutes.Routes.Add("/css[0-9]+", new CombinedResourceDispatcher("text/css", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentFolderNamespace("css"), DashboardRoutes.Stylesheets));
			DashboardRoutes.Routes.Add("/fonts/glyphicons-halflings-regular/eot", new EmbeddedResourceDispatcher("application/vnd.ms-fontobject", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentResourceName("fonts", "glyphicons-halflings-regular.eot")));
			DashboardRoutes.Routes.Add("/fonts/glyphicons-halflings-regular/svg", new EmbeddedResourceDispatcher("image/svg+xml", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentResourceName("fonts", "glyphicons-halflings-regular.svg")));
			DashboardRoutes.Routes.Add("/fonts/glyphicons-halflings-regular/ttf", new EmbeddedResourceDispatcher("application/octet-stream", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentResourceName("fonts", "glyphicons-halflings-regular.ttf")));
			DashboardRoutes.Routes.Add("/fonts/glyphicons-halflings-regular/woff", new EmbeddedResourceDispatcher("font/woff", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentResourceName("fonts", "glyphicons-halflings-regular.woff")));
			DashboardRoutes.Routes.Add("/fonts/glyphicons-halflings-regular/woff2", new EmbeddedResourceDispatcher("font/woff2", DashboardRoutes.GetExecutingAssembly(), DashboardRoutes.GetContentResourceName("fonts", "glyphicons-halflings-regular.woff2")));
			DashboardRoutes.Routes.AddRazorPage("/jobs/enqueued", (Match x) => new QueuesPage());
			DashboardRoutes.Routes.AddRazorPage("/jobs/enqueued/fetched/(?<Queue>.+)", (Match x) => new FetchedJobsPage(x.Groups["Queue"].Value));
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/enqueued/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateDeletedState());
			});
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/enqueued/requeue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState());
			});
			DashboardRoutes.Routes.AddRazorPage("/jobs/enqueued/(?<Queue>.+)", (Match x) => new EnqueuedJobsPage(x.Groups["Queue"].Value));
			DashboardRoutes.Routes.AddRazorPage("/jobs/processing", (Match x) => new ProcessingJobsPage());
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/processing/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateDeletedState(), ProcessingState.StateName);
			});
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/processing/requeue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState(), ProcessingState.StateName);
			});
			DashboardRoutes.Routes.AddRazorPage("/jobs/scheduled", (Match x) => new ScheduledJobsPage());
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/scheduled/enqueue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState(), ScheduledState.StateName);
			});
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/scheduled/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateDeletedState(), ScheduledState.StateName);
			});
			DashboardRoutes.Routes.AddRazorPage("/jobs/succeeded", (Match x) => new SucceededJobs());
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/succeeded/requeue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState(), SucceededState.StateName);
			});
			DashboardRoutes.Routes.AddRazorPage("/jobs/failed", (Match x) => new FailedJobsPage());
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/failed/requeue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState(), FailedState.StateName);
			});
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/failed/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateDeletedState(), FailedState.StateName);
			});
			DashboardRoutes.Routes.AddRazorPage("/jobs/deleted", (Match x) => new DeletedJobsPage());
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/deleted/requeue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState(), DeletedState.StateName);
			});
			DashboardRoutes.Routes.AddRazorPage("/jobs/awaiting", (Match x) => new AwaitingJobsPage());
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/awaiting/enqueue", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateEnqueuedState(), AwaitingState.StateName);
			});
			DashboardRoutes.Routes.AddClientBatchCommand("/jobs/awaiting/delete", delegate(IBackgroundJobClient client, string jobId)
			{
				client.ChangeState(jobId, DashboardRoutes.CreateDeletedState(), AwaitingState.StateName);
			});
			DashboardRoutes.Routes.AddCommand("/jobs/actions/requeue/(?<JobId>.+)", (DashboardContext context) => context.GetBackgroundJobClient().ChangeState(context.UriMatch.Groups["JobId"].Value, DashboardRoutes.CreateEnqueuedState()));
			DashboardRoutes.Routes.AddCommand("/jobs/actions/delete/(?<JobId>.+)", (DashboardContext context) => context.GetBackgroundJobClient().ChangeState(context.UriMatch.Groups["JobId"].Value, DashboardRoutes.CreateDeletedState()));
			DashboardRoutes.Routes.AddRazorPage("/jobs/details/(?<JobId>.+)", (Match x) => new JobDetailsPage(x.Groups["JobId"].Value));
			DashboardRoutes.Routes.AddRazorPage("/recurring", (Match x) => new RecurringJobsPage());
			DashboardRoutes.Routes.AddRecurringBatchCommand("/recurring/remove", delegate(IRecurringJobManager manager, string jobId)
			{
				manager.RemoveIfExists(jobId);
			});
			DashboardRoutes.Routes.AddRecurringBatchCommand("/recurring/trigger", delegate(IRecurringJobManager manager, string jobId)
			{
				manager.Trigger(jobId);
			});
			DashboardRoutes.Routes.AddRazorPage("/servers", (Match x) => new ServersPage());
			DashboardRoutes.Routes.AddRazorPage("/retries", (Match x) => new RetriesPage());
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		public static RouteCollection Routes { get; } = new RouteCollection();

		// Token: 0x060004EF RID: 1263 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
		internal static string GetContentFolderNamespace(string contentFolder)
		{
			return string.Format("{0}.Content.{1}", typeof(DashboardRoutes).Namespace, contentFolder);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000CE0C File Offset: 0x0000B00C
		internal static string GetContentResourceName(string contentFolder, string resourceName)
		{
			return string.Format("{0}.{1}", DashboardRoutes.GetContentFolderNamespace(contentFolder), resourceName);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0000CE20 File Offset: 0x0000B020
		private static DeletedState CreateDeletedState()
		{
			return new DeletedState
			{
				Reason = "Triggered via Dashboard UI"
			};
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000CE34 File Offset: 0x0000B034
		private static EnqueuedState CreateEnqueuedState()
		{
			return new EnqueuedState
			{
				Reason = "Triggered via Dashboard UI"
			};
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0000CE48 File Offset: 0x0000B048
		private static Assembly GetExecutingAssembly()
		{
			return typeof(DashboardRoutes).GetTypeInfo().Assembly;
		}

		// Token: 0x040001A7 RID: 423
		private static readonly string[] Javascripts = new string[] { "jquery-2.1.4.min.js", "bootstrap.min.js", "moment.min.js", "moment-with-locales.min.js", "d3.min.js", "d3.layout.min.js", "rickshaw.min.js", "hangfire.js" };

		// Token: 0x040001A8 RID: 424
		private static readonly string[] Stylesheets = new string[] { "bootstrap.min.css", "rickshaw.min.css", "hangfire.css" };
	}
}
