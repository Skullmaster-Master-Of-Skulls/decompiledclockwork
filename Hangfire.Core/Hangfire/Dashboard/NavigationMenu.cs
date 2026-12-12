using System;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B7 RID: 183
	public static class NavigationMenu
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x0000C004 File Offset: 0x0000A204
		static NavigationMenu()
		{
			NavigationMenu.Items.Add((RazorPage page) => new MenuItem(Strings.NavigationMenu_Jobs, page.Url.LinkToQueues())
			{
				Active = page.RequestPath.StartsWith("/jobs"),
				Metrics = new DashboardMetric[]
				{
					DashboardMetrics.EnqueuedCountOrNull,
					DashboardMetrics.FailedCountOrNull
				}
			});
			NavigationMenu.Items.Add((RazorPage page) => new MenuItem(Strings.NavigationMenu_Retries, page.Url.To("/retries"))
			{
				Active = page.RequestPath.StartsWith("/retries"),
				Metric = DashboardMetrics.RetriesCount
			});
			NavigationMenu.Items.Add((RazorPage page) => new MenuItem(Strings.NavigationMenu_RecurringJobs, page.Url.To("/recurring"))
			{
				Active = page.RequestPath.StartsWith("/recurring"),
				Metric = DashboardMetrics.RecurringJobCount
			});
			NavigationMenu.Items.Add((RazorPage page) => new MenuItem(Strings.NavigationMenu_Servers, page.Url.To("/servers"))
			{
				Active = page.RequestPath.Equals("/servers"),
				Metric = DashboardMetrics.ServerCount
			});
		}

		// Token: 0x0400019A RID: 410
		public static readonly List<Func<RazorPage, MenuItem>> Items = new List<Func<RazorPage, MenuItem>>();
	}
}
