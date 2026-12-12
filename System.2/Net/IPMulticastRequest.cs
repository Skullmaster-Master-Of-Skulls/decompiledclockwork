using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D2 RID: 466
	internal struct IPMulticastRequest
	{
		// Token: 0x040014BE RID: 5310
		internal int MulticastAddress;

		// Token: 0x040014BF RID: 5311
		internal int InterfaceAddress;

		// Token: 0x040014C0 RID: 5312
		internal static readonly int Size = Marshal.SizeOf(typeof(IPMulticastRequest));
	}
}
