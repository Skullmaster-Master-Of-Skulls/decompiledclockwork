using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using CronExpressionDescriptor;
using Hangfire.Dashboard.Resources;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E1 RID: 225
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class RecurringJobsPage : RazorPage
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x000130F4 File Offset: 0x000112F4
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.RecurringJobsPage_Title);
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			Pager pager = null;
			List<RecurringJobDto> list;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				if (jobStorageConnection != null)
				{
					pager = new Pager(num, num2, jobStorageConnection.GetRecurringJobCount());
					list = jobStorageConnection.GetRecurringJobs(pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				}
				else
				{
					list = connection.GetRecurringJobs();
				}
			}
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-12\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.RecurringJobsPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (list.Count == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                ");
				this.Write(Strings.RecurringJobsPage_NoJobs);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"js-jobs-list\">\r\n                <div class=\"btn-toolbar btn-toolbar-top\">\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-primary\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/recurring/trigger"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.RecurringJobsPage_Triggering);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-play-circle\"></span>\r\n                        ");
				this.Write(Strings.RecurringJobsPage_TriggerNow);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n                    <button class=\"js-jobs-list-command btn btn-sm btn-default\"\r\n                            data-url=\"");
				this.Write(base.Url.To("/recurring/remove"));
				base.WriteLiteral("\"\r\n                            data-loading-text=\"");
				this.Write(Strings.Common_Deleting);
				base.WriteLiteral("\"\r\n                            data-confirm=\"");
				this.Write(Strings.Common_DeleteConfirm);
				base.WriteLiteral("\"\r\n                            disabled=\"disabled\">\r\n                        <span class=\"glyphicon glyphicon-remove\"></span>\r\n                        ");
				this.Write(Strings.Common_Delete);
				base.WriteLiteral("\r\n                    </button>\r\n\r\n");
				if (pager != null)
				{
					base.WriteLiteral("                        ");
					base.WriteLiteral(" ");
					this.Write(base.Html.PerPageSelector(pager));
					base.WriteLiteral("\r\n");
				}
				base.WriteLiteral("                </div>\n\n                <div class=\"table-responsive\">\n                    <table class=\"table\">\n                        <thead>\n                            <tr>\n                                <th class=\"min-width\">\n                                    <input type=\"checkbox\" class=\"js-jobs-list-select-all\" />\n                                </th>\n                                <th class=\"min-width\">");
				this.Write(Strings.Common_Id);
				base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
				this.Write(Strings.RecurringJobsPage_Table_Cron);
				base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
				this.Write(Strings.RecurringJobsPage_Table_TimeZone);
				base.WriteLiteral("</th>\r\n                                <th>");
				this.Write(Strings.Common_Job);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right min-width\">");
				this.Write(Strings.RecurringJobsPage_Table_NextExecution);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right min-width\">");
				this.Write(Strings.RecurringJobsPage_Table_LastExecution);
				base.WriteLiteral("</th>\r\n                                <th class=\"align-right min-width\">");
				this.Write(Strings.Common_Created);
				base.WriteLiteral("</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n");
				foreach (RecurringJobDto recurringJobDto in list)
				{
					base.WriteLiteral("                                <tr class=\"js-jobs-list-row hover\">\r\n                                    <td>\r\n                                        <input type=\"checkbox\" class=\"js-jobs-list-checkbox\" name=\"jobs[]\" value=\"");
					this.Write(recurringJobDto.Id);
					base.WriteLiteral("\" />\r\n                                    </td>\r\n                                    <td class=\"min-width\">");
					this.Write(recurringJobDto.Id);
					base.WriteLiteral("</td>\r\n                                    <td class=\"min-width\">\r\n                                        ");
					base.WriteLiteral("\r\n");
					string text = null;
					try
					{
						text = (string.IsNullOrEmpty(recurringJobDto.Cron) ? null : ExpressionDescriptor.GetDescription(recurringJobDto.Cron));
					}
					catch (FormatException)
					{
					}
					base.WriteLiteral("\r\n");
					if (text != null)
					{
						base.WriteLiteral("                                            <code title=\"");
						this.Write(text);
						base.WriteLiteral("\">");
						this.Write(recurringJobDto.Cron);
						base.WriteLiteral("</code>\r\n");
					}
					else
					{
						base.WriteLiteral("                                            <code>");
						this.Write(recurringJobDto.Cron);
						base.WriteLiteral("</code>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"min-width\">\r\n");
					if (!string.IsNullOrWhiteSpace(recurringJobDto.TimeZoneId))
					{
						base.WriteLiteral("                                            <span title=\"");
						this.Write(TimeZoneInfo.FindSystemTimeZoneById(recurringJobDto.TimeZoneId).DisplayName);
						base.WriteLiteral("\" data-container=\"body\">");
						this.Write(recurringJobDto.TimeZoneId);
						base.WriteLiteral("</span>\r\n");
					}
					else
					{
						base.WriteLiteral("                                            ");
						base.WriteLiteral(" UTC\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"word-break\">\r\n");
					if (recurringJobDto.Job != null)
					{
						base.WriteLiteral("                                            ");
						base.WriteLiteral(" ");
						this.Write(base.Html.JobName(recurringJobDto.Job));
						base.WriteLiteral("\r\n");
					}
					else
					{
						base.WriteLiteral("                                            <em>");
						this.Write(recurringJobDto.LoadException.InnerException.Message);
						base.WriteLiteral("</em>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"align-right min-width\">\r\n");
					if (recurringJobDto.NextExecution != null)
					{
						this.Write(base.Html.RelativeTime(recurringJobDto.NextExecution.Value));
					}
					else
					{
						base.WriteLiteral("                                            <em>");
						this.Write(Strings.Common_NotAvailable);
						base.WriteLiteral("</em>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"align-right min-width\">\r\n");
					if (recurringJobDto.LastExecution != null)
					{
						if (!string.IsNullOrEmpty(recurringJobDto.LastJobId))
						{
							base.WriteLiteral("                                                <a href=\"");
							this.Write(base.Url.JobDetails(recurringJobDto.LastJobId));
							base.WriteLiteral("\">\r\n                                                    <span class=\"label label-default label-hover\" style=\"");
							this.Write(string.Format("background-color: {0};", JobHistoryRenderer.GetForegroundStateColor(recurringJobDto.LastJobState ?? EnqueuedState.StateName)));
							base.WriteLiteral("\">\r\n                                                        ");
							this.Write(base.Html.RelativeTime(recurringJobDto.LastExecution.Value));
							base.WriteLiteral("\r\n                                                    </span>\r\n                                                </a>\r\n");
						}
						else
						{
							base.WriteLiteral("                                                <em>\r\n                                                    ");
							this.Write(Strings.RecurringJobsPage_Canceled);
							base.WriteLiteral(" ");
							this.Write(base.Html.RelativeTime(recurringJobDto.LastExecution.Value));
							base.WriteLiteral("\r\n                                                </em>\r\n");
						}
					}
					else
					{
						base.WriteLiteral("                                            <em>");
						this.Write(Strings.Common_NotAvailable);
						base.WriteLiteral("</em>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                    <td class=\"align-right min-width\">\r\n");
					if (recurringJobDto.CreatedAt != null)
					{
						this.Write(base.Html.RelativeTime(recurringJobDto.CreatedAt.Value));
					}
					else
					{
						base.WriteLiteral("                                            <em>N/A</em>\r\n");
					}
					base.WriteLiteral("                                    </td>\r\n                                </tr>\r\n");
				}
				base.WriteLiteral("                        </tbody>\r\n                    </table>\r\n                </div>\r\n\r\n");
				if (pager != null)
				{
					base.WriteLiteral("                    ");
					base.WriteLiteral(" ");
					this.Write(base.Html.Paginator(pager));
					base.WriteLiteral("\r\n");
				}
				base.WriteLiteral("            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>    ");
		}
	}
}
