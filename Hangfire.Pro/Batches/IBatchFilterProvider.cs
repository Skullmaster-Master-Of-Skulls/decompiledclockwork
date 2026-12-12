using System;
using System.Collections.Generic;

namespace Hangfire.Batches
{
	// Token: 0x02000018 RID: 24
	internal interface IBatchFilterProvider
	{
		// Token: 0x060000A3 RID: 163
		ICollection<object> GetFilters();
	}
}
