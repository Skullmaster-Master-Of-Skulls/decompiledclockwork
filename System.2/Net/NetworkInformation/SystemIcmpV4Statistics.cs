using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F2 RID: 754
	internal class SystemIcmpV4Statistics : IcmpV4Statistics
	{
		// Token: 0x06001A57 RID: 6743 RVA: 0x0007FC50 File Offset: 0x0007DE50
		internal SystemIcmpV4Statistics()
		{
			uint icmpStatistics = UnsafeNetInfoNativeMethods.GetIcmpStatistics(out this.stats);
			if (icmpStatistics != 0U)
			{
				throw new NetworkInformationException((int)icmpStatistics);
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x0007FC79 File Offset: 0x0007DE79
		public override long MessagesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.messages);
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x0007FC8C File Offset: 0x0007DE8C
		public override long MessagesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.messages);
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x0007FC9F File Offset: 0x0007DE9F
		public override long ErrorsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.errors);
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x0007FCB2 File Offset: 0x0007DEB2
		public override long ErrorsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.errors);
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x0007FCC5 File Offset: 0x0007DEC5
		public override long DestinationUnreachableMessagesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.destinationUnreachables);
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x0007FCD8 File Offset: 0x0007DED8
		public override long DestinationUnreachableMessagesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.destinationUnreachables);
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x0007FCEB File Offset: 0x0007DEEB
		public override long TimeExceededMessagesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.timeExceeds);
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x0007FCFE File Offset: 0x0007DEFE
		public override long TimeExceededMessagesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.timeExceeds);
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001A60 RID: 6752 RVA: 0x0007FD11 File Offset: 0x0007DF11
		public override long ParameterProblemsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.parameterProblems);
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x0007FD24 File Offset: 0x0007DF24
		public override long ParameterProblemsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.parameterProblems);
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x0007FD37 File Offset: 0x0007DF37
		public override long SourceQuenchesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.sourceQuenches);
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x0007FD4A File Offset: 0x0007DF4A
		public override long SourceQuenchesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.sourceQuenches);
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001A64 RID: 6756 RVA: 0x0007FD5D File Offset: 0x0007DF5D
		public override long RedirectsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.redirects);
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x0007FD70 File Offset: 0x0007DF70
		public override long RedirectsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.redirects);
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x0007FD83 File Offset: 0x0007DF83
		public override long EchoRequestsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.echoRequests);
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x0007FD96 File Offset: 0x0007DF96
		public override long EchoRequestsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.echoRequests);
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x0007FDA9 File Offset: 0x0007DFA9
		public override long EchoRepliesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.echoReplies);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x0007FDBC File Offset: 0x0007DFBC
		public override long EchoRepliesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.echoReplies);
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x0007FDCF File Offset: 0x0007DFCF
		public override long TimestampRequestsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.timestampRequests);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x0007FDE2 File Offset: 0x0007DFE2
		public override long TimestampRequestsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.timestampRequests);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x0007FDF5 File Offset: 0x0007DFF5
		public override long TimestampRepliesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.timestampReplies);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x0007FE08 File Offset: 0x0007E008
		public override long TimestampRepliesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.timestampReplies);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x0007FE1B File Offset: 0x0007E01B
		public override long AddressMaskRequestsSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.addressMaskRequests);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x0007FE2E File Offset: 0x0007E02E
		public override long AddressMaskRequestsReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.addressMaskRequests);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x0007FE41 File Offset: 0x0007E041
		public override long AddressMaskRepliesSent
		{
			get
			{
				return (long)((ulong)this.stats.outStats.addressMaskReplies);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x0007FE54 File Offset: 0x0007E054
		public override long AddressMaskRepliesReceived
		{
			get
			{
				return (long)((ulong)this.stats.inStats.addressMaskReplies);
			}
		}

		// Token: 0x04001A83 RID: 6787
		private MibIcmpInfo stats;
	}
}
