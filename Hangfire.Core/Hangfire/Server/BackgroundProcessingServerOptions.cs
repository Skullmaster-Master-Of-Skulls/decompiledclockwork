using System;

namespace Hangfire.Server
{
	// Token: 0x02000070 RID: 112
	public sealed class BackgroundProcessingServerOptions
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x00008E10 File Offset: 0x00007010
		public BackgroundProcessingServerOptions()
		{
			this.ShutdownTimeout = BackgroundProcessingServer.DefaultShutdownTimeout;
			this.HeartbeatInterval = ServerHeartbeat.DefaultHeartbeatInterval;
			this.ServerCheckInterval = ServerWatchdog.DefaultCheckInterval;
			this.ServerTimeout = ServerWatchdog.DefaultServerTimeout;
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00008E54 File Offset: 0x00007054
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00008E5C File Offset: 0x0000705C
		public TimeSpan ShutdownTimeout { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00008E68 File Offset: 0x00007068
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00008E70 File Offset: 0x00007070
		public TimeSpan HeartbeatInterval { get; set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00008E7C File Offset: 0x0000707C
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00008E84 File Offset: 0x00007084
		public TimeSpan ServerCheckInterval { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00008E90 File Offset: 0x00007090
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00008E98 File Offset: 0x00007098
		public TimeSpan ServerTimeout { get; set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00008EA4 File Offset: 0x000070A4
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00008EAC File Offset: 0x000070AC
		public string ServerName { get; set; }
	}
}
