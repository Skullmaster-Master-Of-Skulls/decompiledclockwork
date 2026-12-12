using System;
using Hangfire.Common;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x02000056 RID: 86
	public class SucceededJobDto
	{
		// Token: 0x060002FA RID: 762 RVA: 0x00007B00 File Offset: 0x00005D00
		public SucceededJobDto()
		{
			this.InSucceededState = true;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00007B10 File Offset: 0x00005D10
		// (set) Token: 0x060002FC RID: 764 RVA: 0x00007B18 File Offset: 0x00005D18
		public Job Job { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00007B24 File Offset: 0x00005D24
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00007B2C File Offset: 0x00005D2C
		public object Result { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00007B38 File Offset: 0x00005D38
		// (set) Token: 0x06000300 RID: 768 RVA: 0x00007B40 File Offset: 0x00005D40
		public long? TotalDuration { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00007B4C File Offset: 0x00005D4C
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00007B54 File Offset: 0x00005D54
		public DateTime? SucceededAt { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00007B60 File Offset: 0x00005D60
		// (set) Token: 0x06000304 RID: 772 RVA: 0x00007B68 File Offset: 0x00005D68
		public bool InSucceededState { get; set; }
	}
}
