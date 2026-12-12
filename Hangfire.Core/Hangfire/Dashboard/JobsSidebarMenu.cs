using System;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B5 RID: 181
	public static class JobsSidebarMenu
	{
		// Token: 0x060004C0 RID: 1216 RVA: 0x0000BE64 File Offset: 0x0000A064
		static JobsSidebarMenu()
		{
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Enqueued, page.Url.LinkToQueues())
			{
				Active = page.RequestPath.StartsWith("/jobs/enqueued"),
				Metric = DashboardMetrics.EnqueuedAndQueueCount
			});
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Scheduled, page.Url.To("/jobs/scheduled"))
			{
				Active = page.RequestPath.StartsWith("/jobs/scheduled"),
				Metric = DashboardMetrics.ScheduledCount
			});
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Processing, page.Url.To("/jobs/processing"))
			{
				Active = page.RequestPath.StartsWith("/jobs/processing"),
				Metric = DashboardMetrics.ProcessingCount
			});
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Succeeded, page.Url.To("/jobs/succeeded"))
			{
				Active = page.RequestPath.StartsWith("/jobs/succeeded"),
				Metric = DashboardMetrics.SucceededCount
			});
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Failed, page.Url.To("/jobs/failed"))
			{
				Active = page.RequestPath.StartsWith("/jobs/failed"),
				Metric = DashboardMetrics.FailedCount
			});
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Deleted, page.Url.To("/jobs/deleted"))
			{
				Active = page.RequestPath.StartsWith("/jobs/deleted"),
				Metric = DashboardMetrics.DeletedCount
			});
			JobsSidebarMenu.Items.Add((RazorPage page) => new MenuItem(Strings.JobsSidebarMenu_Awaiting, page.Url.To("/jobs/awaiting"))
			{
				Active = page.RequestPath.StartsWith("/jobs/awaiting"),
				Metric = DashboardMetrics.AwaitingCount
			});
		}

		// Token: 0x04000194 RID: 404
		public static readonly List<Func<RazorPage, MenuItem>> Items = new List<Func<RazorPage, MenuItem>>();
	}
}
