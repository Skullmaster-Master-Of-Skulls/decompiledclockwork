using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Batches.States;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200002D RID: 45
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class AwaitingBatchJobsPage : RazorPage
	{
		// Token: 0x06000132 RID: 306 RVA: 0x00006EA8 File Offset: 0x000050A8
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage("Awaiting Batch Jobs");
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
					pager = new Pager(num, num2, jobStorageConnection.GetSetCount("awaiting-batch"));
					list = jobStorageConnection.GetRangeFromSet("awaiting-batch", pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				}
			}
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">Awaiting Batch Jobs</h1>\r\n\r\n");
			if (list == null)
			{
				base.WriteLiteral("            <div class=\"alert alert-warning\">\n                <h4>Continuations are working, but this page can't be displayed</h4>\n                <p>Don't worry, continuations are working as expected. But your current job storage does not support some queries required to show this page. Please try to update your storage or wait until the full command set is implemented.</p>\n            </div>\n");
			}
			else if (list.Count > 0)
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/awaiting-batch/enqueue"));
				base.WriteLiteral("\"\n                            data-loading-text=\"Enqueueing...\">\n                        <span class=\"glyphicon glyphicon-repeat\"></span>\n                        Enqueue\n                    </button>\n\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\n                            data-url=\"");
				this.Write(base.Url.To("/jobs/awaiting-batch/delete"));
				base.WriteLiteral("\"\n                            data-loading-text=\"Deleting...\"\n                            data-confirm=\"Do you really want to DELETE ALL selected jobs?\">\n                        <span class=\"glyphicon glyphicon-remove\"></span>\n                        Delete\n                    </button>\n\n                    ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table table-hover\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">Id</th>\n                                <th>Job</th>\n                                <th class=\"min-width\">Options</th>\n                                <th class=\"min-width\">Antecedent</th>\n                                <th class=\"align-right\">Created</th>\n                            </tr>\n                        </thead>\n                        <tbody>\n");
				foreach (string text in list)
				{
					IBatchState batchState = null;
					JobData jobData;
					StateData stateData;
					using (IStorageConnection connection2 = base.Storage.GetConnection())
					{
						jobData = connection2.GetJobData(text);
						stateData = connection2.GetStateData(text);
						if (stateData != null && stateData.Name == AwaitingBatchState.StateName)
						{
							batchState = connection2.GetBatchState(stateData.Data["BatchId"]);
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
						base.WriteLiteral("                                        <td colspan=\"2\"><em>Background job expired</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                                        <td class=\"word-break\">\r\n                                            ");
						this.Write(base.Html.JobNameLink(text, jobData.Job));
						base.WriteLiteral("\r\n                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width\">\r\n");
						if (stateData != null && stateData.Data.ContainsKey("Options") && !string.IsNullOrWhiteSpace(stateData.Data["Options"]))
						{
							base.WriteLiteral("                                                <code>");
							this.Write(stateData.Data["Options"]);
							base.WriteLiteral("</code>\r\n");
						}
						else
						{
							base.WriteLiteral("                                                <em>n/a</em>\r\n");
						}
						base.WriteLiteral("                                        </td>\r\n");
						base.WriteLiteral("                                        <td class=\"min-width\">\r\n");
						if (batchState != null)
						{
							base.WriteLiteral("                                                <a href=\"");
							this.Write(base.Url.BatchDetails(stateData.Data["BatchId"]));
							base.WriteLiteral("\">\r\n                                                    <span class=\"label label-default label-hover\" style=\"");
							this.Write(string.Format("background-color: {0};", BatchStateRenderers.GetForegroundStateColor(batchState.Name)));
							base.WriteLiteral("\">\r\n                                                        ");
							this.Write(batchState.Name);
							base.WriteLiteral("\r\n                                                    </span>\r\n                                                </a>\r\n");
						}
						else
						{
							base.WriteLiteral("                                                <em>n/a</em>\r\n");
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
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                No background jobs found in \"awaiting batch\" state.\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>\r\n");
		}
	}
}
