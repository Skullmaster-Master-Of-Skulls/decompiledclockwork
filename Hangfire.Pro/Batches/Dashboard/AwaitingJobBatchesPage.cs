using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200002E RID: 46
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class AwaitingJobBatchesPage : RazorPage
	{
		// Token: 0x06000134 RID: 308 RVA: 0x00007328 File Offset: 0x00005528
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage("Awaiting Job Batches");
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			Pager pager;
			List<string> rangeFromSet;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection == null)
				{
					throw new NotSupportedException("Batches are not supported for your current job storage implementation.");
				}
				pager = new Pager(num, num2, jobStorageConnection.GetSetCount("batches:awaiting-job"));
				rangeFromSet = jobStorageConnection.GetRangeFromSet("batches:awaiting-job", pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
			}
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.BatchSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">Awaiting Job Batches</h1>\r\n\r\n");
			if (rangeFromSet.Count > 0)
			{
				base.WriteLiteral("            <div class=\"btn-toolbar btn-toolbar-top\">\r\n                ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
				base.WriteLiteral("            <table class=\"table table-hover\">\n                <thead>\n                <tr>\n                    <th class=\"min-width\">Id</th>\n                    <th>Description</th>\n                    <th class=\"min-width\">Items</th>\n                    <th class=\"min-width\">Options</th>\n                    <th class=\"min-width\">Antecedent</th>\n                    <th class=\"align-right\">Created</th>\n                </tr>\n                </thead>\n                <tbody>\n");
				foreach (string text in rangeFromSet)
				{
					StateData stateData = null;
					Dictionary<string, string> allEntriesFromHash;
					BatchAwaitingJobState batchAwaitingJobState;
					long num3;
					using (IStorageConnection connection2 = base.Storage.GetConnection())
					{
						JobStorageConnection jobStorageConnection2 = connection2 as JobStorageConnection;
						allEntriesFromHash = jobStorageConnection2.GetAllEntriesFromHash(string.Format("batch:{0}", text));
						batchAwaitingJobState = jobStorageConnection2.GetBatchState(text) as BatchAwaitingJobState;
						if (batchAwaitingJobState != null)
						{
							stateData = jobStorageConnection2.GetStateData(batchAwaitingJobState.AntecedentId);
						}
						num3 = jobStorageConnection2.GetSetCount(string.Format("batch:{0}:created", text)) + jobStorageConnection2.GetSetCount(string.Format("batch:{0}:created:batches", text));
					}
					base.WriteLiteral("                    <tr>\r\n");
					if (allEntriesFromHash == null)
					{
						base.WriteLiteral("                            <td colspan=\"5\"><em>Batch '");
						this.Write(text);
						base.WriteLiteral("' has already expired.</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                            <td class=\"min-width\">\r\n                                <a href=\"");
						this.Write(base.Url.BatchDetails(text));
						base.WriteLiteral("\">");
						this.Write(base.Html.BatchId(text, true));
						base.WriteLiteral("</a>\r\n                            </td>\r\n");
						base.WriteLiteral("                            <td>\r\n");
						if (allEntriesFromHash.ContainsKey("Description") && !string.IsNullOrWhiteSpace(allEntriesFromHash["Description"]))
						{
							base.WriteLiteral("                                    ");
							this.Write(allEntriesFromHash["Description"]);
							base.WriteLiteral("\r\n");
						}
						else
						{
							base.WriteLiteral("                                    <em>No description</em>\r\n");
						}
						base.WriteLiteral("                            </td>\r\n");
						base.WriteLiteral("                            <td>");
						this.Write(num3);
						base.WriteLiteral("</td>\r\n");
						if (batchAwaitingJobState == null)
						{
							base.WriteLiteral("                                <td colspan=\"2\"><em>State changed</em></td>\r\n");
						}
						else
						{
							base.WriteLiteral("                                <td>\r\n                                    <code>");
							this.Write(batchAwaitingJobState.Options.ToString("G"));
							base.WriteLiteral("</code>\r\n                                </td>\r\n");
							base.WriteLiteral("                                <td>\r\n");
							if (stateData != null)
							{
								base.WriteLiteral("                                        <a href=\"");
								this.Write(base.Url.JobDetails(batchAwaitingJobState.AntecedentId));
								base.WriteLiteral("\">\r\n                                            <span class=\"label label-default label-hover\" style=\"");
								this.Write(string.Format("background-color: {0};", JobHistoryRenderer.GetForegroundStateColor(stateData.Name)));
								base.WriteLiteral("\">\r\n                                                ");
								this.Write(stateData.Name);
								base.WriteLiteral("\r\n                                            </span>\r\n                                        </a>\r\n");
							}
							else
							{
								base.WriteLiteral("                                        <em>N/A</em>\r\n");
							}
							base.WriteLiteral("                                </td>\r\n");
						}
						base.WriteLiteral("                            <td class=\"min-width align-right\">\r\n");
						DateTime? dateTime = JobHelper.DeserializeNullableDateTime(allEntriesFromHash.ContainsKey("CreatedAt") ? allEntriesFromHash["CreatedAt"] : null);
						if (dateTime != null)
						{
							this.Write(base.Html.RelativeTime(dateTime.Value));
						}
						base.WriteLiteral("                            </td>\r\n");
					}
					base.WriteLiteral("                    </tr>\r\n");
				}
				base.WriteLiteral("                </tbody>\r\n            </table>\r\n");
				this.Write(base.Html.Paginator(pager));
			}
			else
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                No batches awaiting jobs found.\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>\r\n");
		}
	}
}
