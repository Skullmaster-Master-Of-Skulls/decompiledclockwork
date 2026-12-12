using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200003E RID: 62
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class _BatchJobList : RazorPage
	{
		// Token: 0x0600016B RID: 363 RVA: 0x0000AEC0 File Offset: 0x000090C0
		public _BatchJobList(Pager pager, ICollection<string> jobIds, ICollection<string> batchIds)
		{
			this.Pager = pager;
			this.JobIds = jobIds;
			this.BatchIds = batchIds;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000AEDD File Offset: 0x000090DD
		public Pager Pager { get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000AEE5 File Offset: 0x000090E5
		public ICollection<string> JobIds { get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000AEED File Offset: 0x000090ED
		public ICollection<string> BatchIds { get; }

		// Token: 0x0600016F RID: 367 RVA: 0x0000AEF8 File Offset: 0x000090F8
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.WriteLiteral("\r\n");
			this.Write(base.Html.PerPageSelector(this.Pager));
			base.WriteLiteral("\r\n\r\n");
			if (this.JobIds.Count > 0)
			{
				base.WriteLiteral("    <h4>Background Jobs</h4>\r\n");
				base.WriteLiteral("    <div class=\"js-jobs-list\">\r\n        <div class=\"btn-toolbar btn-toolbar-top\">\r\n\r\n\r\n            <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                    data-url=\"");
				this.Write(base.Url.To("/batches/requeue"));
				base.WriteLiteral("\"\n                    data-loading-text=\"Enqueueing...\">\n                <span class=\"glyphicon glyphicon-repeat\"></span>\n                Requeue jobs\n            </button>\n\n            <button class=\"js-jobs-list-command btn btn-sm btn-default\"\n                    data-url=\"");
				this.Write(base.Url.To("/batches/delete"));
				base.WriteLiteral("\"\n                    data-loading-text=\"Deleting...\"\n                    data-confirm=\"Do you really want to DELETE ALL selected jobs?\">\n                <span class=\"glyphicon glyphicon-remove\"></span>\n                Delete selected\n            </button>\n        </div>\n\n        <table class=\"table table-hover\">\n            <thead>\n            <tr>\n                <th class=\"min-width\">\n                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\"/>\n                </th>\n                <th class=\"min-width\">Id</th>\n                <th class=\"min-width\">State</th>\n                <th>Job</th>\n                <th class=\"align-right\">Created</th>\n            </tr>\n            </thead>\n            <tbody>\n");
				foreach (string text in this.JobIds)
				{
					JobData jobData;
					using (IStorageConnection connection = base.Storage.GetConnection())
					{
						jobData = connection.GetJobData(text);
					}
					base.WriteLiteral("                <tr class=\"js-jobs-list-row ");
					this.Write((jobData != null) ? "hover" : null);
					base.WriteLiteral("\">\r\n                    <td>\r\n                        <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
					this.Write(text);
					base.WriteLiteral("\"/>\r\n                    </td>\r\n                    <td class=\"min-width\">\r\n                        ");
					this.Write(base.Html.JobIdLink(text));
					base.WriteLiteral("\r\n                    </td>\r\n");
					if (jobData == null)
					{
						base.WriteLiteral("                        <td colspan=\"3\"><em>Job expired.</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                        <td class=\"min-width\">\r\n");
						if (jobData.State != null)
						{
							this.Write(base.Html.StateLabel(jobData.State));
						}
						else
						{
							base.WriteLiteral("                                <span class=\"label label-default\">Created</span>\r\n");
						}
						base.WriteLiteral("                        </td>\r\n");
						base.WriteLiteral("                        <td>\r\n                            ");
						this.Write(base.Html.JobNameLink(text, jobData.Job));
						base.WriteLiteral("\r\n                        </td>\r\n");
						base.WriteLiteral("                        <td class=\"align-right\">\r\n                            ");
						this.Write(base.Html.RelativeTime(jobData.CreatedAt));
						base.WriteLiteral("\r\n                        </td>\r\n");
					}
					base.WriteLiteral("                </tr>\r\n");
				}
				base.WriteLiteral("            </tbody>\r\n        </table>\r\n    </div>\r\n");
			}
			base.WriteLiteral("\r\n");
			if (this.BatchIds != null && this.BatchIds.Count > 0)
			{
				base.WriteLiteral("    <h4>Batches</h4>\r\n");
				base.WriteLiteral("    <table class=\"table\">\n        <thead>\n        <tr>\n            <th class=\"min-width\">Id</th>\n            <th class=\"min-width\">State</th>\n            <th>Description</th>\n            <th class=\"align-right\">Created</th>\n        </tr> \n        </thead>\n        <tbody>\n");
				foreach (string text2 in this.BatchIds)
				{
					IReadOnlyDictionary<string, string> batch;
					IBatchState batchState;
					using (JobStorageConnection jobStorageConnection = base.Storage.GetConnection().AsJobStorageConnection())
					{
						batch = jobStorageConnection.GetBatch(text2);
						batchState = jobStorageConnection.GetBatchState(text2);
					}
					base.WriteLiteral("            <tr>\r\n                <td class=\"min-width\">\r\n                    ");
					this.Write(base.Html.BatchIdLink(text2, true));
					base.WriteLiteral("\r\n                </td>\r\n");
					if (batch == null)
					{
						base.WriteLiteral("                    <td colspan=\"3\"><em>Batch expired.</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                    <td class=\"min-width\">\r\n");
						if (batchState != null)
						{
							base.WriteLiteral("                            <a href=\"");
							this.Write(base.Url.BatchDetails(text2));
							base.WriteLiteral("\">\r\n                                <span class=\"label label-default label-hover\" style=\"");
							this.Write(string.Format("background-color: {0};", BatchStateRenderers.GetForegroundStateColor(batchState.Name)));
							base.WriteLiteral("\">\r\n                                    ");
							this.Write(batchState.Name);
							base.WriteLiteral("\r\n                                </span>\r\n                            </a>\r\n");
						}
						else
						{
							base.WriteLiteral("                            <span class=\"label label-default\">Created</span>\r\n");
						}
						base.WriteLiteral("                    </td>\r\n");
						base.WriteLiteral("                    <td>\r\n");
						if (batch.ContainsKey("Description") && !string.IsNullOrWhiteSpace(batch["Description"]))
						{
							base.WriteLiteral("                            ");
							base.WriteLiteral(" ");
							this.Write(batch["Description"]);
							base.WriteLiteral("\r\n");
						}
						else
						{
							base.WriteLiteral("                            <em>No description</em>\r\n");
						}
						base.WriteLiteral("                    </td>\r\n");
						base.WriteLiteral("                    <td class=\"align-right\">\r\n                        ");
						this.Write(base.Html.RelativeTime(JobHelper.DeserializeDateTime(batch["CreatedAt"])));
						base.WriteLiteral("\r\n                    </td>\r\n");
					}
					base.WriteLiteral("            </tr>\r\n");
				}
				base.WriteLiteral("        </tbody>\r\n    </table>\r\n");
			}
			base.WriteLiteral("\r\n");
			if (this.Pager.TotalPageCount > 1)
			{
				this.Write(base.Html.Paginator(this.Pager));
			}
		}
	}
}
