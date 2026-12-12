using System;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x0200015D RID: 349
	internal interface ISystemClock
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060009B9 RID: 2489
		DateTimeOffset UtcNow { get; }
	}
}
