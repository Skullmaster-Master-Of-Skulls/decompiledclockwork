using System;
using System.Collections.Generic;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x0200004E RID: 78
	public class JobDetailsDto
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002AC RID: 684 RVA: 0x000077F0 File Offset: 0x000059F0
		// (set) Token: 0x060002AD RID: 685 RVA: 0x000077F8 File Offset: 0x000059F8
		public Job Job { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00007804 File Offset: 0x00005A04
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000780C File Offset: 0x00005A0C
		public DateTime? CreatedAt { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00007818 File Offset: 0x00005A18
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00007820 File Offset: 0x00005A20
		public IDictionary<string, string> Properties { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000782C File Offset: 0x00005A2C
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x00007834 File Offset: 0x00005A34
		public IList<StateHistoryDto> History { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00007840 File Offset: 0x00005A40
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00007848 File Offset: 0x00005A48
		public DateTime? ExpireAt { get; set; }
	}
}
