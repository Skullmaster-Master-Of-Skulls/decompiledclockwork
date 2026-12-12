using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002CE RID: 718
	internal enum TcpTableClass
	{
		// Token: 0x04001A01 RID: 6657
		TcpTableBasicListener,
		// Token: 0x04001A02 RID: 6658
		TcpTableBasicConnections,
		// Token: 0x04001A03 RID: 6659
		TcpTableBasicAll,
		// Token: 0x04001A04 RID: 6660
		TcpTableOwnerPidListener,
		// Token: 0x04001A05 RID: 6661
		TcpTableOwnerPidConnections,
		// Token: 0x04001A06 RID: 6662
		TcpTableOwnerPidAll,
		// Token: 0x04001A07 RID: 6663
		TcpTableOwnerModuleListener,
		// Token: 0x04001A08 RID: 6664
		TcpTableOwnerModuleConnections,
		// Token: 0x04001A09 RID: 6665
		TcpTableOwnerModuleAll
	}
}
