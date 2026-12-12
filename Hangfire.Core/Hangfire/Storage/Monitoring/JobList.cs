using System;
using System.Collections.Generic;

namespace Hangfire.Storage.Monitoring
{
	// Token: 0x0200004F RID: 79
	public class JobList<TDto> : List<KeyValuePair<string, TDto>>
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x0000785C File Offset: 0x00005A5C
		public JobList(IEnumerable<KeyValuePair<string, TDto>> source)
			: base(source)
		{
		}
	}
}
