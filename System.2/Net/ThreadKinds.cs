using System;

namespace System.Net
{
	// Token: 0x020001C2 RID: 450
	[Flags]
	internal enum ThreadKinds
	{
		// Token: 0x04001453 RID: 5203
		Unknown = 0,
		// Token: 0x04001454 RID: 5204
		User = 1,
		// Token: 0x04001455 RID: 5205
		System = 2,
		// Token: 0x04001456 RID: 5206
		Sync = 4,
		// Token: 0x04001457 RID: 5207
		Async = 8,
		// Token: 0x04001458 RID: 5208
		Timer = 16,
		// Token: 0x04001459 RID: 5209
		CompletionPort = 32,
		// Token: 0x0400145A RID: 5210
		Worker = 64,
		// Token: 0x0400145B RID: 5211
		Finalization = 128,
		// Token: 0x0400145C RID: 5212
		Other = 256,
		// Token: 0x0400145D RID: 5213
		OwnerMask = 3,
		// Token: 0x0400145E RID: 5214
		SyncMask = 12,
		// Token: 0x0400145F RID: 5215
		SourceMask = 496,
		// Token: 0x04001460 RID: 5216
		SafeSources = 352,
		// Token: 0x04001461 RID: 5217
		ThreadPool = 96
	}
}
