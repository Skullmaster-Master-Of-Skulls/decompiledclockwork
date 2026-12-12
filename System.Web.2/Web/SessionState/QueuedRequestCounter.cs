using System;
using System.Threading;

namespace System.Web.SessionState
{
	// Token: 0x02000376 RID: 886
	internal class QueuedRequestCounter
	{
		// Token: 0x06002B08 RID: 11016 RVA: 0x000BEC5D File Offset: 0x000BDC5D
		public int Increment()
		{
			return Interlocked.Increment(ref this._count);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000BEC6A File Offset: 0x000BDC6A
		public int Decrement()
		{
			return Interlocked.Decrement(ref this._count);
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x000BEC77 File Offset: 0x000BDC77
		public int Count
		{
			get
			{
				return Interlocked.CompareExchange(ref this._count, 0, 0);
			}
		}

		// Token: 0x04001FBE RID: 8126
		private int _count;
	}
}
