using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x0200004B RID: 75
	public class FetchedJobDto
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600028D RID: 653 RVA: 0x000076B0 File Offset: 0x000058B0
		// (set) Token: 0x0600028E RID: 654 RVA: 0x000076B8 File Offset: 0x000058B8
		public Job Job { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600028F RID: 655 RVA: 0x000076C4 File Offset: 0x000058C4
		// (set) Token: 0x06000290 RID: 656 RVA: 0x000076CC File Offset: 0x000058CC
		public string State { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000076D8 File Offset: 0x000058D8
		// (set) Token: 0x06000292 RID: 658 RVA: 0x000076E0 File Offset: 0x000058E0
		public DateTime? FetchedAt { get; set; }
	}
}
