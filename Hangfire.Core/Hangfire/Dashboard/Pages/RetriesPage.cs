using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Common;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D6 RID: 214
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class RetriesPage : RazorPage
	{
		// Token: 0x06000585 RID: 1413 RVA: 0x0000FC98 File Offset: 0x0000DE98
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.RetriesPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			Pager pager = null;
			List<string> list = null;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection != null)
				{
					pager = new Pager(num, num2, jobStorageConnection.GetSetCount("retries"));
					list = jobStorageConnection.GetRangeFromSet("retries", pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				}
			}
			base.WriteLiteral("\r\n");
			if (pager == null)
			{
				base.WriteLiteral("    <div class=\"alert alert-warning\">\r\n        ");
				this.Write(base.Html.Raw(string.Format(Strings.RetriesPage_Warning_Html, base.Url.To("/jobs/scheduled"))));
				base.WriteLiteral("\r\n    </div>\r\n");
				return;
			}
			base.WriteLiteral("    <div class=\"row\">\r\n        <div class=\"col-md-12\">\r\n            <h1 class=\"page-header\">");
			this.Write(Strings.RetriesPage_Title);
			base.WriteLiteral("</h1>\r\n");
			if (list.Count == 0)
			{
				base.WriteLiteral("                <div class=\"alert alert-success\">\r\n                    ");
				this.Write(Strings.RetriesPage_NoJobs);
				base.WriteLiteral("\r\n                </div>\r\n");
			}
			else
			{
				base.WriteLiteral("                <div class=\"js-jobs-list\">\r\n                    <div class=\"btn-toolbar btn-toolbar-top\">\r\n                        <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                                data-url=\"");
				this.Write(base.Url.To("/jobs/scheduled/enqueue"));
				base.WriteLiteral("\"\r\n                                data-loading-text=\"");
				this.Write(Strings.Common_Enqueueing);
				base.WriteLiteral("\"\r\n                                disabled=\"disabled\">\r\n                            <span class=\"glyphicon glyphicon-repeat\"></span>\r\n                            ");
				this.Write(Strings.Common_EnqueueButton_Text);
				base.WriteLiteral("\r\n                        </button>\r\n\r\n                        <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                                data-url=\"");
				this.Write(base.Url.To("/jobs/scheduled/delete"));
				base.WriteLiteral("\"\r\n                                data-loading-text=\"");
				this.Write(Strings.Common_Deleting);
				base.WriteLiteral("\"\r\n                                data-confirm=\"");
				this.Write(Strings.Common_DeleteConfirm);
				base.WriteLiteral("\"\r\n                                disabled=\"disabled\">\r\n                            <span class=\"glyphicon glyphicon-remove\"></span>\r\n                            ");
				this.Write(Strings.Common_DeleteSelected);
				base.WriteLiteral("\r\n                        </button>\r\n\r\n                        ");
				this.Write(base.Html.PerPageSelector(pager));
				base.WriteLiteral("\n                    </div>\n\n                    <div class=\"table-responsive\">\n                        <table class=\"table table-hover\">\n                            <thead>\n                                <tr>\n                                    <th class=\"min-width\">\n                                        <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                    </th>\n                                    <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                    <th class=\"min-width\">");
				this.Write(Strings.Common_State);
				base.WriteLiteral("</th>\r\n                                    <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                    <th>");
				this.Write(Strings.Common_Reason);
				base.WriteLiteral("</th>\r\n                                    <th class=\"align-right\">");
				this.Write(Strings.Common_Retry);
				base.WriteLiteral("</th>\r\n                                    <th class=\"align-right\">");
				this.Write(Strings.Common_Created);
				base.WriteLiteral("</th>\r\n                                </tr>\r\n                            </thead>\r\n                            <tbody>\r\n");
				foreach (string text in list)
				{
					JobData jobData;
					StateData stateData;
					using (IStorageConnection connection2 = base.Storage.GetConnection())
					{
						jobData = connection2.GetJobData(text);
						stateData = connection2.GetStateData(text);
					}
					base.WriteLiteral("                                    <tr class=\"js-jobs-list-row ");
					this.Write((jobData != null) ? "hover" : null);
					base.WriteLiteral("\">\r\n                                        <td>\r\n                                            <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
					this.Write(text);
					base.WriteLiteral("\" />\r\n                                        </td>\r\n                                        <td class=\"min-width\">\r\n                                            ");
					this.Write(base.Html.JobIdLink(text));
					base.WriteLiteral("\r\n                                        </td>\r\n");
					if (jobData == null)
					{
						base.WriteLiteral("                                            <td colspan=\"5\"><em>Job expired.</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                                            <td class=\"min-width\">\r\n                                                ");
						this.Write(base.Html.StateLabel(jobData.State));
						base.WriteLiteral("\r\n                                            </td>\r\n");
						base.WriteLiteral("                                            <td class=\"word-break\">\r\n                                                ");
						this.Write(base.Html.JobNameLink(text, jobData.Job));
						base.WriteLiteral("\r\n                                            </td>\r\n");
						base.WriteLiteral("                                            <td>\r\n                                                ");
						this.Write((stateData != null) ? stateData.Reason : null);
						base.WriteLiteral("\r\n                                            </td>\r\n");
						base.WriteLiteral("                                            <td class=\"align-right\">\r\n");
						if (stateData != null && stateData.Data.ContainsKey("EnqueueAt"))
						{
							this.Write(base.Html.RelativeTime(JobHelper.DeserializeDateTime(stateData.Data["EnqueueAt"])));
						}
						base.WriteLiteral("                                            </td>\r\n");
						base.WriteLiteral("                                            <td class=\"align-right\">\r\n                                                ");
						this.Write(base.Html.RelativeTime(jobData.CreatedAt));
						base.WriteLiteral("\r\n                                            </td>\r\n");
					}
					base.WriteLiteral("                                    </tr>\r\n");
				}
				base.WriteLiteral("                            </tbody>\r\n                        </table>\r\n                    </div>\r\n\r\n                    ");
				this.Write(base.Html.Paginator(pager));
				base.WriteLiteral("\r\n                </div>\r\n");
			}
			base.WriteLiteral("        </div>\r\n    </div>\r\n");
		}
	}
}
