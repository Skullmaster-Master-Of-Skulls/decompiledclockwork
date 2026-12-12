using System;
using Hangfire.Annotations;

namespace Hangfire.Batches.States
{
	// Token: 0x02000029 RID: 41
	public interface IBatchStateChanger
	{
		// Token: 0x0600012C RID: 300
		IBatchState ChangeState([NotNull] BatchStateChangeContext context);

		// Token: 0x0600012D RID: 301
		bool Attach([NotNull] BatchAttachContext context);
	}
}
