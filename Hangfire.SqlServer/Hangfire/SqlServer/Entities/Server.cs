using System;

namespace Hangfire.SqlServer.Entities
{
	// Token: 0x02000037 RID: 55
	internal class Server
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001CF RID: 463 RVA: 0x000098CC File Offset: 0x00007ACC
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x000098D4 File Offset: 0x00007AD4
		public string Id { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000098E0 File Offset: 0x00007AE0
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x000098E8 File Offset: 0x00007AE8
		public string Data { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000098F4 File Offset: 0x00007AF4
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x000098FC File Offset: 0x00007AFC
		public DateTime LastHeartbeat { get; set; }
	}
}
