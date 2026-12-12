using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000027 RID: 39
	internal class CompletedAsyncResult : AsyncResult
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00006F11 File Offset: 0x00005F11
		public CompletedAsyncResult(AsyncCallback callback, object state)
			: base(callback, state)
		{
			base.Complete(true);
		}
	}
}
