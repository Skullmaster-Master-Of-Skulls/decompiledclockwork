using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002D7 RID: 727
	internal struct Icmp6EchoReply
	{
		// Token: 0x04001A2B RID: 6699
		internal Ipv6Address Address;

		// Token: 0x04001A2C RID: 6700
		internal uint Status;

		// Token: 0x04001A2D RID: 6701
		internal uint RoundTripTime;

		// Token: 0x04001A2E RID: 6702
		internal IntPtr data;
	}
}
