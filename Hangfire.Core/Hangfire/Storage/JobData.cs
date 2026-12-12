using System;
using Hangfire.Common;

namespace Hangfire.Storage
{
	// Token: 0x02000045 RID: 69
	public class JobData
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000256 RID: 598 RVA: 0x000071BC File Offset: 0x000053BC
		// (set) Token: 0x06000257 RID: 599 RVA: 0x000071C4 File Offset: 0x000053C4
		public string State { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000258 RID: 600 RVA: 0x000071D0 File Offset: 0x000053D0
		// (set) Token: 0x06000259 RID: 601 RVA: 0x000071D8 File Offset: 0x000053D8
		public Job Job { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600025A RID: 602 RVA: 0x000071E4 File Offset: 0x000053E4
		// (set) Token: 0x0600025B RID: 603 RVA: 0x000071EC File Offset: 0x000053EC
		public DateTime CreatedAt { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600025C RID: 604 RVA: 0x000071F8 File Offset: 0x000053F8
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00007200 File Offset: 0x00005400
		public JobLoadException LoadException { get; set; }

		// Token: 0x0600025E RID: 606 RVA: 0x0000720C File Offset: 0x0000540C
		public void EnsureLoaded()
		{
			if (this.LoadException != null)
			{
				throw this.LoadException;
			}
		}
	}
}
