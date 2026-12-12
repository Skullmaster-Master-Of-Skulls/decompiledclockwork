using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C9 RID: 713
	internal struct MibIcmpStatsEx
	{
		// Token: 0x040019E2 RID: 6626
		internal uint dwMsgs;

		// Token: 0x040019E3 RID: 6627
		internal uint dwErrors;

		// Token: 0x040019E4 RID: 6628
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		internal uint[] rgdwTypeCount;
	}
}
