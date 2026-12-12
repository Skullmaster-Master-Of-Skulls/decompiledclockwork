using System;
using Hangfire.Annotations;

namespace Hangfire.Batches.States
{
	// Token: 0x0200002A RID: 42
	internal interface IBatchStateMachine
	{
		// Token: 0x0600012E RID: 302
		IBatchState ApplyState([NotNull] ApplyBatchStateContext context);
	}
}
