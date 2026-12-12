using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Hangfire.Batches
{
	// Token: 0x02000013 RID: 19
	internal sealed class BatchFilterCollection : Collection<object>, IBatchFilterProvider
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00003DC8 File Offset: 0x00001FC8
		public ICollection<object> GetFilters()
		{
			return this;
		}
	}
}
