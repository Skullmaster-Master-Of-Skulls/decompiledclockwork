using System;

namespace System.Diagnostics
{
	// Token: 0x02000503 RID: 1283
	internal class ProcessData
	{
		// Token: 0x060030CF RID: 12495 RVA: 0x000DD9CB File Offset: 0x000DBBCB
		public ProcessData(int pid, long startTime)
		{
			this.ProcessId = pid;
			this.StartupTime = startTime;
		}

		// Token: 0x040028B8 RID: 10424
		public int ProcessId;

		// Token: 0x040028B9 RID: 10425
		public long StartupTime;
	}
}
