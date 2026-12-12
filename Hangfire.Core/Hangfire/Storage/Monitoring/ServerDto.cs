using System;
using System.Collections.Generic;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000053 RID: 83
	public class ServerDto
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00007980 File Offset: 0x00005B80
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00007988 File Offset: 0x00005B88
		public string Name { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00007994 File Offset: 0x00005B94
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000799C File Offset: 0x00005B9C
		public int WorkersCount { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x000079A8 File Offset: 0x00005BA8
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x000079B0 File Offset: 0x00005BB0
		public DateTime StartedAt { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x000079BC File Offset: 0x00005BBC
		// (set) Token: 0x060002DA RID: 730 RVA: 0x000079C4 File Offset: 0x00005BC4
		public IList<string> Queues { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002DB RID: 731 RVA: 0x000079D0 File Offset: 0x00005BD0
		// (set) Token: 0x060002DC RID: 732 RVA: 0x000079D8 File Offset: 0x00005BD8
		public DateTime? Heartbeat { get; set; }
	}
}
