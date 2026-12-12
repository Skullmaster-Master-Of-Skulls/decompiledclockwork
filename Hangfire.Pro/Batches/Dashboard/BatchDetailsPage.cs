using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200002F RID: 47
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class BatchDetailsPage : RazorPage
	{
		// Token: 0x06000136 RID: 310 RVA: 0x000077D4 File Offset: 0x000059D4
		public BatchDetailsPage(string batchId)
		{
			this.BatchId = batchId;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000077E3 File Offset: 0x000059E3
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000077EB File Offset: 0x000059EB
		public string BatchId { get; private set; }

		// Token: 0x06000139 RID: 313 RVA: 0x000077F4 File Offset: 0x000059F4
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			Dictionary<string, string> allEntriesFromHash;
			List<IBatchState> batchStates;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				allEntriesFromHash = jobStorageConnection.GetAllEntriesFromHash(string.Format("batch:{0}", this.BatchId));
				batchStates = jobStorageConnection.GetBatchStates(this.BatchId);
			}
			DateTime? dateTime = JobHelper.DeserializeNullableDateTime((allEntriesFromHash != null && allEntriesFromHash.ContainsKey("CreatedAt")) ? allEntriesFromHash["CreatedAt"] : null);
			base.Layout = new LayoutPage(base.Html.BatchTitle(allEntriesFromHash));
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.BatchSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        ");
			this.Write(base.Html.BatchHeader(this.BatchId));
			base.WriteLiteral("\r\n\r\n");
			List<Tuple<string, BatchContinuationOptions>> list = new List<Tuple<string, BatchContinuationOptions>>();
			using (IStorageConnection connection2 = base.Storage.GetConnection())
			{
				HashSet<string> allItemsFromSet = connection2.GetAllItemsFromSet(string.Format("batch:{0}:continuations:succeeded", this.BatchId));
				HashSet<string> allItemsFromSet2 = connection2.GetAllItemsFromSet(string.Format("batch:{0}:continuations:finished", this.BatchId));
				list.AddRange(allItemsFromSet.Select<string, Tuple<string, BatchContinuationOptions>>((string x) => new Tuple<string, BatchContinuationOptions>(x, BatchContinuationOptions.OnlyOnSucceededState)));
				list.AddRange(allItemsFromSet2.Select<string, Tuple<string, BatchContinuationOptions>>((string x) => new Tuple<string, BatchContinuationOptions>(x, BatchContinuationOptions.OnAnyFinishedState)));
			}
			if (list.Count > 0)
			{
				base.WriteLiteral("            <h3>Continuations</h3>\r\n");
				base.WriteLiteral("            <table class=\"table\">\n                <thead>\n                <tr>\n                    <th class=\"min-width\">Id</th>\n                    <th class=\"min-width\">Condition</th>\n                    <th class=\"min-width\">State</th>\n                    <th>Description</th>\n                    <th class=\"align-right\">Created</th>\n                </tr>\n                </thead>\n                <tbody>\n");
				foreach (Tuple<string, BatchContinuationOptions> tuple in list)
				{
					string item = tuple.Item1;
					BatchContinuationOptions item2 = tuple.Item2;
					DateTime? dateTime2 = null;
					Dictionary<string, string> allEntriesFromHash2;
					IBatchState batchState;
					using (IStorageConnection connection3 = base.Storage.GetConnection())
					{
						allEntriesFromHash2 = connection3.GetAllEntriesFromHash(string.Format("batch:{0}", item));
						batchState = connection3.GetBatchState(item);
						if (allEntriesFromHash2 != null)
						{
							dateTime2 = JobHelper.DeserializeNullableDateTime((allEntriesFromHash != null && allEntriesFromHash2.ContainsKey("CreatedAt")) ? allEntriesFromHash["CreatedAt"] : null);
						}
					}
					base.WriteLiteral("                    <tr>\r\n");
					if (allEntriesFromHash2 == null)
					{
						base.WriteLiteral("                            <td colspan=\"5\"><em>Batch \"");
						this.Write(item);
						base.WriteLiteral("\" has already expired.</em></td>\r\n");
					}
					else
					{
						base.WriteLiteral("                            <td class=\"min-width\">\r\n                                <a href=\"");
						this.Write(base.Url.BatchDetails(item));
						base.WriteLiteral("\">");
						this.Write(base.Html.BatchId(item, true));
						base.WriteLiteral("</a>\r\n                            </td>\r\n");
						base.WriteLiteral("                            <td class=\"min-width\">\r\n                                <code>");
						this.Write(item2.ToString("G"));
						base.WriteLiteral("</code>\r\n                            </td>\r\n");
						base.WriteLiteral("                            <td class=\"min-width\">\r\n                                <span class=\"label label-default\" style=\"");
						this.Write(BatchStateRenderers.ForegroundStateColors.ContainsKey(batchState.Name) ? string.Format("background-color: {0};", BatchStateRenderers.ForegroundStateColors[batchState.Name]) : null);
						base.WriteLiteral("\">\r\n                                        ");
						this.Write(batchState.Name);
						base.WriteLiteral("\r\n                                    </span>\r\n                            </td>\r\n");
						base.WriteLiteral("                            <td>\r\n");
						if (allEntriesFromHash2.ContainsKey("Description") && !string.IsNullOrWhiteSpace(allEntriesFromHash2["Description"]))
						{
							base.WriteLiteral("                                    ");
							base.WriteLiteral(" ");
							this.Write(allEntriesFromHash2["Description"]);
							base.WriteLiteral("\r\n");
						}
						else
						{
							base.WriteLiteral("                                    <em>No description</em>\r\n");
						}
						base.WriteLiteral("                            </td>\r\n");
						base.WriteLiteral("                            <td class=\"align-right\">\r\n");
						if (dateTime2 != null)
						{
							this.Write(base.Html.RelativeTime(dateTime2.Value));
						}
						else
						{
							base.WriteLiteral("                                    <em>N/A</em>\r\n");
						}
						base.WriteLiteral("                            </td>\r\n");
					}
					base.WriteLiteral("                    </tr>\r\n");
				}
				base.WriteLiteral("                </tbody>\r\n            </table>\r\n");
			}
			base.WriteLiteral("\r\n    <h3>\r\n");
			if (batchStates.Count > 0 && !batchStates[0].IsFinal)
			{
				base.WriteLiteral("            <span class=\"pull-right\">\r\n                <button class=\"btn btn-sm btn-death\" data-ajax=\"");
				this.Write(base.Url.To("/batches/actions/cancel/" + this.BatchId));
				base.WriteLiteral("\" data-confirm=\"Are you sure you want to CANCEL a batch?\" data-loading-text=\"Canceling...\">Cancel</button>\r\n            </span>\r\n");
			}
			base.WriteLiteral("\r\n        States\r\n    </h3>\r\n        \r\n");
			if (typeof(BackgroundJob).GetTypeInfo().Assembly.GetName().Version >= Version.Parse("1.6.0"))
			{
				int num = 0;
				batchStates.Add(new BatchCreatedState
				{
					CreatedAt = (dateTime ?? default(DateTime))
				});
				using (List<IBatchState>.Enumerator enumerator2 = batchStates.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						IBatchState batchState2 = enumerator2.Current;
						string foregroundStateColor = BatchStateRenderers.GetForegroundStateColor(batchState2.Name);
						string backgroundStateColor = BatchStateRenderers.GetBackgroundStateColor(batchState2.Name);
						base.WriteLiteral("                <div class=\"state-card\" style=\"");
						this.Write((num == 0) ? string.Format("border-color: {0}", foregroundStateColor) : null);
						base.WriteLiteral("\">\r\n                    <h4 class=\"state-card-title\" style=\"");
						this.Write((num == 0) ? string.Format("color: {0}", foregroundStateColor) : null);
						base.WriteLiteral("\">\r\n                        <small class=\"pull-right text-muted\">\r\n");
						if (num == batchStates.Count - 1)
						{
							this.Write(base.Html.RelativeTime(batchState2.CreatedAt));
						}
						else
						{
							string text = base.Html.ToHumanDuration(new TimeSpan?(batchState2.CreatedAt - batchStates[num + 1].CreatedAt), true);
							if (num == 0)
							{
								base.WriteLiteral("                                    ");
								base.WriteLiteral(" ");
								this.Write(base.Html.RelativeTime(batchState2.CreatedAt));
								base.WriteLiteral(" (");
								this.Write(text);
								base.WriteLiteral(")\r\n");
							}
							else
							{
								base.WriteLiteral("                                    <span data-moment-title=\"");
								this.Write(JobHelper.ToTimestamp(batchState2.CreatedAt));
								base.WriteLiteral("\">");
								this.Write(text);
								base.WriteLiteral("</span>\r\n");
							}
						}
						base.WriteLiteral("                        </small>\r\n\r\n                        ");
						this.Write(batchState2.Name);
						base.WriteLiteral("\r\n                    </h4>\r\n                    \r\n");
						if (!string.IsNullOrWhiteSpace(batchState2.Reason))
						{
							base.WriteLiteral("                        <p class=\"state-card-text text-muted\">");
							this.Write(batchState2.Reason);
							base.WriteLiteral("</p>\r\n");
						}
						base.WriteLiteral("                    \r\n");
						NonEscapedString nonEscapedString = BatchStateRenderers.Render(this, batchState2);
						base.WriteLiteral("                    \r\n");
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
					goto IL_0998;
				}
			}
			if (batchStates.Count > 0)
			{
				int num2 = 0;
				DateTime[] array = batchStates.Select<IBatchState, DateTime>((IBatchState x) => x.CreatedAt).ToArray<DateTime>();
				int num3 = 1;
				foreach (IBatchState batchState3 in batchStates)
				{
					string text2 = (BatchStateRenderers.BackgroundStateColors.ContainsKey(batchState3.Name) ? BatchStateRenderers.BackgroundStateColors[batchState3.Name] : null);
					if (num2 == 0)
					{
						text2 = (BatchStateRenderers.ForegroundStateColors.ContainsKey(batchState3.Name) ? BatchStateRenderers.ForegroundStateColors[batchState3.Name] : null);
					}
					base.WriteLiteral("                     <div class=\"job-history ");
					this.Write((num2 == 0) ? "job-history-current" : null);
					base.WriteLiteral("\">\r\n                         <div class=\"job-history-heading\" style=\"");
					this.Write((text2 != null) ? string.Format("background-color: {0};", text2) : null);
					base.WriteLiteral("\">\r\n                             <span class=\"pull-right\" data-moment-title=\"");
					this.Write(JobHelper.ToTimestamp(batchState3.CreatedAt));
					base.WriteLiteral("\">\r\n                                 ");
					this.Write(base.Html.ToHumanDuration(batchState3.CreatedAt - ((num3 < array.Length) ? new DateTime?(array[num3]) : dateTime), true));
					base.WriteLiteral("\r\n");
					num3++;
					base.WriteLiteral("                             </span>\r\n                             <h4 class=\"job-history-title\">\r\n                                 ");
					this.Write(batchState3.Name);
					base.WriteLiteral("\r\n\r\n");
					if (!string.IsNullOrWhiteSpace(batchState3.Reason))
					{
						base.WriteLiteral("                                     <small>");
						this.Write(batchState3.Reason);
						base.WriteLiteral("</small>\r\n");
					}
					base.WriteLiteral("                             </h4>\r\n                         </div>\r\n");
					if (BatchStateRenderers.Exists(batchState3.Name))
					{
						NonEscapedString nonEscapedString2 = BatchStateRenderers.Render(this, batchState3);
						if (nonEscapedString2 != null)
						{
							base.WriteLiteral("                                 <div class=\"job-history-body\">\r\n                                     ");
							this.Write(nonEscapedString2);
							base.WriteLiteral("\r\n                                 </div>\r\n");
						}
					}
					base.WriteLiteral("                     </div>\r\n");
					num2++;
				}
			}
			IL_0998:
			base.WriteLiteral("    </div>\r\n</div>\r\n\r\n");
		}
	}
}
