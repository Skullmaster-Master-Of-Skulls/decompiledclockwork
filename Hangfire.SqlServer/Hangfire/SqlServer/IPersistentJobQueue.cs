using System;
using System.Data;
using System.Threading;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x0200001F RID: 31
	public interface IPersistentJobQueue
	{
		// Token: 0x060000A7 RID: 167
		IFetchedJob Dequeue(string[] queues, CancellationToken cancellationToken);

		// Token: 0x060000A8 RID: 168
		void Enqueue(IDbConnection connection, string queue, string jobId);
	}
}
