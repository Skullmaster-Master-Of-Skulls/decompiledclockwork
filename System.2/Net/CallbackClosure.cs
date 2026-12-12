using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001A8 RID: 424
	internal class CallbackClosure
	{
		// Token: 0x060010A8 RID: 4264 RVA: 0x0005992D File Offset: 0x00057B2D
		internal CallbackClosure(ExecutionContext context, AsyncCallback callback)
		{
			if (callback != null)
			{
				this.savedCallback = callback;
				this.savedContext = context;
			}
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00059946 File Offset: 0x00057B46
		internal bool IsCompatible(AsyncCallback callback)
		{
			return callback != null && this.savedCallback != null && object.Equals(this.savedCallback, callback);
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x00059966 File Offset: 0x00057B66
		internal AsyncCallback AsyncCallback
		{
			get
			{
				return this.savedCallback;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0005996E File Offset: 0x00057B6E
		internal ExecutionContext Context
		{
			get
			{
				return this.savedContext;
			}
		}

		// Token: 0x04001391 RID: 5009
		private AsyncCallback savedCallback;

		// Token: 0x04001392 RID: 5010
		private ExecutionContext savedContext;
	}
}
