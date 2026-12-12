using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000301 RID: 769
	internal class SystemTcpConnectionInformation : TcpConnectionInformation
	{
		// Token: 0x06001B33 RID: 6963 RVA: 0x000818A8 File Offset: 0x0007FAA8
		internal SystemTcpConnectionInformation(MibTcpRow row)
		{
			this.state = row.state;
			int num = ((int)row.localPort1 << 8) | (int)row.localPort2;
			int num2 = ((this.state == TcpState.Listen) ? 0 : (((int)row.remotePort1 << 8) | (int)row.remotePort2));
			this.localEndPoint = new IPEndPoint((long)((ulong)row.localAddr), num);
			this.remoteEndPoint = new IPEndPoint((long)((ulong)row.remoteAddr), num2);
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x0008191C File Offset: 0x0007FB1C
		internal SystemTcpConnectionInformation(MibTcp6RowOwnerPid row)
		{
			this.state = row.state;
			int num = ((int)row.localPort1 << 8) | (int)row.localPort2;
			int num2 = ((this.state == TcpState.Listen) ? 0 : (((int)row.remotePort1 << 8) | (int)row.remotePort2));
			this.localEndPoint = new IPEndPoint(new IPAddress(row.localAddr, (long)((ulong)row.localScopeId)), num);
			this.remoteEndPoint = new IPEndPoint(new IPAddress(row.remoteAddr, (long)((ulong)row.remoteScopeId)), num2);
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x000819A3 File Offset: 0x0007FBA3
		public override TcpState State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x000819AB File Offset: 0x0007FBAB
		public override IPEndPoint LocalEndPoint
		{
			get
			{
				return this.localEndPoint;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x000819B3 File Offset: 0x0007FBB3
		public override IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.remoteEndPoint;
			}
		}

		// Token: 0x04001ACD RID: 6861
		private IPEndPoint localEndPoint;

		// Token: 0x04001ACE RID: 6862
		private IPEndPoint remoteEndPoint;

		// Token: 0x04001ACF RID: 6863
		private TcpState state;
	}
}
