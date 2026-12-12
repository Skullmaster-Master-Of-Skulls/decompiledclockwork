using System;

namespace System.Diagnostics
{
	// Token: 0x020004EF RID: 1263
	internal class ThreadInfo
	{
		// Token: 0x04002858 RID: 10328
		public int threadId;

		// Token: 0x04002859 RID: 10329
		public int processId;

		// Token: 0x0400285A RID: 10330
		public int basePriority;

		// Token: 0x0400285B RID: 10331
		public int currentPriority;

		// Token: 0x0400285C RID: 10332
		public IntPtr startAddress;

		// Token: 0x0400285D RID: 10333
		public ThreadState threadState;

		// Token: 0x0400285E RID: 10334
		public ThreadWaitReason threadWaitReason;
	}
}
