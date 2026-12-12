using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x0200004D RID: 77
	public class FailedJobDto
	{
		// Token: 0x0600029D RID: 669 RVA: 0x00007754 File Offset: 0x00005954
		public FailedJobDto()
		{
			this.InFailedState = true;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00007764 File Offset: 0x00005964
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000776C File Offset: 0x0000596C
		public Job Job { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00007778 File Offset: 0x00005978
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00007780 File Offset: 0x00005980
		public string Reason { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000778C File Offset: 0x0000598C
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00007794 File Offset: 0x00005994
		public DateTime? FailedAt { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000077A0 File Offset: 0x000059A0
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x000077A8 File Offset: 0x000059A8
		public string ExceptionType { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x000077B4 File Offset: 0x000059B4
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x000077BC File Offset: 0x000059BC
		public string ExceptionMessage { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x000077C8 File Offset: 0x000059C8
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x000077D0 File Offset: 0x000059D0
		public string ExceptionDetails { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002AA RID: 682 RVA: 0x000077DC File Offset: 0x000059DC
		// (set) Token: 0x060002AB RID: 683 RVA: 0x000077E4 File Offset: 0x000059E4
		public bool InFailedState { get; set; }
	}
}
