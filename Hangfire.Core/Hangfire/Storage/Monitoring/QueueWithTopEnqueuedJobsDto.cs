using System;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000051 RID: 81
	public class QueueWithTopEnqueuedJobsDto
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000078C8 File Offset: 0x00005AC8
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x000078D0 File Offset: 0x00005AD0
		public string Name { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x000078DC File Offset: 0x00005ADC
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x000078E4 File Offset: 0x00005AE4
		public long Length { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x000078F0 File Offset: 0x00005AF0
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x000078F8 File Offset: 0x00005AF8
		public long? Fetched { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00007904 File Offset: 0x00005B04
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000790C File Offset: 0x00005B0C
		public JobList<EnqueuedJobDto> FirstJobs { get; set; }
	}
}
