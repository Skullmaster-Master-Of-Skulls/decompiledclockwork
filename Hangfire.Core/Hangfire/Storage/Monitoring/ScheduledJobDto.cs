using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000052 RID: 82
	public class ScheduledJobDto
	{
		// Token: 0x060002CA RID: 714 RVA: 0x00007920 File Offset: 0x00005B20
		public ScheduledJobDto()
		{
			this.InScheduledState = true;
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00007930 File Offset: 0x00005B30
		// (set) Token: 0x060002CC RID: 716 RVA: 0x00007938 File Offset: 0x00005B38
		public Job Job { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00007944 File Offset: 0x00005B44
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000794C File Offset: 0x00005B4C
		public DateTime EnqueueAt { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00007958 File Offset: 0x00005B58
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00007960 File Offset: 0x00005B60
		public DateTime? ScheduledAt { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000796C File Offset: 0x00005B6C
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x00007974 File Offset: 0x00005B74
		public bool InScheduledState { get; set; }
	}
}
