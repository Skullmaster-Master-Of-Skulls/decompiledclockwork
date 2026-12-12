using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D9 RID: 217
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class DeletedJobsPage : RazorPage
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x0001049C File Offset: 0x0000E69C
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.DeletedJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			Pager pager = new Pager(num, num2, monitoringApi.DeletedListCount());
			JobList<DeletedJobDto> jobList = monitoringApi.DeletedJobs(pager.FromRecord, pager.RecordsPerPage);
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.DeletedJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (pager.TotalPageCount == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.DeletedJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/deleted/requeue"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-repeat\"></span>\r\n                        ");
				this.Write(Strings.Common_RequeueJobs);
				base.WriteLiteral("\r\n                    </button>\r\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n                <div class=\"table-responsive\">\n                    <table class=\"table\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right\">");
				this.Write(Strings.DeletedJobsPage_Table_Deleted);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				foreach (KeyValuePair<string, DeletedJobDto> keyValuePair in jobList)
				{
					base.WriteLiteral("                                <tr class=\"js-jobs-list-row ");
					this.Write((keyValuePair.Value == null || !keyValuePair.Value.InDeletedState) ? "obsolete-data" : null);
					base.WriteLiteral(" ");
					this.Write((keyValuePair.Value != null && keyValuePair.Value.InDeletedState && keyValuePair.Value != null) ? "hover" : null);
					base.WriteLiteral("\">\r\n                                    <td>\r\n");
					if (keyValuePair.Value == null || keyValuePair.Value.InDeletedState)
					{
						base.WriteLiteral("                                            <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
						this.Write(keyValuePair.Key);
						base.WriteLiteral("\" />\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"min-width\">\r\n                                        ");
					this.Write(base.Html.JobIdLink(keyValuePair.Key));
					base.WriteLiteral("\r\n");
					if (keyValuePair.Value != null && !keyValuePair.Value.InDeletedState)
					{
						base.WriteLiteral("                                            <span title=\"");
						this.Write(Strings.Common_JobStateChanged_Text);
						base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n\r\n");
					if (keyValuePair.Value == null)
					{
						base.WriteLiteral("                                        <td colspan=\"2\"><em>");
						this.Write(Strings.Common_JobExpired);
						base.WriteLiteral("</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                                        <td class=\"word-break\">\r\n                                            ");
						this.Write(base.Html.JobNameLink(keyValuePair.Key, keyValuePair.Value.Job));
						base.WriteLiteral("\r\n                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"align-right\">\r\n");
						if (keyValuePair.Value.DeletedAt != null)
						{
							this.Write(base.Html.RelativeTime(keyValuePair.Value.DeletedAt.Value));
						}
						base.WriteLiteral("                                        </td>\r\n");
					}
					base.WriteLiteral("                                </tr>\r\n");
				}
				base.WriteLiteral("                        </tbody>\r\n                    </table>\r\n                </div>\r\n\r\n                ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>\r\n\r\n");
		}
	}
}
