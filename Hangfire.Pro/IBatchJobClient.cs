using System;
using Hangfire.Annotations;
using Hangfire.Batches.States;

namespace Hangfire
{
	// Token: 0x0200000B RID: 11
	public interface IBatchJobClient
	{
		// Token: 0x06000036 RID: 54
		string Create([NotNull] [InstantHandle] Action<IBatchAction> createAction, [NotNull] IBatchState state, [CanBeNull] string description);

		// Token: 0x06000037 RID: 55
		bool Attach([NotNull] string batchId, [NotNull] [InstantHandle] Action<IBatchAction> attachAction);

		// Token: 0x06000038 RID: 56
		bool Cancel([NotNull] string batchId);
	}
}
