using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x02000035 RID: 53
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class FinishedJobsPage : RazorPage
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00009288 File Offset: 0x00007488
		public FinishedJobsPage(string batchId)
		{
			this.BatchId = batchId;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00009297 File Offset: 0x00007497
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000929F File Offset: 0x0000749F
		public string BatchId { get; private set; }

		// Token: 0x0600014D RID: 333 RVA: 0x000092A8 File Offset: 0x000074A8
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			int num;
			int.TryParse(base.Query("from"), out num);
			int num2;
			int.TryParse(base.Query("count"), out num2);
			long num3;
			Pager pager;
			List<string> rangeFromSet;
			List<string> rangeFromSet2;
			Dictionary<string, string> allEntriesFromHash;
			using (IStorageConnection connection = base.Storage.GetConnection())
			{
				JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
				num3 = Math.Max(jobStorageConnection.GetSetCount(string.Format("batch:{0}:finished", this.BatchId)), jobStorageConnection.GetSetCount(string.Format("batch:{0}:finished:batches", this.BatchId)));
				pager = new Pager(num, num2, num3);
				rangeFromSet = jobStorageConnection.GetRangeFromSet(string.Format("batch:{0}:finished", this.BatchId), pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				rangeFromSet2 = jobStorageConnection.GetRangeFromSet(string.Format("batch:{0}:finished:batches", this.BatchId), pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				allEntriesFromHash = jobStorageConnection.GetAllEntriesFromHash(string.Format("batch:{0}", this.BatchId));
			}
			base.Layout = new LayoutPage(base.Html.BatchTitle(allEntriesFromHash));
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-3\">\r\n        ");
			this.Write(base.Html.BatchSidebar());
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"col-md-9\">\r\n        ");
			this.Write(base.Html.BatchHeader(this.BatchId));
			base.WriteLiteral("\r\n\r\n");
			if (num3 == 0L)
			{
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                No finished jobs or nested batches in a non-succeeded state found for this batch.\r\n            </div>\r\n");
			}
			else
			{
				this.Write(base.Html.BatchJobList(pager, rangeFromSet, rangeFromSet2));
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
