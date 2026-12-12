using System;

namespace Hangfire.SqlServer.Entities
{
	// Token: 0x02000036 RID: 54
	internal class SqlState
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00009860 File Offset: 0x00007A60
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00009868 File Offset: 0x00007A68
		public long JobId { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00009874 File Offset: 0x00007A74
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000987C File Offset: 0x00007A7C
		public string Name { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00009888 File Offset: 0x00007A88
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00009890 File Offset: 0x00007A90
		public string Reason { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000989C File Offset: 0x00007A9C
		// (set) Token: 0x060001CB RID: 459 RVA: 0x000098A4 File Offset: 0x00007AA4
		public DateTime CreatedAt { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001CC RID: 460 RVA: 0x000098B0 File Offset: 0x00007AB0
		// (set) Token: 0x060001CD RID: 461 RVA: 0x000098B8 File Offset: 0x00007AB8
		public string Data { get; set; }
	}
}
