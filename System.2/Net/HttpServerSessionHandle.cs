using System;
using System.Security;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001EA RID: 490
	[SuppressUnmanagedCodeSecurity]
	internal sealed class HttpServerSessionHandle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012DE RID: 4830 RVA: 0x00063DDA File Offset: 0x00061FDA
		internal HttpServerSessionHandle(ulong id)
		{
			this.serverSessionId = id;
			base.SetHandle(new IntPtr(1));
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00063DF5 File Offset: 0x00061FF5
		internal ulong DangerousGetServerSessionId()
		{
			return this.serverSessionId;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00063DFD File Offset: 0x00061FFD
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this.disposed) != 1 || UnsafeNclNativeMethods.HttpApi.HttpCloseServerSession(this.serverSessionId) == 0U;
		}

		// Token: 0x0400151D RID: 5405
		private int disposed;

		// Token: 0x0400151E RID: 5406
		private ulong serverSessionId;
	}
}
