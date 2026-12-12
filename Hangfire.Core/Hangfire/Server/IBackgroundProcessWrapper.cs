using System;

namespace Hangfire.Server
{
	// Token: 0x02000073 RID: 115
	internal interface IBackgroundProcessWrapper : IBackgroundProcess, IServerProcess
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003B5 RID: 949
		IServerProcess InnerProcess { get; }
	}
}
