using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002DA RID: 730
	[Flags]
	internal enum StartIPOptions
	{
		// Token: 0x04001A31 RID: 6705
		Both = 3,
		// Token: 0x04001A32 RID: 6706
		None = 0,
		// Token: 0x04001A33 RID: 6707
		StartIPv4 = 1,
		// Token: 0x04001A34 RID: 6708
		StartIPv6 = 2
	}
}
