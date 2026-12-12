using System;
using Hangfire.Storage;

namespace Hangfire.Server
{
	// Token: 0x0200008C RID: 140
	internal class ServerHeartbeat : IBackgroundProcess, IServerProcess
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x0000A99C File Offset: 0x00008B9C
		public ServerHeartbeat(TimeSpan heartbeatInterval)
		{
			this._heartbeatInterval = heartbeatInterval;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000A9AC File Offset: 0x00008BAC
		public void Execute(BackgroundProcessContext context)
		{
			using (IStorageConnection connection = context.Storage.GetConnection())
			{
				connection.Heartbeat(context.ServerId);
			}
			context.Wait(this._heartbeatInterval);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000AA00 File Offset: 0x00008C00
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x0400014E RID: 334
		public static readonly TimeSpan DefaultHeartbeatInterval = TimeSpan.FromSeconds(30.0);

		// Token: 0x0400014F RID: 335
		private readonly TimeSpan _heartbeatInterval;
	}
}
