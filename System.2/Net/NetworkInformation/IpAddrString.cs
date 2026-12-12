using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B9 RID: 697
	internal struct IpAddrString
	{
		// Token: 0x04001923 RID: 6435
		internal IntPtr Next;

		// Token: 0x04001924 RID: 6436
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		internal string IpAddress;

		// Token: 0x04001925 RID: 6437
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		internal string IpMask;

		// Token: 0x04001926 RID: 6438
		internal uint Context;
	}
}
