using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x02000037 RID: 55
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class PendingJobsPage : RazorPage
	{
		// Token: 0x06000156 RID: 342 RVA: 0x000095A9 File Offset: 0x000077A9
		public PendingJobsPage(string batchId)
		{
			this.BatchId = batchId;
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000095B8 File Offset: 0x000077B8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000095C0 File Offset: 0x000077C0
		public string BatchId { get; private set; }

		// Token: 0x06000159 RID: 345 RVA: 0x000095CC File Offset: 0x000077CC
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
				num3 = Math.Max(jobStorageConnection.GetSetCount(string.Format("batch:{0}:pending", this.BatchId)), jobStorageConnection.GetSetCount(string.Format("batch:{0}:pending:batches", this.BatchId)));
				pager = new Pager(num, num2, num3);
				rangeFromSet = jobStorageConnection.GetRangeFromSet(string.Format("batch:{0}:pending", this.BatchId), pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				rangeFromSet2 = jobStorageConnection.GetRangeFromSet(string.Format("batch:{0}:pending:batches", this.BatchId), pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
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
				base.WriteLiteral("            <div class=\"alert alert-info\">\r\n                No pending jobs or nested batches found for this batch.\r\n            </div>\r\n");
			}
			else
			{
				this.Write(base.Html.BatchJobList(pager, rangeFromSet, rangeFromSet2));
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
