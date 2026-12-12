using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C1 RID: 705
	internal struct IpPerAdapterInfo
	{
		// Token: 0x04001976 RID: 6518
		internal bool autoconfigEnabled;

		// Token: 0x04001977 RID: 6519
		internal bool autoconfigActive;

		// Token: 0x04001978 RID: 6520
		internal IntPtr currentDnsServer;

		// Token: 0x04001979 RID: 6521
		internal IpAddrString dnsServerList;
	}
}
