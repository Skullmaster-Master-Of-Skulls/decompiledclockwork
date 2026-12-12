using System;
using Hangfire.Logging;
using Hangfire.Storage;

namespace Hangfire.Server
{
	// Token: 0x02000081 RID: 129
	internal class ServerWatchdog : IBackgroundProcess, IServerProcess
	{
		// Token: 0x06000402 RID: 1026 RVA: 0x0000A5F8 File Offset: 0x000087F8
		public ServerWatchdog(TimeSpan checkInterval, TimeSpan serverTimeout)
		{
			this._checkInterval = checkInterval;
			this._serverTimeout = serverTimeout;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000A610 File Offset: 0x00008810
		public void Execute(BackgroundProcessContext context)
		{
			using (IStorageConnection connection = context.Storage.GetConnection())
			{
				int num = connection.RemoveTimedOutServers(this._serverTimeout);
				if (num != 0)
				{
					ServerWatchdog.Logger.Info(string.Format("{0} servers were removed due to timeout", num));
				}
			}
			context.Wait(this._checkInterval);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000A684 File Offset: 0x00008884
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x0400013A RID: 314
		public static readonly TimeSpan DefaultCheckInterval = TimeSpan.FromMinutes(5.0);

		// Token: 0x0400013B RID: 315
		public static readonly TimeSpan DefaultServerTimeout = TimeSpan.FromMinutes(5.0);

		// Token: 0x0400013C RID: 316
		private static readonly ILog Logger = LogProvider.For<ServerWatchdog>();

		// Token: 0x0400013D RID: 317
		private readonly TimeSpan _checkInterval;

		// Token: 0x0400013E RID: 318
		private readonly TimeSpan _serverTimeout;
	}
}
