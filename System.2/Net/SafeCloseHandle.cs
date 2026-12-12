using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001E8 RID: 488
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeCloseHandle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012D7 RID: 4823 RVA: 0x00063D5E File Offset: 0x00061F5E
		private SafeCloseHandle()
		{
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00063D66 File Offset: 0x00061F66
		internal IntPtr DangerousGetHandle()
		{
			return this.handle;
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x00063D6E File Offset: 0x00061F6E
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this._disposed) != 1 || UnsafeNclNativeMethods.SafeNetHandles.CloseHandle(this.handle);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x00063D93 File Offset: 0x00061F93
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void Abort()
		{
			this.ReleaseHandle();
			base.SetHandleAsInvalid();
		}

		// Token: 0x0400151B RID: 5403
		private int _disposed;
	}
}
