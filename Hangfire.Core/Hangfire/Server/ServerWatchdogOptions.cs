using System;

namespace Hangfire.Server
{
	/// <exclude />
	// Token: 0x02000082 RID: 130
	[Obsolete("Please use `BackgroundJobServerOptions` properties instead. Will be removed in 2.0.0.")]
	public class ServerWatchdogOptions
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x0000A6C8 File Offset: 0x000088C8
		public ServerWatchdogOptions()
		{
			this.ServerTimeout = ServerWatchdog.DefaultServerTimeout;
			this.CheckInterval = ServerWatchdog.DefaultCheckInterval;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000A6E8 File Offset: 0x000088E8
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0000A6F0 File Offset: 0x000088F0
		public TimeSpan ServerTimeout { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000A6FC File Offset: 0x000088FC
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000A704 File Offset: 0x00008904
		public TimeSpan CheckInterval { get; set; }
	}
}
