using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000DB RID: 219
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class FailedJobsPage : RazorPage
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x00010DC4 File Offset: 0x0000EFC4
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.FailedJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			Pager pager = new Pager(num, num2, monitoringApi.FailedCount());
			JobList<FailedJobDto> jobList = monitoringApi.FailedJobs(pager.FromRecord, pager.RecordsPerPage);
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.FailedJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (pager.TotalPageCount == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-success\">\r\n               ");
				this.Write(Strings.FailedJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"alert alert-warning\">\r\n                ");
				this.Write(base.Html.Raw(Strings.FailedJobsPage_FailedJobsNotExpire_Warning_Html));
				base.WriteLiteral("\r\n            </div>\r\n");
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/failed/requeue"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-repeat\"></span>\r\n                        ");
				this.Write(Strings.Common_RequeueJobs);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/failed/delete"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Deleting);
				base.WriteLiteral("\"\r\n                            data-confirm=\"");
				this.Write(Strings.Common_DeleteConfirm);
				base.WriteLiteral("\">\r\n                        <span class=\"glyphicon glyphicon-remove\"></span>\r\n                        ");
				this.Write(Strings.Common_DeleteSelected);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.FailedJobsPage_Table_Failed);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				int num3 = 0;
				foreach (KeyValuePair<string, FailedJobDto> keyValuePair in jobList)
				{
					base.WriteLiteral("                                <tr class=\"js-jobs-list-row ");
					this.Write((!keyValuePair.Value.InFailedState) ? "obsolete-data" : null);
					base.WriteLiteral(" ");
					this.Write(keyValuePair.Value.InFailedState ? "hover" : null);
					base.WriteLiteral("\">\r\n                                    <td rowspan=\"");
					this.Write(keyValuePair.Value.InFailedState ? "2" : "1");
					base.WriteLiteral("\">\r\n");
					if (keyValuePair.Value.InFailedState)
					{
						base.WriteLiteral("                                            <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
						this.Write(keyValuePair.Key);
						base.WriteLiteral("\" />\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"min-width\" rowspan=\"");
					this.Write(keyValuePair.Value.InFailedState ? "2" : "1");
					base.WriteLiteral("\">\r\n                                        ");
					this.Write(base.Html.JobIdLink(keyValuePair.Key));
					base.WriteLiteral("\r\n");
					if (!keyValuePair.Value.InFailedState)
					{
						base.WriteLiteral("                                            <span title=\"");
						this.Write(Strings.Common_JobStateChanged_Text);
						base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"min-width\">\r\n");
					if (keyValuePair.Value.FailedAt != null)
					{
						this.Write(base.Html.RelativeTime(keyValuePair.Value.FailedAt.Value));
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td>\r\n                                        <div class=\"word-break\">\r\n                                            ");
					this.Write(base.Html.JobNameLink(keyValuePair.Key, keyValuePair.Value.Job));
					base.WriteLiteral("\r\n                                        </div>\r\n");
					if (!string.IsNullOrEmpty(keyValuePair.Value.ExceptionMessage))
					{
						base.WriteLiteral("                                            <div style=\"color: #888;\">\r\n                                                ");
						this.Write(keyValuePair.Value.Reason);
						base.WriteLiteral(" <a class=\"expander\" href=\"#\">");
						this.Write((num3 == 0) ? Strings.Common_LessDetails : Strings.Common_MoreDetails);
						base.WriteLiteral("</a>\r\n                                            </div>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                </tr>\r\n");
					if (keyValuePair.Value.InFailedState)
					{
						base.WriteLiteral("                                    <tr>\r\n                                        <td colspan=\"2\" class=\"failed-job-details\">\r\n                                            <div class=\"expandable\" style=\"");
						this.Write((num3++ == 0) ? "display: block;" : null);
						base.WriteLiteral("\">\r\n                                                <h4>");
						this.Write(keyValuePair.Value.ExceptionType);
						base.WriteLiteral("</h4>\r\n                                                <p class=\"text-muted\">\r\n                                                    ");
						this.Write(keyValuePair.Value.ExceptionMessage);
						base.WriteLiteral("\r\n                                                </p>\r\n\r\n");
						if (!string.IsNullOrEmpty(keyValuePair.Value.ExceptionDetails))
						{
							base.WriteLiteral("                                                    <pre class=\"stack-trace\"><code>");
							this.Write(base.Html.StackTrace(keyValuePair.Value.ExceptionDetails));
							base.WriteLiteral("</code></pre>\r\n");
						}
						base.WriteLiteral("                                            </div>\r\n                                        </td>\r\n                                    </tr>\r\n");
					}
				}
				base.WriteLiteral("                        </tbody>\r\n                    </table>\r\n                </div>\r\n\r\n                ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
