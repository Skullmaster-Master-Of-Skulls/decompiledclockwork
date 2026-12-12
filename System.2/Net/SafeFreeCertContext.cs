using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F8 RID: 504
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeCertContext : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001313 RID: 4883 RVA: 0x00064588 File Offset: 0x00062788
		internal SafeFreeCertContext()
			: base(true)
		{
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00064591 File Offset: 0x00062791
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void Set(IntPtr value)
		{
			this.handle = value;
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0006459A File Offset: 0x0006279A
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandles.CertFreeCertificateContext(this.handle);
			return true;
		}

		// Token: 0x04001534 RID: 5428
		private const string CRYPT32 = "crypt32.dll";

		// Token: 0x04001535 RID: 5429
		private const string ADVAPI32 = "advapi32.dll";

		// Token: 0x04001536 RID: 5430
		private const uint CRYPT_ACQUIRE_SILENT_FLAG = 64U;
	}
}
