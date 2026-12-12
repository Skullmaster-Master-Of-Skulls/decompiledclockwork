using System;
using System.Collections.Generic;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000054 RID: 84
	public class StateHistoryDto
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002DE RID: 734 RVA: 0x000079EC File Offset: 0x00005BEC
		// (set) Token: 0x060002DF RID: 735 RVA: 0x000079F4 File Offset: 0x00005BF4
		public string StateName { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00007A00 File Offset: 0x00005C00
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00007A08 File Offset: 0x00005C08
		public string Reason { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00007A14 File Offset: 0x00005C14
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00007A1C File Offset: 0x00005C1C
		public DateTime CreatedAt { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00007A28 File Offset: 0x00005C28
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00007A30 File Offset: 0x00005C30
		public IDictionary<string, string> Data { get; set; }
	}
}
