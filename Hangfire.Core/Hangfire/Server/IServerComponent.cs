using System;
using System.Threading;

namespace Hangfire.Server
{
	/// <exclude />
	// Token: 0x02000084 RID: 132
	[Obsolete("Please use the `IBackgroundProcess` interface where you can. Will be removed in 2.0.0.")]
	public interface IServerComponent : IServerProcess
	{
		// Token: 0x0600040C RID: 1036
		void Execute(CancellationToken cancellationToken);
	}
}
