using System;

namespace System.Net
{
	// Token: 0x020001B9 RID: 441
	[Flags]
	internal enum CloseExState
	{
		// Token: 0x0400142F RID: 5167
		Normal = 0,
		// Token: 0x04001430 RID: 5168
		Abort = 1,
		// Token: 0x04001431 RID: 5169
		Silent = 2
	}
}
