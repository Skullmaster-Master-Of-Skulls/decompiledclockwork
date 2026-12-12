using System;
using System.Collections.Generic;
using Hangfire.Annotations;

namespace Hangfire.Storage
{
	// Token: 0x02000047 RID: 71
	public class StateData
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00007320 File Offset: 0x00005520
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00007328 File Offset: 0x00005528
		[NotNull]
		public string Name { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00007334 File Offset: 0x00005534
		// (set) Token: 0x0600027C RID: 636 RVA: 0x0000733C File Offset: 0x0000553C
		[CanBeNull]
		public string Reason { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00007348 File Offset: 0x00005548
		// (set) Token: 0x0600027E RID: 638 RVA: 0x00007350 File Offset: 0x00005550
		[NotNull]
		public IDictionary<string, string> Data { get; set; }
	}
}
