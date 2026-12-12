using System;

namespace System.Web.Hosting
{
	// Token: 0x020007A9 RID: 1961
	internal class FlushAsyncResult : AsyncResultBase
	{
		// Token: 0x06005D14 RID: 23828 RVA: 0x00142B52 File Offset: 0x00140D52
		internal FlushAsyncResult(AsyncCallback cb, object state)
			: base(cb, state)
		{
		}

		// Token: 0x06005D15 RID: 23829 RVA: 0x00142B5C File Offset: 0x00140D5C
		internal override void Complete(int bytesSent, int hresult, IntPtr pAsyncCompletionContext, bool synchronous)
		{
			base.Complete(hresult, synchronous);
		}
	}
}
