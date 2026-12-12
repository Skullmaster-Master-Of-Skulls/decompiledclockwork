using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200003D RID: 61
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class _BatchHeader : RazorPage
	{
		// Token: 0x06000167 RID: 359 RVA: 0x0000A5EF File Offset: 0x000087EF
		public _BatchHeader(string batchId)
		{
			this.BatchId = batchId;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000A5FE File Offset: 0x000087FE
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0000A606 File Offset: 0x00008806
		public string BatchId { get; private set; }

		// Token: 0x0600016A RID: 362 RVA: 0x0000A610 File Offset: 0x00008810
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.WriteLiteral("\r\n");
			IBatchState batchState = null;
			long num;
			long num2;
			long num3;
			long num4;
			long num5;
			long num6;
			Dictionary<string, string> allEntriesFromHash;
			TimeSpan hashTtl;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				num = jobStorageConnection.GetSetCount(string.Format("batch:{0}:created", this.BatchId)) + jobStorageConnection.GetSetCount(string.Format("batch:{0}:created:batches", this.BatchId));
				num2 = jobStorageConnection.GetSetCount(string.Format("batch:{0}:pending", this.BatchId)) + jobStorageConnection.GetSetCount(string.Format("batch:{0}:pending:batches", this.BatchId));
				num3 = jobStorageConnection.GetSetCount(string.Format("batch:{0}:processing", this.BatchId)) + jobStorageConnection.GetSetCount(string.Format("batch:{0}:processing:batches", this.BatchId));
				num4 = jobStorageConnection.GetSetCount(string.Format("batch:{0}:succeeded", this.BatchId)) + jobStorageConnection.GetSetCount(string.Format("batch:{0}:succeeded:batches", this.BatchId));
				num5 = jobStorageConnection.GetSetCount(string.Format("batch:{0}:finished", this.BatchId)) + jobStorageConnection.GetSetCount(string.Format("batch:{0}:finished:batches", this.BatchId));
				num6 = num + num2 + num3 + num5 + num4;
				allEntriesFromHash = jobStorageConnection.GetAllEntriesFromHash(string.Format("batch:{0}", this.BatchId));
				hashTtl = jobStorageConnection.GetHashTtl(string.Format("batch:{0}", this.BatchId));
				if (allEntriesFromHash != null && allEntriesFromHash.ContainsKey("ParentId"))
				{
					batchState = jobStorageConnection.GetBatchState(allEntriesFromHash["ParentId"]);
				}
			}
			DateTime? dateTime = JobHelper.DeserializeNullableDateTime((allEntriesFromHash != null && allEntriesFromHash.ContainsKey("CreatedAt")) ? allEntriesFromHash["CreatedAt"] : null);
			base.WriteLiteral("\n<style>\n    .table-vertical thead > tr > th,\n    .table-vertical thead > tr > td,\n    .table-vertical tbody > tr > th,\n    .table-vertical tbody > tr > td,\n    .table-vertical tfoot > tr > th,\n    .table-vertical tfoot > tr > td {\n        border: none;\n    }\n\n    .table-vertical tbody > tr > th {\n        border-right: solid 1px #ddd;\n    }\n\n    .job-history-body .table {\n        margin-bottom: 0;\n    }\n\n    .job-history-body .table th {\n        padding-left: 0;\n        padding-right: 10px;\n        font-weight: normal;\n    }\n</style>\n\n<h1 class=\"page-header\">");
			this.Write(base.Html.BatchTitle(allEntriesFromHash));
			base.WriteLiteral(" <small>");
			this.Write(base.Html.BatchSubtitle(allEntriesFromHash));
			base.WriteLiteral("</small></h1>\r\n\r\n");
			if (hashTtl > TimeSpan.Zero)
			{
				DateTime dateTime2 = DateTime.UtcNow.Add(hashTtl);
				base.WriteLiteral("    <div class=\"alert alert-info\">\r\n        <strong>The batch is finished</strong>.\r\n        It will be removed automatically <em><abbr data-moment=\"");
				this.Write(JobHelper.ToTimestamp(dateTime2));
				base.WriteLiteral("\">");
				this.Write(dateTime2);
				base.WriteLiteral("</abbr></em>.\r\n    </div>\r\n");
			}
			base.WriteLiteral("\r\n<table class=\"table table-vertical\">\r\n    <colgroup>\r\n        <col style=\"width: 20%;\">\r\n        <col>\r\n    </colgroup>\r\n    <tr>\r\n        <th>Id</th>\r\n        <td>");
			this.Write(this.BatchId);
			base.WriteLiteral("</td>\r\n    </tr>\r\n");
			if (allEntriesFromHash != null)
			{
				if (allEntriesFromHash.ContainsKey("Description") && !string.IsNullOrWhiteSpace(allEntriesFromHash["Description"]))
				{
					base.WriteLiteral("            <tr>\r\n                <th>Description</th>\r\n                <td>\r\n                    ");
					this.Write(allEntriesFromHash["Description"]);
					base.WriteLiteral("\r\n                </td>\r\n            </tr>\r\n");
				}
				if (allEntriesFromHash.ContainsKey("ParentId"))
				{
					base.WriteLiteral("            <tr>\r\n                <th>Parent</th>\r\n                <td>\r\n");
					if (batchState != null)
					{
						base.WriteLiteral("                        <span class=\"label label-default label-hover\" style=\"");
						this.Write(string.Format("background-color: {0};", BatchStateRenderers.GetForegroundStateColor(batchState.Name)));
						base.WriteLiteral("\">\r\n                            ");
						this.Write(batchState.Name);
						base.WriteLiteral("\r\n                        </span>\r\n");
					}
					base.WriteLiteral("                    &nbsp;\r\n                    ");
					this.Write(base.Html.BatchIdLink(allEntriesFromHash["ParentId"], false));
					base.WriteLiteral("\r\n                </td>\r\n            </tr>\r\n");
				}
				base.WriteLiteral("        <tr>\r\n            <th>Progress</th>\r\n            <td>\r\n                <div class=\"progress ");
				this.Write((num2 > 0L || num3 > 0L) ? "progress-striped active" : null);
				base.WriteLiteral("\" style=\"margin-bottom: 0;\">\r\n");
				string text = ((double)num4 / (double)num6 * 100.0).ToString(CultureInfo.InvariantCulture);
				string text2 = ((double)num5 / (double)num6 * 100.0).ToString(CultureInfo.InvariantCulture);
				string text3 = ((double)num3 / (double)num6 * 100.0).ToString(CultureInfo.InvariantCulture);
				base.WriteLiteral("                    <div title=\"");
				this.Write(num4);
				base.WriteLiteral(" item(s) succeeded\" class=\"progress-bar progress-bar-success\" role=\"progressbar\" aria-valuenow=\"");
				this.Write(text);
				base.WriteLiteral("\" aria-valuemin=\"0\" aria-valuemax=\"100\" style=\"width: ");
				this.Write(text);
				base.WriteLiteral("%;\">\r\n                        <span class=\"sr-only\">");
				this.Write(text);
				base.WriteLiteral("% Succeeded</span>\r\n                    </div>\r\n                    <div title=\"");
				this.Write(num5);
				base.WriteLiteral(" item(s) finished\" class=\"progress-bar progress-bar-default\" role=\"progressbar\" aria-valuenow=\"");
				this.Write(text2);
				base.WriteLiteral("\" aria-valuemin=\"0\" aria-valuemax=\"100\" style=\"width: ");
				this.Write(text2);
				base.WriteLiteral("%; background-color: #999;\">\r\n                        <span class=\"sr-only\">");
				this.Write(text2);
				base.WriteLiteral("% Finished</span>\r\n                    </div>\r\n                    <div title=\"");
				this.Write(num3);
				base.WriteLiteral(" item(s) processing\" class=\"progress-bar progress-bar-warning progress-bar-striped\" role=\"progressbar\" aria-valuenow=\"");
				this.Write(text3);
				base.WriteLiteral("\" aria-valuemin=\"0\" aria-valuemax=\"100\" style=\"width: ");
				this.Write(text3);
				base.WriteLiteral("%;\">\r\n                        <span class=\"sr-only\">");
				this.Write(text3);
				base.WriteLiteral("% Processing</span>\r\n                    </div>\r\n                </div>\r\n            </td>\r\n        </tr>\r\n");
				if (dateTime != null && typeof(BackgroundJob).GetTypeInfo().Assembly.GetName().Version < Version.Parse("1.6.0"))
				{
					base.WriteLiteral("            <tr>\r\n                <th>Created</th>\r\n                <td>\r\n                    ");
					this.Write(base.Html.RelativeTime(dateTime.Value));
					base.WriteLiteral("\r\n                </td>\r\n            </tr>\r\n");
				}
			}
			base.WriteLiteral("</table>\r\n\r\n<ul class=\"nav nav-tabs nav-justified\" style=\"margin-bottom: 20px;\">\r\n    <li role=\"presentation\" class=\"");
			this.Write(Regex.IsMatch(base.RequestPath, "/batches/[^/]+$") ? "active" : null);
			base.WriteLiteral("\">\r\n        <a href=\"");
			this.Write(base.Url.To(string.Format("/batches/{0}", this.BatchId)));
			base.WriteLiteral("\">Details</a>\r\n    </li>\r\n    <li role=\"presentation\" class=\"");
			this.Write(Regex.IsMatch(base.RequestPath, "/batches/.+/created") ? "active" : null);
			base.WriteLiteral("\">\r\n        <a href=\"");
			this.Write(base.Url.To(string.Format("/batches/{0}/created", this.BatchId)));
			base.WriteLiteral("\">\r\n            Created <span class=\"metric metric-default");
			this.Write((num > 0L) ? " highlighted" : null);
			base.WriteLiteral("\">");
			this.Write(num);
			base.WriteLiteral("</span>\r\n        </a>\r\n    </li>\r\n    <li role=\"presentation\" class=\"");
			this.Write(Regex.IsMatch(base.RequestPath, "/batches/.+/pending") ? "active" : null);
			base.WriteLiteral("\">\r\n        <a href=\"");
			this.Write(base.Url.To(string.Format("/batches/{0}/pending", this.BatchId)));
			base.WriteLiteral("\">\r\n            Pending <span class=\"metric ");
			this.Write((num2 > 0L) ? ("metric-info" + ((num3 == 0L) ? " highlighted" : null)) : "metric-default");
			base.WriteLiteral("\">");
			this.Write(num2);
			base.WriteLiteral("</span>\r\n        </a>\r\n    </li>\r\n    <li role=\"presentation\" class=\"");
			this.Write(Regex.IsMatch(base.RequestPath, "/batches/.+/processing") ? "active" : null);
			base.WriteLiteral("\">\r\n        <a href=\"");
			this.Write(base.Url.To(string.Format("/batches/{0}/processing", this.BatchId)));
			base.WriteLiteral("\">\r\n            Processing <span class=\"metric ");
			this.Write((num3 > 0L) ? "metric-warning highlighted" : "metric-default");
			base.WriteLiteral("\">");
			this.Write(num3);
			base.WriteLiteral("</span>\r\n        </a>\r\n    </li>\r\n    <li role=\"presentation\" class=\"");
			this.Write(Regex.IsMatch(base.RequestPath, "/batches/.+/succeeded") ? "active" : null);
			base.WriteLiteral("\">\r\n        <a href=\"");
			this.Write(base.Url.To(string.Format("/batches/{0}/succeeded", this.BatchId)));
			base.WriteLiteral("\">\r\n            Succeeded <span class=\"metric ");
			this.Write((num4 > 0L && num5 == 0L) ? "metric-success" : "metric-default");
			base.WriteLiteral("\">");
			this.Write(num4);
			base.WriteLiteral("</span>\r\n        </a>\r\n    </li>\r\n    <li role=\"presentation\" class=\"");
			this.Write(Regex.IsMatch(base.RequestPath, "/batches/.+/finished") ? "active" : null);
			base.WriteLiteral("\">\r\n        <a href=\"");
			this.Write(base.Url.To(string.Format("/batches/{0}/finished", this.BatchId)));
			base.WriteLiteral("\">\r\n            Finished <span class=\"metric metric-default\">");
			this.Write(num5);
			base.WriteLiteral("</span>\r\n        </a>\r\n    </li>\r\n</ul>\r\n");
		}
	}
}
