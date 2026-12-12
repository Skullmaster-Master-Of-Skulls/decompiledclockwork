using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D6 RID: 470
	internal struct WSAData
	{
		// Token: 0x040014C9 RID: 5321
		internal short wVersion;

		// Token: 0x040014CA RID: 5322
		internal short wHighVersion;

		// Token: 0x040014CB RID: 5323
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 257)]
		internal string szDescription;

		// Token: 0x040014CC RID: 5324
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
		internal string szSystemStatus;

		// Token: 0x040014CD RID: 5325
		internal short iMaxSockets;

		// Token: 0x040014CE RID: 5326
		internal short iMaxUdpDg;

		// Token: 0x040014CF RID: 5327
		internal IntPtr lpVendorInfo;
	}
}
