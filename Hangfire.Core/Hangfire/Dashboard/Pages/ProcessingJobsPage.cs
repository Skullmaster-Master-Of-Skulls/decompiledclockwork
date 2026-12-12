using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000DF RID: 223
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class ProcessingJobsPage : RazorPage
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x00012680 File Offset: 0x00010880
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.ProcessingJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			Pager pager = new Pager(num, num2, monitoringApi.ProcessingCount());
			JobList<ProcessingJobDto> jobList = monitoringApi.ProcessingJobs(pager.FromRecord, pager.RecordsPerPage);
			IList<ServerDto> list = monitoringApi.Servers();
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.ProcessingJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (pager.TotalPageCount == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.ProcessingJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/processing/requeue"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-repeat\"></span>\r\n                        ");
				this.Write(Strings.Common_RequeueJobs);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/processing/delete"));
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
				base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Server);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right\">");
				this.Write(Strings.ProcessingJobsPage_Table_Started);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				using (List<KeyValuePair<string, ProcessingJobDto>>.Enumerator enumerator = jobList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, ProcessingJobDto> job = enumerator.Current;
						base.WriteLiteral("                                <tr class=\"js-jobs-list-row ");
						this.Write((!job.Value.InProcessingState) ? "obsolete-data" : null);
						base.WriteLiteral(" ");
						this.Write(job.Value.InProcessingState ? "hover" : null);
						base.WriteLiteral("\">\r\n                                    <td>\r\n");
						if (job.Value.InProcessingState)
						{
							base.WriteLiteral("                                            <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
							this.Write(job.Key);
							base.WriteLiteral("\" />\r\n");
						}
						base.WriteLiteral("                                    </td>\r\n                                    <td class=\"min-width\">\r\n                                        ");
						this.Write(base.Html.JobIdLink(job.Key));
						base.WriteLiteral("\r\n");
						if (!job.Value.InProcessingState)
						{
							base.WriteLiteral("                                            <span title=\"");
							this.Write(Strings.Common_JobStateChanged_Text);
							base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
						}
						base.WriteLiteral("                                    </td>\r\n");
						if (!job.Value.InProcessingState)
						{
							base.WriteLiteral("                                        <td colspan=\"3\">");
							this.Write(Strings.Common_JobStateChanged_Text);
							base.WriteLiteral("</td>\r\n");
						}
						else
						{
							base.WriteLiteral("                                        <td class=\"min-width\">\r\n                                            ");
							this.Write(base.Html.ServerId(job.Value.ServerId));
							base.WriteLiteral("\r\n                                        </td>\r\n");
							base.WriteLiteral("                                        <td class=\"word-break\">\r\n");
							if (list.All<ServerDto>((ServerDto x) => x.Name != job.Value.ServerId || x.Heartbeat < DateTime.UtcNow.AddMinutes(-1.0)))
							{
								base.WriteLiteral("                                                <span title=\"");
								this.Write(Strings.ProcessingJobsPage_Aborted);
								base.WriteLiteral("\" class=\"glyphicon glyphicon-warning-sign\" style=\"font-size: 10px;\"></span>\r\n");
							}
							base.WriteLiteral("\r\n                                            ");
							this.Write(base.Html.JobNameLink(job.Key, job.Value.Job));
							base.WriteLiteral("\r\n                                        </td>\r\n");
							base.WriteLiteral("                                        <td class=\"align-right\">\r\n");
							if (job.Value.StartedAt != null)
							{
								this.Write(base.Html.RelativeTime(job.Value.StartedAt.Value));
							}
							base.WriteLiteral("                                        </td>\r\n");
						}
						base.WriteLiteral("                                </tr>\r\n");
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
