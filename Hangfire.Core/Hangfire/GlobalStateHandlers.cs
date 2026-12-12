using System;
using System.Collections.Generic;
using Hangfire.States;

namespace Hangfire
{
	// Token: 0x02000033 RID: 51
	public static class GlobalStateHandlers
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000063C4 File Offset: 0x000045C4
		public static ICollection<IStateHandler> Handlers { get; } = new List<IStateHandler>
		{
			new SucceededState.Handler(),
			new ScheduledState.Handler(),
			new EnqueuedState.Handler(),
			new DeletedState.Handler(),
			new AwaitingState.Handler()
		};
	}
}
