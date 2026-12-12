using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000216 RID: 534
	internal struct SecurityPackageInfo
	{
		// Token: 0x040015A8 RID: 5544
		internal int Capabilities;

		// Token: 0x040015A9 RID: 5545
		internal short Version;

		// Token: 0x040015AA RID: 5546
		internal short RPCID;

		// Token: 0x040015AB RID: 5547
		internal int MaxToken;

		// Token: 0x040015AC RID: 5548
		internal IntPtr Name;

		// Token: 0x040015AD RID: 5549
		internal IntPtr Comment;

		// Token: 0x040015AE RID: 5550
		internal static readonly int Size = Marshal.SizeOf(typeof(SecurityPackageInfo));

		// Token: 0x040015AF RID: 5551
		internal static readonly int NameOffest = (int)Marshal.OffsetOf(typeof(SecurityPackageInfo), "Name");
	}
}
