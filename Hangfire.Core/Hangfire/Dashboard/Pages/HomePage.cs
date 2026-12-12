using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D4 RID: 212
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class HomePage : RazorPage
	{
		// Token: 0x0600057F RID: 1407 RVA: 0x0000F8A4 File Offset: 0x0000DAA4
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.HomePage_Title);
			IDictionary<DateTime, long> dictionary = null;
			IDictionary<DateTime, long> dictionary2 = null;
			string text = base.Query("period") ?? "day";
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			if ("week".Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				dictionary = monitoringApi.SucceededByDatesCount();
				dictionary2 = monitoringApi.FailedByDatesCount();
			}
			else if ("day".Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				dictionary = monitoringApi.HourlySucceededJobs();
				dictionary2 = monitoringApi.HourlyFailedJobs();
			}
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-12\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.HomePage_Title);
			base.WriteLiteral("</h1>\r\n");
			if (HomePage.Metrics.Count > 0)
			{
				base.WriteLiteral("            <div class=\"row\">\r\n");
				foreach (DashboardMetric dashboardMetric in HomePage.Metrics)
				{
					base.WriteLiteral("                    <div class=\"col-md-2\">\r\n                        ");
					this.Write(base.Html.BlockMetric(dashboardMetric));
					base.WriteLiteral("\r\n                    </div>\r\n");
				}
				base.WriteLiteral("            </div>\r\n");
			}
			base.WriteLiteral("        <h3>");
			this.Write(Strings.HomePage_RealtimeGraph);
			base.WriteLiteral("</h3>\r\n        <div id=\"realtimeGraph\" data-succeeded=\"");
			this.Write(base.Statistics.Succeeded);
			base.WriteLiteral("\" data-failed=\"");
			this.Write(base.Statistics.Failed);
			base.WriteLiteral("\"\r\n             data-succeeded-string=\"");
			this.Write(Strings.HomePage_GraphHover_Succeeded);
			base.WriteLiteral("\"\r\n             data-failed-string=\"");
			this.Write(Strings.HomePage_GraphHover_Failed);
			base.WriteLiteral("\"></div>\n        <div style=\"display: none;\">\n            <span data-metric=\"succeeded:count\"></span>\n            <span data-metric=\"failed:count\"></span>\n        </div>\n\n        <h3>\n            <div class=\"btn-group pull-right\" style=\"margin-top: 2px;\">\n                <a href=\"?period=day\" class=\"btn btn-sm btn-default ");
			this.Write("day".Equals(text, StringComparison.OrdinalIgnoreCase) ? "active" : null);
			base.WriteLiteral("\">");
			this.Write(Strings.Common_PeriodDay);
			base.WriteLiteral("</a>\r\n                <a href=\"?period=week\" class=\"btn btn-sm btn-default ");
			this.Write("week".Equals(text, StringComparison.OrdinalIgnoreCase) ? "active" : null);
			base.WriteLiteral("\">");
			this.Write(Strings.Common_PeriodWeek);
			base.WriteLiteral("</a>\r\n            </div>\r\n            ");
			this.Write(Strings.HomePage_HistoryGraph);
			base.WriteLiteral("\r\n        </h3>\r\n\r\n");
			if (dictionary != null && dictionary2 != null)
			{
				base.WriteLiteral("            <div id=\"historyGraph\"\r\n                 data-succeeded=\"");
				this.Write(JsonConvert.SerializeObject(dictionary));
				base.WriteLiteral("\"\r\n                 data-failed=\"");
				this.Write(JsonConvert.SerializeObject(dictionary2));
				base.WriteLiteral("\"\r\n                 data-succeeded-string=\"");
				this.Write(Strings.HomePage_GraphHover_Succeeded);
				base.WriteLiteral("\"\r\n                 data-failed-string=\"");
				this.Write(Strings.HomePage_GraphHover_Failed);
				base.WriteLiteral("\">\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}

		// Token: 0x040001EE RID: 494
		public static readonly List<DashboardMetric> Metrics = new List<DashboardMetric>();
	}
}
