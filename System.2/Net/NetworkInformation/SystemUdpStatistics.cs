using System;
using System.Net.Sockets;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000303 RID: 771
	internal class SystemUdpStatistics : UdpStatistics
	{
		// Token: 0x06001B48 RID: 6984 RVA: 0x00081AB2 File Offset: 0x0007FCB2
		private SystemUdpStatistics()
		{
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x00081ABC File Offset: 0x0007FCBC
		internal SystemUdpStatistics(AddressFamily family)
		{
			uint udpStatisticsEx = UnsafeNetInfoNativeMethods.GetUdpStatisticsEx(out this.stats, family);
			if (udpStatisticsEx != 0U)
			{
				throw new NetworkInformationException((int)udpStatisticsEx);
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x00081AE6 File Offset: 0x0007FCE6
		public override long DatagramsReceived
		{
			get
			{
				return (long)((ulong)this.stats.datagramsReceived);
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x00081AF4 File Offset: 0x0007FCF4
		public override long IncomingDatagramsDiscarded
		{
			get
			{
				return (long)((ulong)this.stats.incomingDatagramsDiscarded);
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x00081B02 File Offset: 0x0007FD02
		public override long IncomingDatagramsWithErrors
		{
			get
			{
				return (long)((ulong)this.stats.incomingDatagramsWithErrors);
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x00081B10 File Offset: 0x0007FD10
		public override long DatagramsSent
		{
			get
			{
				return (long)((ulong)this.stats.datagramsSent);
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x00081B1E File Offset: 0x0007FD1E
		public override int UdpListeners
		{
			get
			{
				return (int)this.stats.udpListeners;
			}
		}

		// Token: 0x04001AD1 RID: 6865
		private MibUdpStats stats;
	}
}
