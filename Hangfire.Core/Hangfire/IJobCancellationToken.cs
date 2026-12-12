using System;
using System.Threading;

namespace Hangfire
{
	// Token: 0x0200002D RID: 45
	public interface IJobCancellationToken
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016D RID: 365
		CancellationToken ShutdownToken { get; }

		// Token: 0x0600016E RID: 366
		void ThrowIfCancellationRequested();
	}
}
