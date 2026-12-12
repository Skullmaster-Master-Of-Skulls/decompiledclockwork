using System;

namespace Hangfire.SqlServer.Entities
{
	// Token: 0x02000035 RID: 53
	internal class SqlJob
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000097A4 File Offset: 0x000079A4
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x000097AC File Offset: 0x000079AC
		public long Id { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000097B8 File Offset: 0x000079B8
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x000097C0 File Offset: 0x000079C0
		public string InvocationData { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000097CC File Offset: 0x000079CC
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x000097D4 File Offset: 0x000079D4
		public string Arguments { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x000097E0 File Offset: 0x000079E0
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x000097E8 File Offset: 0x000079E8
		public DateTime CreatedAt { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000097F4 File Offset: 0x000079F4
		// (set) Token: 0x060001BA RID: 442 RVA: 0x000097FC File Offset: 0x000079FC
		public DateTime? ExpireAt { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00009808 File Offset: 0x00007A08
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00009810 File Offset: 0x00007A10
		public DateTime? FetchedAt { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000981C File Offset: 0x00007A1C
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00009824 File Offset: 0x00007A24
		public string StateName { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00009830 File Offset: 0x00007A30
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00009838 File Offset: 0x00007A38
		public string StateReason { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00009844 File Offset: 0x00007A44
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000984C File Offset: 0x00007A4C
		public string StateData { get; set; }
	}
}
