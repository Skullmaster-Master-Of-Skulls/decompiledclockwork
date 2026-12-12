using System;
using Hangfire.Annotations;

namespace Hangfire.Server
{
	// Token: 0x02000074 RID: 116
	internal class InfiniteLoopProcess : IBackgroundProcessWrapper, IBackgroundProcess, IServerProcess
	{
		// Token: 0x060003B6 RID: 950 RVA: 0x0000922C File Offset: 0x0000742C
		public InfiniteLoopProcess([NotNull] IServerProcess innerProcess)
		{
			if (innerProcess == null)
			{
				throw new ArgumentNullException("innerProcess");
			}
			this.InnerProcess = innerProcess;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000924C File Offset: 0x0000744C
		public IServerProcess InnerProcess { get; }

		// Token: 0x060003B8 RID: 952 RVA: 0x00009254 File Offset: 0x00007454
		public void Execute(BackgroundProcessContext context)
		{
			while (!context.IsShutdownRequested)
			{
				this.InnerProcess.Execute(context);
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00009270 File Offset: 0x00007470
		public override string ToString()
		{
			return this.InnerProcess.ToString();
		}
	}
}
