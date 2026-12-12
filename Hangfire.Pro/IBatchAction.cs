using System;
using Hangfire.Annotations;

namespace Hangfire
{
	// Token: 0x0200000A RID: 10
	public interface IBatchAction : IBackgroundJobClient, IBatchJobClient
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000035 RID: 53
		[NotNull]
		string BatchId { get; }
	}
}
