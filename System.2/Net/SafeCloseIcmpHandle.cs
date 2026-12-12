using System;
using System.Net.NetworkInformation;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001EB RID: 491
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeCloseIcmpHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E1 RID: 4833 RVA: 0x00063E25 File Offset: 0x00062025
		private SafeCloseIcmpHandle()
			: base(true)
		{
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00063E2E File Offset: 0x0006202E
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			return UnsafeNetInfoNativeMethods.IcmpCloseHandle(this.handle);
		}
	}
}
