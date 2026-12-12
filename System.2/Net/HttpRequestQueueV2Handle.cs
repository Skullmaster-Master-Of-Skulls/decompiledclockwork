using System;
using System.Security;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001E9 RID: 489
	[SuppressUnmanagedCodeSecurity]
	internal sealed class HttpRequestQueueV2Handle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012DB RID: 4827 RVA: 0x00063DA2 File Offset: 0x00061FA2
		private HttpRequestQueueV2Handle()
		{
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00063DAA File Offset: 0x00061FAA
		internal IntPtr DangerousGetHandle()
		{
			return this.handle;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00063DB2 File Offset: 0x00061FB2
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this.disposed) != 1 || UnsafeNclNativeMethods.SafeNetHandles.HttpCloseRequestQueue(this.handle) == 0U;
		}

		// Token: 0x0400151C RID: 5404
		private int disposed;
	}
}
