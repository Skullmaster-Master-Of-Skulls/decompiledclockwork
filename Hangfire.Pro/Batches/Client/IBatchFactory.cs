using System;
using Hangfire.Annotations;

namespace Hangfire.Batches.Client
{
	// Token: 0x02000041 RID: 65
	public interface IBatchFactory
	{
		// Token: 0x0600017E RID: 382
		void Create([NotNull] BatchCreateContext context);
	}
}
