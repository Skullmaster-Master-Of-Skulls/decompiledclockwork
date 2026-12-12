using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D5 RID: 469
	[StructLayout(LayoutKind.Sequential)]
	internal class TransmitFileBuffers
	{
		// Token: 0x040014C5 RID: 5317
		internal IntPtr preBuffer;

		// Token: 0x040014C6 RID: 5318
		internal int preBufferLength;

		// Token: 0x040014C7 RID: 5319
		internal IntPtr postBuffer;

		// Token: 0x040014C8 RID: 5320
		internal int postBufferLength;
	}
}
