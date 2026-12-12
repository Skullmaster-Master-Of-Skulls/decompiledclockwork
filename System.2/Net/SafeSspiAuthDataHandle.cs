using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001ED RID: 493
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeSspiAuthDataHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E5 RID: 4837 RVA: 0x00063E51 File Offset: 0x00062051
		public SafeSspiAuthDataHandle()
			: base(true)
		{
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00063E5A File Offset: 0x0006205A
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SspiHelper.SspiFreeAuthIdentity(this.handle) == SecurityStatus.OK;
		}
	}
}
