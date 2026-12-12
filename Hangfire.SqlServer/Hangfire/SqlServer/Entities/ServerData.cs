using System;

namespace Hangfire.SqlServer.Entities
{
	// Token: 0x02000038 RID: 56
	internal class ServerData
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00009910 File Offset: 0x00007B10
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00009918 File Offset: 0x00007B18
		public int WorkerCount { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00009924 File Offset: 0x00007B24
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000992C File Offset: 0x00007B2C
		public string[] Queues { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00009938 File Offset: 0x00007B38
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00009940 File Offset: 0x00007B40
		public DateTime? StartedAt { get; set; }
	}
}
