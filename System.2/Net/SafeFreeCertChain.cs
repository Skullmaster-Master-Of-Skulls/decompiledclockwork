using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F5 RID: 501
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeCertChain : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001306 RID: 4870 RVA: 0x000642A5 File Offset: 0x000624A5
		internal SafeFreeCertChain(IntPtr handle)
			: base(false)
		{
			base.SetHandle(handle);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000642B5 File Offset: 0x000624B5
		internal SafeFreeCertChain(IntPtr handle, bool ownsHandle)
			: base(ownsHandle)
		{
			base.SetHandle(handle);
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x000642C8 File Offset: 0x000624C8
		public override string ToString()
		{
			return "0x" + base.DangerousGetHandle().ToString("x");
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x000642F2 File Offset: 0x000624F2
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandles.CertFreeCertificateChain(this.handle);
			return true;
		}
	}
}
