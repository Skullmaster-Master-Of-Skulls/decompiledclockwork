using System;
using Hangfire.Annotations;

namespace Hangfire.Batches.States
{
	// Token: 0x0200002B RID: 43
	internal interface IElectBatchStateFilter
	{
		// Token: 0x0600012F RID: 303
		void OnStateElection([NotNull] ElectBatchStateContext context);
	}
}
