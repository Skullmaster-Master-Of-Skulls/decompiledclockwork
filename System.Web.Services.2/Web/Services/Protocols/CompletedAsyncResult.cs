using System;
using System.Threading;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000129 RID: 297
	internal class CompletedAsyncResult : IAsyncResult
	{
		// Token: 0x060009FF RID: 2559 RVA: 0x0004514D File Offset: 0x0004334D
		internal CompletedAsyncResult(object asyncState, bool completedSynchronously)
		{
			this.asyncState = asyncState;
			this.completedSynchronously = completedSynchronously;
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x00045163 File Offset: 0x00043363
		public object AsyncState
		{
			get
			{
				return this.asyncState;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x0004516B File Offset: 0x0004336B
		public bool CompletedSynchronously
		{
			get
			{
				return this.completedSynchronously;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0002DE54 File Offset: 0x0002C054
		public bool IsCompleted
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00002BE8 File Offset: 0x00000DE8
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040005F7 RID: 1527
		private object asyncState;

		// Token: 0x040005F8 RID: 1528
		private bool completedSynchronously;
	}
}
