using System;
using Hangfire.Annotations;

namespace Hangfire.Batches.States
{
	// Token: 0x02000027 RID: 39
	internal interface IApplyBatchStateFilter
	{
		// Token: 0x06000125 RID: 293
		void OnStateApplied([NotNull] ApplyBatchStateContext context);
	}
}
