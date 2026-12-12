using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E4 RID: 228
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class SucceededJobs : RazorPage
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x00013F04 File Offset: 0x00012104
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.SucceededJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			Pager pager = new Pager(num, num2, monitoringApi.SucceededListCount());
			JobList<SucceededJobDto> jobList = monitoringApi.SucceededJobs(pager.FromRecord, pager.RecordsPerPage);
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.SucceededJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (pager.TotalPageCount == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.SucceededJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/succeeded/requeue"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-repeat\"></span>\r\n                        ");
				this.Write(Strings.Common_RequeueJobs);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
				this.Write(Strings.SucceededJobsPage_Table_TotalDuration);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right\">");
				this.Write(Strings.SucceededJobsPage_Table_Succeeded);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				foreach (KeyValuePair<string, SucceededJobDto> keyValuePair in jobList)
				{
					base.WriteLiteral("                                <tr class=\"js-jobs-list-row ");
					this.Write((keyValuePair.Value == null || !keyValuePair.Value.InSucceededState) ? "obsolete-data" : null);
					base.WriteLiteral(" ");
					this.Write((keyValuePair.Value != null && keyValuePair.Value.InSucceededState) ? "hover" : null);
					base.WriteLiteral("\">\r\n                                    <td>\r\n");
					if (keyValuePair.Value == null || keyValuePair.Value.InSucceededState)
					{
						base.WriteLiteral("                                            <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
						this.Write(keyValuePair.Key);
						base.WriteLiteral("\" />\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"min-width\">\r\n                                        ");
					this.Write(base.Html.JobIdLink(keyValuePair.Key));
					base.WriteLiteral("\r\n");
					if (keyValuePair.Value != null && !keyValuePair.Value.InSucceededState)
					{
						base.WriteLiteral("                                            <span title=\"");
						this.Write(Strings.Common_JobStateChanged_Text);
						base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n\r\n");
					if (keyValuePair.Value == null)
					{
						base.WriteLiteral("                                        <td colspan=\"3\">\r\n                                            <em>");
						this.Write(Strings.Common_JobExpired);
						base.WriteLiteral("</em>\r\n                                        </td>\r\n");
					}
					else
					{
						base.WriteLiteral("                                        <td class=\"word-break\">\r\n                                            ");
						this.Write(base.Html.JobNameLink(keyValuePair.Key, keyValuePair.Value.Job));
						base.WriteLiteral("\r\n                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width align-right\">\r\n");
						if (keyValuePair.Value.TotalDuration != null)
						{
							this.Write(base.Html.ToHumanDuration(new TimeSpan?(TimeSpan.FromMilliseconds((double)keyValuePair.Value.TotalDuration.Value)), false));
						}
						base.WriteLiteral("                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width align-right\">\r\n");
						if (keyValuePair.Value.SucceededAt != null)
						{
							this.Write(base.Html.RelativeTime(keyValuePair.Value.SucceededAt.Value));
						}
						base.WriteLiteral("                                        </td>\r\n");
					}
					base.WriteLiteral("                                </tr>\r\n");
				}
				base.WriteLiteral("                        </tbody>\r\n                    </table>\r\n                </div>\r\n\r\n                ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
