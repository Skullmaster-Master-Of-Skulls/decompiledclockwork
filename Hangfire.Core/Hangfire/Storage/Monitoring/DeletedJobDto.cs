using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x0200004A RID: 74
	public class DeletedJobDto
	{
		// Token: 0x06000286 RID: 646 RVA: 0x00007664 File Offset: 0x00005864
		public DeletedJobDto()
		{
			this.InDeletedState = true;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00007674 File Offset: 0x00005874
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000767C File Offset: 0x0000587C
		public Job Job { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00007688 File Offset: 0x00005888
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00007690 File Offset: 0x00005890
		public DateTime? DeletedAt { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000769C File Offset: 0x0000589C
		// (set) Token: 0x0600028C RID: 652 RVA: 0x000076A4 File Offset: 0x000058A4
		public bool InDeletedState { get; set; }
	}
}
