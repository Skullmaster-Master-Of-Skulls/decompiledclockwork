using System;

namespace Hangfire.SqlServer
{
	// Token: 0x0200001D RID: 29
	public class EnqueuedAndFetchedCountDto
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004360 File Offset: 0x00002560
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004368 File Offset: 0x00002568
		public int? EnqueuedCount { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004374 File Offset: 0x00002574
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000437C File Offset: 0x0000257C
		public int? FetchedCount { get; set; }
	}
}
