using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E0 RID: 224
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class QueuesPage : RazorPage
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x00012BC8 File Offset: 0x00010DC8
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.QueuesPage_Title);
			IList<QueueWithTopEnqueuedJobsDto> list = base.Storage.GetMonitoringApi().Queues();
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.QueuesPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (list.Count == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-warning\">\r\n                ");
				this.Write(Strings.QueuesPage_NoQueues);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"table-responsive\">\r\n                <table class=\"table table-striped\">\r\n                    <thead>\r\n                        <tr>\r\n                            <th style=\"min-width: 200px;\">");
				this.Write(Strings.QueuesPage_Table_Queue);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.QueuesPage_Table_Length);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.Common_Fetched);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.QueuesPage_Table_NextsJobs);
				base.WriteLiteral("</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n");
				foreach (QueueWithTopEnqueuedJobsDto queueWithTopEnqueuedJobsDto in list)
				{
					base.WriteLiteral("                            <tr>\r\n                                <td>");
					this.Write(base.Html.QueueLabel(queueWithTopEnqueuedJobsDto.Name));
					base.WriteLiteral("</td>\r\n                                <td>");
					this.Write(queueWithTopEnqueuedJobsDto.Length);
					base.WriteLiteral("</td>\r\n                                <td>\r\n");
					if (queueWithTopEnqueuedJobsDto.Fetched != null)
					{
						base.WriteLiteral("                                        <a href=\"");
						this.Write(base.Url.To("/jobs/enqueued/fetched/" + queueWithTopEnqueuedJobsDto.Name));
						base.WriteLiteral("\">\r\n                                            ");
						this.Write(queueWithTopEnqueuedJobsDto.Fetched);
						base.WriteLiteral("\r\n                                        </a>\r\n");
					}
					else
					{
						base.WriteLiteral("                                        <em>");
						this.Write(Strings.Common_NotAvailable);
						base.WriteLiteral("</em>\r\n");
					}
					base.WriteLiteral("                                </td>\r\n                                <td>\r\n");
					if (queueWithTopEnqueuedJobsDto.FirstJobs.Count == 0)
					{
						base.WriteLiteral("                                        <em>\r\n                                            ");
						this.Write(Strings.QueuesPage_NoJobs);
						base.WriteLiteral("\r\n                                        </em>\r\n");
					}
					else
					{
						base.WriteLiteral("                                        <table class=\"table table-condensed table-inner\">\n                                            <thead>\n                                                <tr>\n                                                    <th class=\"min-width\">");
						this.Write(Strings.Common_Id);
						base.WriteLiteral("</th>\r\n                                                    <th class=\"min-width\">");
						this.Write(Strings.Common_State);
						base.WriteLiteral("</th>\r\n                                                    <th>");
						this.Write(Strings.Common_Job);
						base.WriteLiteral("</th>\r\n                                                    <th class=\"align-right min-width\">");
						this.Write(Strings.Common_Enqueued);
						base.WriteLiteral("</th>\r\n                                                </tr>\r\n                                            </thead>\r\n                                            <tbody>\r\n");
						foreach (KeyValuePair<string, EnqueuedJobDto> keyValuePair in queueWithTopEnqueuedJobsDto.FirstJobs)
						{
							base.WriteLiteral("                                                    <tr class=\"");
							this.Write((keyValuePair.Value == null || !keyValuePair.Value.InEnqueuedState) ? "obsolete-data" : null);
							base.WriteLiteral("\">\r\n                                                        <td class=\"min-width\">\r\n                                                            ");
							this.Write(base.Html.JobIdLink(keyValuePair.Key));
							base.WriteLiteral("\r\n");
							if (keyValuePair.Value != null && !keyValuePair.Value.InEnqueuedState)
							{
								base.WriteLiteral("                                                                <span title=\"");
								this.Write(Strings.Common_JobStateChanged_Text);
								base.WriteLiteral("\" class=\"glyphicon glyphicon-question-sign\"></span>\r\n");
							}
							base.WriteLiteral("                                                        </td>\r\n");
							if (keyValuePair.Value == null)
							{
								base.WriteLiteral("                                                            <td colspan=\"3\"><em>");
								this.Write(Strings.Common_JobExpired);
								base.WriteLiteral("</em></td>\r\n");
							}
							else
							{
								base.WriteLiteral("                                                            <td class=\"min-width\">\r\n                                                                ");
								this.Write(base.Html.StateLabel(keyValuePair.Value.State));
								base.WriteLiteral("\r\n                                                            </td>\r\n");
								base.WriteLiteral("                                                            <td class=\"word-break\">\r\n                                                                ");
								this.Write(base.Html.JobNameLink(keyValuePair.Key, keyValuePair.Value.Job));
								base.WriteLiteral("\r\n                                                            </td>\r\n");
								base.WriteLiteral("                                                            <td class=\"align-right min-width\">\r\n");
								if (keyValuePair.Value.EnqueuedAt != null)
								{
									this.Write(base.Html.RelativeTime(keyValuePair.Value.EnqueuedAt.Value));
								}
								else
								{
									base.WriteLiteral("                                                                    <em>");
									this.Write(Strings.Common_NotAvailable);
									base.WriteLiteral("</em>\r\n");
								}
								base.WriteLiteral("                                                            </td>\r\n");
							}
							base.WriteLiteral("                                                    </tr>\r\n");
						}
						base.WriteLiteral("                                            </tbody>\r\n                                        </table>\r\n");
					}
					base.WriteLiteral("                                </td>\r\n                            </tr>\r\n");
				}
				base.WriteLiteral("                    </tbody>\r\n                </table>\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
