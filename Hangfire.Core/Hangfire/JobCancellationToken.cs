using System;
using System.Threading;

namespace Hangfire
{
	// Token: 0x0200002B RID: 43
	public class JobCancellationToken : IJobCancellationToken
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00005B28 File Offset: 0x00003D28
		public JobCancellationToken(bool canceled)
		{
			this._canceled = canceled;
			this.ShutdownToken = new CancellationToken(canceled);
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00005B44 File Offset: 0x00003D44
		public CancellationToken ShutdownToken { get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00005B4C File Offset: 0x00003D4C
		public static IJobCancellationToken Null
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005B50 File Offset: 0x00003D50
		public void ThrowIfCancellationRequested()
		{
			this.ShutdownToken.ThrowIfCancellationRequested();
		}

		// Token: 0x04000063 RID: 99
		private readonly bool _canceled;
	}
}
