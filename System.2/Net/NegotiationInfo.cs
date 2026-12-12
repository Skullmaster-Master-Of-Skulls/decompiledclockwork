using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000214 RID: 532
	internal struct NegotiationInfo
	{
		// Token: 0x0400159F RID: 5535
		internal IntPtr PackageInfo;

		// Token: 0x040015A0 RID: 5536
		internal uint NegotiationState;

		// Token: 0x040015A1 RID: 5537
		internal static readonly int Size = Marshal.SizeOf(typeof(NegotiationInfo));

		// Token: 0x040015A2 RID: 5538
		internal static readonly int NegotiationStateOffest = (int)Marshal.OffsetOf(typeof(NegotiationInfo), "NegotiationState");
	}
}
