using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x0200004C RID: 76
	public class EnqueuedJobDto
	{
		// Token: 0x06000294 RID: 660 RVA: 0x000076F4 File Offset: 0x000058F4
		public EnqueuedJobDto()
		{
			this.InEnqueuedState = true;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00007704 File Offset: 0x00005904
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000770C File Offset: 0x0000590C
		public Job Job { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00007718 File Offset: 0x00005918
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00007720 File Offset: 0x00005920
		public string State { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000772C File Offset: 0x0000592C
		// (set) Token: 0x0600029A RID: 666 RVA: 0x00007734 File Offset: 0x00005934
		public DateTime? EnqueuedAt { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00007740 File Offset: 0x00005940
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00007748 File Offset: 0x00005948
		public bool InEnqueuedState { get; set; }
	}
}
