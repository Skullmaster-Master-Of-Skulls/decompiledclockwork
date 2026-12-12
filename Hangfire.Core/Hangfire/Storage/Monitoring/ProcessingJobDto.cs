using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000050 RID: 80
	public class ProcessingJobDto
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x00007868 File Offset: 0x00005A68
		public ProcessingJobDto()
		{
			this.InProcessingState = true;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00007878 File Offset: 0x00005A78
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00007880 File Offset: 0x00005A80
		public Job Job { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000788C File Offset: 0x00005A8C
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00007894 File Offset: 0x00005A94
		public bool InProcessingState { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002BD RID: 701 RVA: 0x000078A0 File Offset: 0x00005AA0
		// (set) Token: 0x060002BE RID: 702 RVA: 0x000078A8 File Offset: 0x00005AA8
		public string ServerId { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002BF RID: 703 RVA: 0x000078B4 File Offset: 0x00005AB4
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x000078BC File Offset: 0x00005ABC
		public DateTime? StartedAt { get; set; }
	}
}
