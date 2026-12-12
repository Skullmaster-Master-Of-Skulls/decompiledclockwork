using System;
using Hangfire.Common;

namespace Hangfire.Storage
{
	// Token: 0x02000046 RID: 70
	public class RecurringJobDto
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00007228 File Offset: 0x00005428
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00007230 File Offset: 0x00005430
		public string Id { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000723C File Offset: 0x0000543C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00007244 File Offset: 0x00005444
		public string Cron { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00007250 File Offset: 0x00005450
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00007258 File Offset: 0x00005458
		public string Queue { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00007264 File Offset: 0x00005464
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000726C File Offset: 0x0000546C
		public Job Job { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00007278 File Offset: 0x00005478
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00007280 File Offset: 0x00005480
		public JobLoadException LoadException { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000728C File Offset: 0x0000548C
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00007294 File Offset: 0x00005494
		public DateTime? NextExecution { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600026C RID: 620 RVA: 0x000072A0 File Offset: 0x000054A0
		// (set) Token: 0x0600026D RID: 621 RVA: 0x000072A8 File Offset: 0x000054A8
		public string LastJobId { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600026E RID: 622 RVA: 0x000072B4 File Offset: 0x000054B4
		// (set) Token: 0x0600026F RID: 623 RVA: 0x000072BC File Offset: 0x000054BC
		public string LastJobState { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000270 RID: 624 RVA: 0x000072C8 File Offset: 0x000054C8
		// (set) Token: 0x06000271 RID: 625 RVA: 0x000072D0 File Offset: 0x000054D0
		public DateTime? LastExecution { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000272 RID: 626 RVA: 0x000072DC File Offset: 0x000054DC
		// (set) Token: 0x06000273 RID: 627 RVA: 0x000072E4 File Offset: 0x000054E4
		public DateTime? CreatedAt { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000274 RID: 628 RVA: 0x000072F0 File Offset: 0x000054F0
		// (set) Token: 0x06000275 RID: 629 RVA: 0x000072F8 File Offset: 0x000054F8
		public bool Removed { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00007304 File Offset: 0x00005504
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000730C File Offset: 0x0000550C
		public string TimeZoneId { get; set; }
	}
}
