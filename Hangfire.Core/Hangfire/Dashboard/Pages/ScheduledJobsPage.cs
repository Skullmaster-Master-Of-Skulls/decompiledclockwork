using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E2 RID: 226
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class ScheduledJobsPage : RazorPage
	{
		// Token: 0x060005A2 RID: 1442 RVA: 0x0001385C File Offset: 0x00011A5C
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.ScheduledJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			Pager pager = new Pager(num, num2, monitoringApi.ScheduledCount());
			JobList<ScheduledJobDto> jobList = monitoringApi.ScheduledJobs(pager.FromRecord, pager.RecordsPerPage);
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.ScheduledJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (pager.TotalPageCount == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.ScheduledJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/scheduled/enqueue"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-play\"></span>\r\n                        ");
				this.Write(Strings.ScheduledJobsPage_EnqueueNow);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/scheduled/delete"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Deleting);
				base.WriteLiteral("\"\r\n                            data-confirm=\"");
				this.Write(Strings.Common_DeleteConfirm);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-remove\"></span>\r\n                        ");
				this.Write(Strings.Common_DeleteSelected);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.ScheduledJobsPage_Table_Enqueue);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right\">");
				this.Write(Strings.ScheduledJobsPage_Table_Scheduled);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n");
				foreach (KeyValuePair<string, ScheduledJobDto> keyValuePair in jobList)
				{
					base.WriteLiteral("                            <tr class=\"js-jobs-list-row ");
					this.Write((!keyValuePair.Value.InScheduledState) ? "obsolete-data" : null);
					base.WriteLiteral(" ");
					this.Write(keyValuePair.Value.InScheduledState ? "hover" : null);
					base.WriteLiteral("\">\r\n                                <td>\r\n");
					if (keyValuePair.Value.InScheduledState)
					{
						base.WriteLiteral("                                        <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
						this.Write(keyValuePair.Key);
						base.WriteLiteral("\" />\r\n");
					}
					base.WriteLiteral("                                </td>\r\n                                <td class=\"min-width\">\r\n                                    ");
					this.Write(base.Html.JobIdLink(keyValuePair.Key));
					base.WriteLiteral("\r\n");
					if (!keyValuePair.Value.InScheduledState)
					{
						base.WriteLiteral("                                        <span title=\"");
						this.Write(Strings.Common_JobStateChanged_Text);
						base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
					}
					base.WriteLiteral("                                </td>\r\n                                <td class=\"min-width\">\r\n                                    ");
					this.Write(base.Html.RelativeTime(keyValuePair.Value.EnqueueAt));
					base.WriteLiteral("\r\n                                </td>\r\n                                <td class=\"word-break\">\r\n                                    ");
					this.Write(base.Html.JobNameLink(keyValuePair.Key, keyValuePair.Value.Job));
					base.WriteLiteral("\r\n                                </td>\r\n                                <td class=\"align-right\">\r\n");
					if (keyValuePair.Value.ScheduledAt != null)
					{
						this.Write(base.Html.RelativeTime(keyValuePair.Value.ScheduledAt.Value));
					}
					base.WriteLiteral("                                </td>\r\n                            </tr>\r\n");
				}
				base.WriteLiteral("                    </table>\r\n                </div>\r\n\r\n                ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
