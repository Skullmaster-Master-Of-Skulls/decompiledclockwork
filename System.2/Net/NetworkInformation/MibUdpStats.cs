using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C3 RID: 707
	internal struct MibUdpStats
	{
		// Token: 0x040019A6 RID: 6566
		internal uint datagramsReceived;

		// Token: 0x040019A7 RID: 6567
		internal uint incomingDatagramsDiscarded;

		// Token: 0x040019A8 RID: 6568
		internal uint incomingDatagramsWithErrors;

		// Token: 0x040019A9 RID: 6569
		internal uint datagramsSent;

		// Token: 0x040019AA RID: 6570
		internal uint udpListeners;
	}
}
