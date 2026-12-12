using System;

namespace System.Web.Services.Interop
{
	// Token: 0x02000135 RID: 309
	internal enum NotifyFilter
	{
		// Token: 0x04000612 RID: 1554
		OnSyncCallOut = 1,
		// Token: 0x04000613 RID: 1555
		OnSyncCallEnter,
		// Token: 0x04000614 RID: 1556
		OnSyncCallExit = 4,
		// Token: 0x04000615 RID: 1557
		OnSyncCallReturn = 8,
		// Token: 0x04000616 RID: 1558
		AllSync = 15,
		// Token: 0x04000617 RID: 1559
		All = -1,
		// Token: 0x04000618 RID: 1560
		None
	}
}
