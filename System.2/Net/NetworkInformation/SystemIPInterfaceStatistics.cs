using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F9 RID: 761
	internal class SystemIPInterfaceStatistics : IPInterfaceStatistics
	{
		// Token: 0x06001AC6 RID: 6854 RVA: 0x00080E74 File Offset: 0x0007F074
		internal SystemIPInterfaceStatistics(long index)
		{
			this.ifRow = SystemIPInterfaceStatistics.GetIfEntry2(index);
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x00080E88 File Offset: 0x0007F088
		public override long OutputQueueLength
		{
			get
			{
				return (long)this.ifRow.outQLen;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x00080E95 File Offset: 0x0007F095
		public override long BytesSent
		{
			get
			{
				return (long)this.ifRow.outOctets;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00080EA2 File Offset: 0x0007F0A2
		public override long BytesReceived
		{
			get
			{
				return (long)this.ifRow.inOctets;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x00080EAF File Offset: 0x0007F0AF
		public override long UnicastPacketsSent
		{
			get
			{
				return (long)this.ifRow.outUcastPkts;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x00080EBC File Offset: 0x0007F0BC
		public override long UnicastPacketsReceived
		{
			get
			{
				return (long)this.ifRow.inUcastPkts;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001ACC RID: 6860 RVA: 0x00080EC9 File Offset: 0x0007F0C9
		public override long NonUnicastPacketsSent
		{
			get
			{
				return (long)this.ifRow.outNUcastPkts;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00080ED6 File Offset: 0x0007F0D6
		public override long NonUnicastPacketsReceived
		{
			get
			{
				return (long)this.ifRow.inNUcastPkts;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x00080EE3 File Offset: 0x0007F0E3
		public override long IncomingPacketsDiscarded
		{
			get
			{
				return (long)this.ifRow.inDiscards;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00080EF0 File Offset: 0x0007F0F0
		public override long OutgoingPacketsDiscarded
		{
			get
			{
				return (long)this.ifRow.outDiscards;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x00080EFD File Offset: 0x0007F0FD
		public override long IncomingPacketsWithErrors
		{
			get
			{
				return (long)this.ifRow.inErrors;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x00080F0A File Offset: 0x0007F10A
		public override long OutgoingPacketsWithErrors
		{
			get
			{
				return (long)this.ifRow.outErrors;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x00080F17 File Offset: 0x0007F117
		public override long IncomingUnknownProtocolPackets
		{
			get
			{
				return (long)this.ifRow.inUnknownProtos;
			}
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00080F24 File Offset: 0x0007F124
		internal static MibIfRow2 GetIfEntry2(long index)
		{
			MibIfRow2 mibIfRow = default(MibIfRow2);
			if (index == 0L)
			{
				return mibIfRow;
			}
			mibIfRow.interfaceIndex = (uint)index;
			uint ifEntry = UnsafeNetInfoNativeMethods.GetIfEntry2(ref mibIfRow);
			if (ifEntry != 0U)
			{
				throw new NetworkInformationException((int)ifEntry);
			}
			return mibIfRow;
		}

		// Token: 0x04001AAA RID: 6826
		private MibIfRow2 ifRow;
	}
}
