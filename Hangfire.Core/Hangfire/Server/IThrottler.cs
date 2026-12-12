using System;
using System.Threading;

namespace Hangfire.Server
{
	// Token: 0x0200007A RID: 122
	internal interface IThrottler
	{
		// Token: 0x060003E1 RID: 993
		void Throttle(CancellationToken token);

		// Token: 0x060003E2 RID: 994
		void Delay(CancellationToken token);
	}
}
