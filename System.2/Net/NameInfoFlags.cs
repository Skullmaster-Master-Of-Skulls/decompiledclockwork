using System;

namespace System.Net
{
	// Token: 0x020001D9 RID: 473
	[Flags]
	internal enum NameInfoFlags
	{
		// Token: 0x040014DE RID: 5342
		NI_NOFQDN = 1,
		// Token: 0x040014DF RID: 5343
		NI_NUMERICHOST = 2,
		// Token: 0x040014E0 RID: 5344
		NI_NAMEREQD = 4,
		// Token: 0x040014E1 RID: 5345
		NI_NUMERICSERV = 8,
		// Token: 0x040014E2 RID: 5346
		NI_DGRAM = 16
	}
}
