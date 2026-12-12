using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001DA RID: 474
	internal struct IPv6MulticastRequest
	{
		// Token: 0x040014E3 RID: 5347
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal byte[] MulticastAddress;

		// Token: 0x040014E4 RID: 5348
		internal int InterfaceIndex;

		// Token: 0x040014E5 RID: 5349
		internal static readonly int Size = Marshal.SizeOf(typeof(IPv6MulticastRequest));
	}
}
