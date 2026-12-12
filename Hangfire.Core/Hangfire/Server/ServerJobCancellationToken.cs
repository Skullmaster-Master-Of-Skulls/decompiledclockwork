using System;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Server
{
	// Token: 0x0200007E RID: 126
	internal class ServerJobCancellationToken : IJobCancellationToken
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x0000A1EC File Offset: 0x000083EC
		public ServerJobCancellationToken([NotNull] IStorageConnection connection, [NotNull] string jobId, [NotNull] string serverId, [NotNull] string workerId, CancellationToken shutdownToken)
		{
			if (jobId == null)
			{
				throw new ArgumentNullException("jobId");
			}
			if (serverId == null)
			{
				throw new ArgumentNullException("serverId");
			}
			if (workerId == null)
			{
				throw new ArgumentNullException("workerId");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			this._jobId = jobId;
			this._serverId = serverId;
			this._workerId = workerId;
			this._connection = connection;
			this._shutdownToken = shutdownToken;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000A270 File Offset: 0x00008470
		public CancellationToken ShutdownToken
		{
			get
			{
				return this._shutdownToken;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000A278 File Offset: 0x00008478
		public void ThrowIfCancellationRequested()
		{
			this._shutdownToken.ThrowIfCancellationRequested();
			if (this.IsJobAborted())
			{
				throw new JobAbortedException();
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000A2A8 File Offset: 0x000084A8
		private bool IsJobAborted()
		{
			StateData stateData = this._connection.GetStateData(this._jobId);
			return stateData == null || !stateData.Name.Equals(ProcessingState.StateName, StringComparison.OrdinalIgnoreCase) || !stateData.Data.ContainsKey("ServerId") || !stateData.Data["ServerId"].Equals(this._serverId, StringComparison.OrdinalIgnoreCase) || !stateData.Data.ContainsKey("WorkerId") || !stateData.Data["WorkerId"].Equals(this._workerId, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0400012F RID: 303
		private readonly string _jobId;

		// Token: 0x04000130 RID: 304
		private readonly string _serverId;

		// Token: 0x04000131 RID: 305
		private readonly string _workerId;

		// Token: 0x04000132 RID: 306
		private readonly IStorageConnection _connection;

		// Token: 0x04000133 RID: 307
		private readonly CancellationToken _shutdownToken;
	}
}
