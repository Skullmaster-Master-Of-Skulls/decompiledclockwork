using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000DA RID: 218
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class EnqueuedJobsPage : RazorPage
	{
		// Token: 0x0600058E RID: 1422 RVA: 0x000108D8 File Offset: 0x0000EAD8
		public EnqueuedJobsPage(string queue)
		{
			this.Queue = queue;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x000108E8 File Offset: 0x0000EAE8
		public string Queue { get; }

		// Token: 0x06000590 RID: 1424 RVA: 0x000108F0 File Offset: 0x0000EAF0
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(this.Queue.ToUpperInvariant());
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			Pager pager = new Pager(num, num2, monitoringApi.EnqueuedCount(this.Queue));
			JobList<EnqueuedJobDto> jobList = monitoringApi.EnqueuedJobs(this.Queue, pager.FromRecord, pager.RecordsPerPage);
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        ");
			this.Write(base.Html.Breadcrumbs(this.Queue.ToUpperInvariant(), new Dictionary<string, string> { 
			{
				"Queues",
				base.Url.LinkToQueues()
			} }));
			base.WriteLiteral("\r\n\r\n        <h1 class=\"page-header\">");
			this.Write(this.Queue.ToUpperInvariant());
			base.WriteLiteral(" <small>");
			this.Write(Strings.EnqueuedJobsPage_Title);
			base.WriteLiteral("</small></h1>\r\n\r\n");
			if (pager.TotalPageCount == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.EnqueuedJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/enqueued/delete"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Deleting);
				base.WriteLiteral("\"\r\n                            data-confirm=\"");
				this.Write(Strings.Common_DeleteConfirm);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-remove\"></span>\r\n                        ");
				this.Write(Strings.Common_DeleteSelected);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table\">\n                        <thead>\n                        <tr>\n                            <th class=\"min-width\">\n                                <input type=\"checkbox\" class=\"js-jobs-list-select-all\"/>\n                            </th>\n                            <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                            <th class=\"min-width\">");
				this.Write(Strings.Common_State);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                            <th class=\"align-right\">");
				this.Write(Strings.Common_Enqueued);
				base.WriteLiteral("</th>\r\n                        </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				foreach (KeyValuePair<string, EnqueuedJobDto> keyValuePair in jobList)
				{
					base.WriteLiteral("                            <tr class=\"js-jobs-list-row hover ");
					this.Write((keyValuePair.Value == null || !keyValuePair.Value.InEnqueuedState) ? "obsolete-data" : null);
					base.WriteLiteral("\">\r\n                                <td>\r\n");
					if (keyValuePair.Value != null)
					{
						base.WriteLiteral("                                        <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
						this.Write(keyValuePair.Key);
						base.WriteLiteral("\"/>\r\n");
					}
					base.WriteLiteral("                                </td>\r\n                                <td class=\"min-width\">\r\n                                    ");
					this.Write(base.Html.JobIdLink(keyValuePair.Key));
					base.WriteLiteral("\r\n");
					if (keyValuePair.Value != null && !keyValuePair.Value.InEnqueuedState)
					{
						base.WriteLiteral("                                        <span title=\"");
						this.Write(Strings.Common_JobStateChanged_Text);
						base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
					}
					base.WriteLiteral("                                </td>\r\n");
					if (keyValuePair.Value == null)
					{
						base.WriteLiteral("                                    <td colspan=\"3\"><em>");
						this.Write(Strings.Common_JobExpired);
						base.WriteLiteral("</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                                    <td class=\"min-width\">\r\n                                        ");
						this.Write(base.Html.StateLabel(keyValuePair.Value.State));
						base.WriteLiteral("\r\n                                    </td>\r\n");
						base.WriteLiteral("                                    <td class=\"word-break\">\r\n                                        ");
						this.Write(base.Html.JobNameLink(keyValuePair.Key, keyValuePair.Value.Job));
						base.WriteLiteral("\r\n                                    </td>\r\n");
						base.WriteLiteral("                                    <td class=\"align-right\">\r\n");
						if (keyValuePair.Value.EnqueuedAt != null)
						{
							this.Write(base.Html.RelativeTime(keyValuePair.Value.EnqueuedAt.Value));
						}
						else
						{
							base.WriteLiteral("                                            <em>");
							this.Write(Strings.Common_NotAvailable);
							base.WriteLiteral("</em>\r\n");
						}
						base.WriteLiteral("                                    </td>\r\n");
					}
					base.WriteLiteral("                            </tr>\r\n");
				}
				base.WriteLiteral("                        </tbody>\r\n                    </table>\r\n                </div>\r\n\r\n                ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
