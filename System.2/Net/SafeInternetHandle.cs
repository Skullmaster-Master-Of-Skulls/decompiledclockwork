using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001EC RID: 492
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeInternetHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E3 RID: 4835 RVA: 0x00063E3B File Offset: 0x0006203B
		public SafeInternetHandle()
			: base(true)
		{
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00063E44 File Offset: 0x00062044
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.WinHttp.WinHttpCloseHandle(this.handle);
		}
	}
}
