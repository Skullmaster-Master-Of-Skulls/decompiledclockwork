using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Hangfire.Dashboard;
using Hangfire.Dashboard.Pages;
using Hangfire.Storage;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200003B RID: 59
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class SucceededJobsPage : RazorPage
	{
		// Token: 0x06000162 RID: 354 RVA: 0x0000A3FC File Offset: 0x000085FC
		public SucceededJobsPage(string batchId)
		{
			this.BatchId = batchId;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000A40B File Offset: 0x0000860B
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000A413 File Offset: 0x00008613
		public string BatchId { get; private set; }

		// Token: 0x06000165 RID: 357 RVA: 0x0000A41C File Offset: 0x0000861C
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
				num3 = Math.Max(jobStorageConnection.GetSetCount(string.Format("batch:{0}:succeeded", this.BatchId)), jobStorageConnection.GetSetCount(string.Format("batch:{0}:succeeded:batches", this.BatchId)));
				pager = new Pager(num, num2, num3);
				rangeFromSet = jobStorageConnection.GetRangeFromSet(string.Format("batch:{0}:succeeded", this.BatchId), pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
				rangeFromSet2 = jobStorageConnection.GetRangeFromSet(string.Format("batch:{0}:succeeded:batches", this.BatchId), pager.FromRecord, pager.FromRecord + pager.RecordsPerPage - 1);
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
				base.WriteLiteral("            <div class=\"alert alert-warning\">\r\n                No succeeded jobs or nested batches found for this batch.\r\n            </div>\r\n");
			}
			else
			{
				this.Write(base.Html.BatchJobList(pager, rangeFromSet, rangeFromSet2));
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
