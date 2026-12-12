using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Common;
using Hangfire.Dashboard.Resources;
using Hangfire.States;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000DD RID: 221
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class JobDetailsPage : RazorPage
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x0001187C File Offset: 0x0000FA7C
		public JobDetailsPage(string jobId)
		{
			this.JobId = jobId;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001188C File Offset: 0x0000FA8C
		public string JobId { get; }

		// Token: 0x06000598 RID: 1432 RVA: 0x00011894 File Offset: 0x0000FA94
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			IMonitoringApi monitoringApi = base.Storage.GetMonitoringApi();
			JobDetailsDto jobDetailsDto = monitoringApi.JobDetails(this.JobId);
			string text = null;
			if (jobDetailsDto != null)
			{
				text = ((jobDetailsDto.Job != null) ? base.Html.JobName(jobDetailsDto.Job) : null);
				jobDetailsDto.History.Add(new StateHistoryDto
				{
					StateName = "Created",
					CreatedAt = (jobDetailsDto.CreatedAt ?? default(DateTime))
				});
			}
			text = text ?? Strings.Common_Job;
			base.Layout = new LayoutPage(text);
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.JobsSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        <h1 class=\"page-header\">");
			this.Write(text);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (jobDetailsDto == null)
			{
				base.WriteLiteral("            <div class=\"alert alert-warning\">\r\n                ");
				this.Write(string.Format(Strings.JobDetailsPage_JobExpired, this.JobId));
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				StateHistoryDto currentState = jobDetailsDto.History[0];
				if (currentState.StateName == ProcessingState.StateName)
				{
					ServerDto serverDto = monitoringApi.Servers().FirstOrDefault<ServerDto>((ServerDto x) => x.Name == currentState.Data["ServerId"]);
					if (serverDto == null)
					{
						base.WriteLiteral("                    <div class=\"alert alert-danger\">\r\n                        ");
						this.Write(base.Html.Raw(string.Format(Strings.JobDetailsPage_JobAbortedNotActive_Warning_Html, currentState.Data["ServerId"], base.Url.To("/servers"))));
						base.WriteLiteral("\r\n                    </div>\r\n");
					}
					else if (serverDto.Heartbeat != null && serverDto.Heartbeat < DateTime.UtcNow.AddMinutes(-1.0))
					{
						base.WriteLiteral("                    <div class=\"alert alert-warning\">\r\n                        ");
						this.Write(base.Html.Raw(string.Format(Strings.JobDetailsPage_JobAbortedWithHeartbeat_Warning_Html, serverDto.Name)));
						base.WriteLiteral("\r\n                    </div>\r\n");
					}
				}
				if (jobDetailsDto.ExpireAt != null)
				{
					base.WriteLiteral("                <div class=\"alert alert-info\">\r\n                    ");
					this.Write(base.Html.Raw(string.Format(Strings.JobDetailsPage_JobFinished_Warning_Html, JobHelper.ToTimestamp(jobDetailsDto.ExpireAt.Value), jobDetailsDto.ExpireAt)));
					base.WriteLiteral("\r\n                </div>\r\n");
				}
				base.WriteLiteral("            <div class=\"job-snippet\">\r\n                <div class=\"job-snippet-code\">\r\n                    <pre><code><span class=\"comment\">// ");
				this.Write(Strings.JobDetailsPage_JobId);
				base.WriteLiteral(": ");
				this.Write(base.Html.JobId(this.JobId.ToString(), false));
				base.WriteLiteral("</span>\r\n");
				this.Write(JobMethodCallRenderer.Render(jobDetailsDto.Job));
				base.WriteLiteral("\r\n</code></pre>\r\n                </div>\r\n\r\n");
				if (jobDetailsDto.Properties.Count > 0)
				{
					base.WriteLiteral("                    <div class=\"job-snippet-properties\">\r\n                        <dl>\r\n");
					foreach (KeyValuePair<string, string> keyValuePair in jobDetailsDto.Properties.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> x) => x.Key != "Continuations"))
					{
						base.WriteLiteral("                                <dt>");
						this.Write(keyValuePair.Key);
						base.WriteLiteral("</dt>\r\n");
						base.WriteLiteral("                                <dd><pre><code>");
						this.Write(keyValuePair.Value);
						base.WriteLiteral("</code></pre></dd>\r\n");
					}
					base.WriteLiteral("                        </dl>\r\n                    </div>\r\n");
				}
				base.WriteLiteral("            </div>\r\n");
				if (jobDetailsDto.Properties.ContainsKey("Continuations"))
				{
					List<ContinuationsSupportAttribute.Continuation> list;
					using (IStorageConnection connection = base.Storage.GetConnection())
					{
						list = JobHelper.FromJson<List<ContinuationsSupportAttribute.Continuation>>(connection.GetJobParameter(this.JobId, "Continuations")) ?? new List<ContinuationsSupportAttribute.Continuation>();
					}
					if (list.Count > 0)
					{
						base.WriteLiteral("                    <h3>");
						this.Write(Strings.Common_Continuations);
						base.WriteLiteral("</h3>\r\n");
						base.WriteLiteral("                    <div class=\"table-responsive\">\r\n                        <table class=\"table\">\r\n                            <thead>\r\n                            <tr>\r\n                                <th class=\"min-width\">");
						this.Write(Strings.Common_Id);
						base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
						this.Write(Strings.Common_Condition);
						base.WriteLiteral("</th>\r\n                                <th class=\"min-width\">");
						this.Write(Strings.Common_State);
						base.WriteLiteral("</th>\r\n                                <th>");
						this.Write(Strings.Common_Job);
						base.WriteLiteral("</th>\r\n                                <th class=\"align-right\">");
						this.Write(Strings.Common_Created);
						base.WriteLiteral("</th>\r\n                            </tr>\r\n                            </thead>\r\n                            <tbody>\r\n");
						foreach (ContinuationsSupportAttribute.Continuation continuation in list)
						{
							JobData jobData;
							using (IStorageConnection connection2 = base.Storage.GetConnection())
							{
								jobData = connection2.GetJobData(continuation.JobId);
							}
							base.WriteLiteral("                                <tr>\r\n");
							if (jobData == null)
							{
								base.WriteLiteral("                                        <td colspan=\"5\"><em>");
								this.Write(string.Format(Strings.JobDetailsPage_JobExpired, continuation.JobId));
								base.WriteLiteral("</em></td>\r\n");
							}
							else
							{
								base.WriteLiteral("                                        <td class=\"min-width\">");
								this.Write(base.Html.JobIdLink(continuation.JobId));
								base.WriteLiteral("</td>\r\n");
								base.WriteLiteral("                                        <td class=\"min-width\"><code>");
								this.Write(continuation.Options.ToString("G"));
								base.WriteLiteral("</code></td>\r\n");
								base.WriteLiteral("                                        <td class=\"min-width\">");
								this.Write(base.Html.StateLabel(jobData.State));
								base.WriteLiteral("</td>\r\n");
								base.WriteLiteral("                                        <td class=\"word-break\">");
								this.Write(base.Html.JobNameLink(continuation.JobId, jobData.Job));
								base.WriteLiteral("</td>\r\n");
								base.WriteLiteral("                                        <td class=\"align-right\">");
								this.Write(base.Html.RelativeTime(jobData.CreatedAt));
								base.WriteLiteral("</td>\r\n");
							}
							base.WriteLiteral("                                </tr>\r\n");
						}
						base.WriteLiteral("                            </tbody>\r\n                        </table>\r\n                    </div>\r\n");
					}
				}
				base.WriteLiteral("            <h3>\r\n");
				if (jobDetailsDto.History.Count > 1)
				{
					base.WriteLiteral("                    <span class=\"job-snippet-buttons pull-right\">\r\n                        <button class=\"btn btn-sm btn-default\" data-ajax=\"");
					this.Write(base.Url.To("/jobs/actions/requeue/" + this.JobId));
					base.WriteLiteral("\" data-loading-text=\"");
					this.Write(Strings.Common_Enqueueing);
					base.WriteLiteral("\">");
					this.Write(Strings.JobDetailsPage_Requeue);
					base.WriteLiteral("</button>\r\n                        <button class=\"btn btn-sm btn-death\" data-ajax=\"");
					this.Write(base.Url.To("/jobs/actions/delete/" + this.JobId));
					base.WriteLiteral("\" data-loading-text=\"");
					this.Write(Strings.Common_Deleting);
					base.WriteLiteral("\" data-confirm=\"");
					this.Write(Strings.JobDetailsPage_DeleteConfirm);
					base.WriteLiteral("\">");
					this.Write(Strings.Common_Delete);
					base.WriteLiteral("</button>\r\n                    </span>\r\n");
				}
				base.WriteLiteral("\r\n                ");
				this.Write(Strings.JobDetailsPage_State);
				base.WriteLiteral("\r\n            </h3>\r\n");
				int num = 0;
				foreach (StateHistoryDto stateHistoryDto in jobDetailsDto.History)
				{
					string foregroundStateColor = JobHistoryRenderer.GetForegroundStateColor(stateHistoryDto.StateName);
					string backgroundStateColor = JobHistoryRenderer.GetBackgroundStateColor(stateHistoryDto.StateName);
					base.WriteLiteral("                <div class=\"state-card\" style=\"");
					this.Write((num == 0) ? string.Format("border-color: {0}", foregroundStateColor) : null);
					base.WriteLiteral("\">\r\n                    <h4 class=\"state-card-title\" style=\"");
					this.Write((num == 0) ? string.Format("color: {0}", foregroundStateColor) : null);
					base.WriteLiteral("\">\r\n                        <small class=\"pull-right text-muted\">\r\n");
					if (num == jobDetailsDto.History.Count - 1)
					{
						this.Write(base.Html.RelativeTime(stateHistoryDto.CreatedAt));
					}
					else
					{
						string text2 = base.Html.ToHumanDuration(new TimeSpan?(stateHistoryDto.CreatedAt - jobDetailsDto.History[num + 1].CreatedAt), true);
						if (num == 0)
						{
							base.WriteLiteral("                                    ");
							base.WriteLiteral(" ");
							this.Write(base.Html.RelativeTime(stateHistoryDto.CreatedAt));
							base.WriteLiteral(" (");
							this.Write(text2);
							base.WriteLiteral(")\r\n");
						}
						else
						{
							base.WriteLiteral("                                    ");
							base.WriteLiteral(" ");
							this.Write(base.Html.MomentTitle(stateHistoryDto.CreatedAt, text2));
							base.WriteLiteral("\r\n");
						}
					}
					base.WriteLiteral("                        </small>\r\n\r\n                        ");
					this.Write(stateHistoryDto.StateName);
					base.WriteLiteral("\r\n                    </h4>\r\n\r\n");
					if (!string.IsNullOrWhiteSpace(stateHistoryDto.Reason))
					{
						base.WriteLiteral("                        <p class=\"state-card-text text-muted\">");
						this.Write(stateHistoryDto.Reason);
						base.WriteLiteral("</p>\r\n");
					}
					base.WriteLiteral("\r\n");
					NonEscapedString nonEscapedString = base.Html.RenderHistory(stateHistoryDto.StateName, stateHistoryDto.Data);
					base.WriteLiteral("\r\n");
					if (nonEscapedString != null)
					{
						base.WriteLiteral("                        <div class=\"state-card-body\" style=\"");
						this.Write((num == 0) ? string.Format("background-color: {0}", backgroundStateColor) : null);
						base.WriteLiteral("\">\r\n                            ");
						this.Write(nonEscapedString);
						base.WriteLiteral("\r\n                        </div>\r\n");
					}
					base.WriteLiteral("                </div>\r\n");
					num++;
				}
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
