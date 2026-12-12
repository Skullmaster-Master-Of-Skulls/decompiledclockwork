using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F6 RID: 502
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeCertChainList : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600130A RID: 4874 RVA: 0x00064300 File Offset: 0x00062500
		internal SafeFreeCertChainList()
			: base(true)
		{
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0006430C File Offset: 0x0006250C
		public override string ToString()
		{
			return "0x" + base.DangerousGetHandle().ToString("x");
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00064336 File Offset: 0x00062536
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandles.CertFreeCertificateChainList(this.handle);
			return true;
		}
	}
}
