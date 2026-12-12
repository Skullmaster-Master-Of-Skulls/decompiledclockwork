using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FA RID: 762
	internal class SystemIPv4InterfaceStatistics : IPv4InterfaceStatistics
	{
		// Token: 0x06001AD4 RID: 6868 RVA: 0x00080F5A File Offset: 0x0007F15A
		internal SystemIPv4InterfaceStatistics(long index)
		{
			this.ifRow = SystemIPInterfaceStatistics.GetIfEntry2(index);
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x00080F6E File Offset: 0x0007F16E
		public override long OutputQueueLength
		{
			get
			{
				return (long)this.ifRow.outQLen;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x00080F7B File Offset: 0x0007F17B
		public override long BytesSent
		{
			get
			{
				return (long)this.ifRow.outOctets;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x00080F88 File Offset: 0x0007F188
		public override long BytesReceived
		{
			get
			{
				return (long)this.ifRow.inOctets;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x00080F95 File Offset: 0x0007F195
		public override long UnicastPacketsSent
		{
			get
			{
				return (long)this.ifRow.outUcastPkts;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x00080FA2 File Offset: 0x0007F1A2
		public override long UnicastPacketsReceived
		{
			get
			{
				return (long)this.ifRow.inUcastPkts;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x00080FAF File Offset: 0x0007F1AF
		public override long NonUnicastPacketsSent
		{
			get
			{
				return (long)this.ifRow.outNUcastPkts;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x00080FBC File Offset: 0x0007F1BC
		public override long NonUnicastPacketsReceived
		{
			get
			{
				return (long)this.ifRow.inNUcastPkts;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x00080FC9 File Offset: 0x0007F1C9
		public override long IncomingPacketsDiscarded
		{
			get
			{
				return (long)this.ifRow.inDiscards;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x00080FD6 File Offset: 0x0007F1D6
		public override long OutgoingPacketsDiscarded
		{
			get
			{
				return (long)this.ifRow.outDiscards;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x00080FE3 File Offset: 0x0007F1E3
		public override long IncomingPacketsWithErrors
		{
			get
			{
				return (long)this.ifRow.inErrors;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x00080FF0 File Offset: 0x0007F1F0
		public override long OutgoingPacketsWithErrors
		{
			get
			{
				return (long)this.ifRow.outErrors;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x00080FFD File Offset: 0x0007F1FD
		public override long IncomingUnknownProtocolPackets
		{
			get
			{
				return (long)this.ifRow.inUnknownProtos;
			}
		}

		// Token: 0x04001AAB RID: 6827
		private MibIfRow2 ifRow;
	}
}
