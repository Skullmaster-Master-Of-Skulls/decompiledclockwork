using System;
using System.Collections.Generic;

namespace Hangfire.Server
{
	// Token: 0x02000079 RID: 121
	internal interface IScheduleInstant
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003DE RID: 990
		DateTime NowInstant { get; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003DF RID: 991
		DateTime? NextInstant { get; }

		// Token: 0x060003E0 RID: 992
		IEnumerable<DateTime> GetNextInstants(DateTime lastInstant);
	}
}
