using System;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000055 RID: 85
	public class StatisticsDto
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00007A44 File Offset: 0x00005C44
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00007A4C File Offset: 0x00005C4C
		public long Servers { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00007A58 File Offset: 0x00005C58
		// (set) Token: 0x060002EA RID: 746 RVA: 0x00007A60 File Offset: 0x00005C60
		public long Recurring { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00007A6C File Offset: 0x00005C6C
		// (set) Token: 0x060002EC RID: 748 RVA: 0x00007A74 File Offset: 0x00005C74
		public long Enqueued { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00007A80 File Offset: 0x00005C80
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00007A88 File Offset: 0x00005C88
		public long Queues { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00007A94 File Offset: 0x00005C94
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00007A9C File Offset: 0x00005C9C
		public long Scheduled { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00007AA8 File Offset: 0x00005CA8
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00007AB0 File Offset: 0x00005CB0
		public long Processing { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00007ABC File Offset: 0x00005CBC
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00007AC4 File Offset: 0x00005CC4
		public long Succeeded { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00007AD0 File Offset: 0x00005CD0
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x00007AD8 File Offset: 0x00005CD8
		public long Failed { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00007AE4 File Offset: 0x00005CE4
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00007AEC File Offset: 0x00005CEC
		public long Deleted { get; set; }
	}
}
