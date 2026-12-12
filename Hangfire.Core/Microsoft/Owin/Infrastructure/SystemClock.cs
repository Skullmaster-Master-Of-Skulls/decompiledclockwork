using System;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x0200015E RID: 350
	internal class SystemClock : ISystemClock
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0001FB64 File Offset: 0x0001DD64
		public DateTimeOffset UtcNow
		{
			get
			{
				DateTimeOffset utcNow = DateTimeOffset.UtcNow;
				return utcNow.AddMilliseconds((double)(-(double)utcNow.Millisecond));
			}
		}
	}
}
