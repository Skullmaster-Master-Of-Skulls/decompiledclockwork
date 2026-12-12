using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard.Resources;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D0 RID: 208
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class AwaitingJobsPage : RazorPage
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x0000F03C File Offset: 0x0000D23C
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.AwaitingJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			List<string> list = null;
			Pager pager = null;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection != null)
				{
					pager = new Pager(num, num2, jobStorageConnection.GetSetCount("awaiting"));
					list = jobStorageConnection.GetRangeFromSet("awaiting", pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				}
			}
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.AwaitingJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (list == null)
			{
				base.WriteLiteral("            <div class=\"alert alert-warning\">\r\n                <h4>");
				this.Write(Strings.AwaitingJobsPage_ContinuationsWarning_Title);
				base.WriteLiteral("</h4>\r\n                <p>");
				this.Write(Strings.AwaitingJobsPage_ContinuationsWarning_Text);
				base.WriteLiteral("</p>\r\n            </div>\r\n");
			}
			else if (list.Count > 0)
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/awaiting/enqueue"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\">\r\n                        <span class=\"glyphicon glyphicon-repeat\"></span>\r\n                        ");
				this.Write(Strings.Common_EnqueueButton_Text);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/awaiting/delete"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Deleting);
				base.WriteLiteral("\"\r\n                            data-confirm=\"");
				this.Write(Strings.Common_DeleteConfirm);
				base.WriteLiteral("\">\r\n                        <span class=\"glyphicon glyphicon-remove\"></span>\r\n                        ");
				this.Write(Strings.Common_DeleteSelected);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table table-hover\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
				this.Write(Strings.AwaitingJobsPage_Table_Options);
				base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
				this.Write(Strings.AwaitingJobsPage_Table_Parent);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right\">");
				this.Write(Strings.Common_Created);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				foreach (string text in list)
				{
					StateData stateData = null;
					JobData jobData;
					StateData stateData2;
					using (IStorageConnection connection2 = base.Storage.GetConnection())
					{
						jobData = connection2.GetJobData(text);
						stateData2 = connection2.GetStateData(text);
						if (stateData2 != null && stateData2.Name == AwaitingState.StateName)
						{
							stateData = connection2.GetStateData(stateData2.Data["ParentId"]);
						}
					}
					base.WriteLiteral("                                <tr class=\"js-jobs-list-row ");
					this.Write((jobData != null) ? "hover" : null);
					base.WriteLiteral("\">\r\n                                    <td>\r\n                                        <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
					this.Write(text);
					base.WriteLiteral("\" />\r\n                                    </td>\r\n                                    <td class=\"min-width\">\r\n                                        ");
					this.Write(base.Html.JobIdLink(text));
					base.WriteLiteral("\r\n                                    </td>\r\n");
					if (jobData == null)
					{
						base.WriteLiteral("                                        <td colspan=\"2\"><em>");
						this.Write(Strings.Common_JobExpired);
						base.WriteLiteral("</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                                        <td class=\"word-break\">\r\n                                            ");
						this.Write(base.Html.JobNameLink(text, jobData.Job));
						base.WriteLiteral("\r\n                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width\">\r\n");
						if (stateData2 != null && stateData2.Data.ContainsKey("Options") && !string.IsNullOrWhiteSpace(stateData2.Data["Options"]))
						{
							base.WriteLiteral("                                                <code>");
							this.Write(stateData2.Data["Options"]);
							base.WriteLiteral("</code>\r\n");
						}
						else
						{
							base.WriteLiteral("                                                <em>");
							this.Write(Strings.Common_NotAvailable);
							base.WriteLiteral("</em>\r\n");
						}
						base.WriteLiteral("                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width\">\r\n");
						if (stateData != null)
						{
							base.WriteLiteral("                                                <a href=\"");
							this.Write(base.Url.JobDetails(stateData2.Data["ParentId"]));
							base.WriteLiteral("\">\r\n                                                    <span class=\"label label-default label-hover\" style=\"");
							this.Write(string.Format("background-color: {0};", JobHistoryRenderer.GetForegroundStateColor(stateData.Name)));
							base.WriteLiteral("\">\r\n                                                        ");
							this.Write(stateData.Name);
							base.WriteLiteral("\r\n                                                    </span>\r\n                                                </a>\r\n");
						}
						else
						{
							base.WriteLiteral("                                                <em>");
							this.Write(Strings.Common_NotAvailable);
							base.WriteLiteral("</em>\r\n");
						}
						base.WriteLiteral("                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width align-right\">\r\n                                            ");
						this.Write(base.Html.RelativeTime(jobData.CreatedAt));
						base.WriteLiteral("\r\n                                        </td>\r\n");
					}
					base.WriteLiteral("                                </tr>\r\n");
				}
				base.WriteLiteral("                        </tbody>\r\n                    </table>\r\n                </div>\r\n                ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.AwaitingJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>\r\n");
		}
	}
}
