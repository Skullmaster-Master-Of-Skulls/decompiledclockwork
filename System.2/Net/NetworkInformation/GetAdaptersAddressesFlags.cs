using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B8 RID: 696
	[Flags]
	internal enum GetAdaptersAddressesFlags
	{
		// Token: 0x04001918 RID: 6424
		SkipUnicast = 1,
		// Token: 0x04001919 RID: 6425
		SkipAnycast = 2,
		// Token: 0x0400191A RID: 6426
		SkipMulticast = 4,
		// Token: 0x0400191B RID: 6427
		SkipDnsServer = 8,
		// Token: 0x0400191C RID: 6428
		IncludePrefix = 16,
		// Token: 0x0400191D RID: 6429
		SkipFriendlyName = 32,
		// Token: 0x0400191E RID: 6430
		IncludeWins = 64,
		// Token: 0x0400191F RID: 6431
		IncludeGateways = 128,
		// Token: 0x04001920 RID: 6432
		IncludeAllInterfaces = 256,
		// Token: 0x04001921 RID: 6433
		IncludeAllCompartments = 512,
		// Token: 0x04001922 RID: 6434
		IncludeTunnelBindingOrder = 1024
	}
}
