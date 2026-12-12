using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x02000039 RID: 57
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class StartedBatchesPage : RazorPage
	{
		// Token: 0x0600015E RID: 350 RVA: 0x0000996C File Offset: 0x00007B6C
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage("Started Batches");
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
				pager = new Pager(num, num2, jobStorageConnection.GetSetCount("batches:started"));
				rangeFromSet = jobStorageConnection.GetRangeFromSet("batches:started", pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
			}
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.BatchSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">Started Batches</h1>\r\n\r\n");
			if (rangeFromSet.Count > 0)
			{
				base.WriteLiteral("            <div class=\"btn-toolbar btn-toolbar-top\">\r\n                ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\r\n            </div>\r\n");
				base.WriteLiteral("            <table class=\"table table-hover\">\n                <thead>\n                <tr>\n                    <th class=\"min-width\">Id</th>\n                    <th>Description</th>\n                    <th class=\"min-width align-right\">Non-finished</th>\n                    <th style=\"width: 30%;\">Progress</th>\n                    <th class=\"align-right\">Created</th>\n                </tr>\n                </thead>\n                <tbody>\n");
				foreach (string text in rangeFromSet)
				{
					long num4;
					long num5;
					long num6;
					long num7;
					long num8;
					Dictionary<string, string> allEntriesFromHash;
					using (IStorageConnection connection2 = base.Storage.GetConnection())
					{
						JobStorageConnection jobStorageConnection2 = connection2 as JobStorageConnection;
						long num3 = jobStorageConnection2.GetSetCount(string.Format("batch:{0}:created", text)) + jobStorageConnection2.GetSetCount(string.Format("batch:{0}:created:batches", text));
						num4 = jobStorageConnection2.GetSetCount(string.Format("batch:{0}:pending", text)) + jobStorageConnection2.GetSetCount(string.Format("batch:{0}:pending:batches", text));
						num5 = jobStorageConnection2.GetSetCount(string.Format("batch:{0}:processing", text)) + jobStorageConnection2.GetSetCount(string.Format("batch:{0}:processing:batches", text));
						num6 = jobStorageConnection2.GetSetCount(string.Format("batch:{0}:succeeded", text)) + jobStorageConnection2.GetSetCount(string.Format("batch:{0}:succeeded:batches", text));
						num7 = jobStorageConnection2.GetSetCount(string.Format("batch:{0}:finished", text)) + jobStorageConnection2.GetSetCount(string.Format("batch:{0}:finished:batches", text));
						num8 = num3 + num4 + num5 + num6 + num7;
						allEntriesFromHash = jobStorageConnection2.GetAllEntriesFromHash(string.Format("batch:{0}", text));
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
						base.WriteLiteral("                            <td class=\"min-width align-right\">");
						this.Write(num4 + num5);
						base.WriteLiteral("/");
						this.Write(num8);
						base.WriteLiteral("</td>\r\n");
						base.WriteLiteral("                            <td>\r\n                                <div class=\"progress progress-striped active\" style=\"margin-bottom: 0;\">\r\n");
						string text2 = ((double)num6 / (double)num8 * 100.0).ToString(CultureInfo.InvariantCulture);
						string text3 = ((double)num7 / (double)num8 * 100.0).ToString(CultureInfo.InvariantCulture);
						string text4 = ((double)num5 / (double)num8 * 100.0).ToString(CultureInfo.InvariantCulture);
						base.WriteLiteral("                                    <div title=\"");
						this.Write(num6);
						base.WriteLiteral(" item(s) succeeded\" class=\"progress-bar progress-bar-success\" role=\"progressbar\" aria-valuenow=\"");
						this.Write(text2);
						base.WriteLiteral("\" aria-valuemin=\"0\" aria-valuemax=\"100\" style=\"width: ");
						this.Write(text2);
						base.WriteLiteral("%;\">\r\n                                        <span class=\"sr-only\">");
						this.Write(text2);
						base.WriteLiteral("% Succeeded</span>\r\n                                    </div>\r\n                                    <div title=\"");
						this.Write(num7);
						base.WriteLiteral(" item(s) finished\" class=\"progress-bar progress-bar-default\" role=\"progressbar\" aria-valuenow=\"");
						this.Write(text3);
						base.WriteLiteral("\" aria-valuemin=\"0\" aria-valuemax=\"100\" style=\"width: ");
						this.Write(text3);
						base.WriteLiteral("%; background-color: #999;\">\r\n                                        <span class=\"sr-only\">");
						this.Write(text3);
						base.WriteLiteral("% Finished</span>\r\n                                    </div>\r\n                                    <div title=\"");
						this.Write(num5);
						base.WriteLiteral(" item(s) processing\" class=\"progress-bar progress-bar-warning\" role=\"progressbar\" aria-valuenow=\"");
						this.Write(text4);
						base.WriteLiteral("\" aria-valuemin=\"0\" aria-valuemax=\"100\" style=\"width: ");
						this.Write(text4);
						base.WriteLiteral("%;\">\r\n                                        <span class=\"sr-only\">");
						this.Write(text4);
						base.WriteLiteral("% Processing</span>\r\n                                    </div>\r\n                                </div>\r\n                            </td>\r\n");
						base.WriteLiteral("                            <td class=\"min-width align-right\">\r\n");
						DateTime? dateTime = JobHelper.DeserializeNullableDateTime((allEntriesFromHash != null && allEntriesFromHash.ContainsKey("CreatedAt")) ? allEntriesFromHash["CreatedAt"] : null);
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
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                No started batches found.\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
