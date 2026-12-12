using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002EF RID: 751
	[SuppressUnmanagedCodeSecurity]
	internal class SafeCancelMibChangeNotify : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001A53 RID: 6739 RVA: 0x0007FBF8 File Offset: 0x0007DDF8
		public SafeCancelMibChangeNotify()
			: base(true)
		{
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x0007FC04 File Offset: 0x0007DE04
		protected override bool ReleaseHandle()
		{
			uint num = UnsafeNetInfoNativeMethods.CancelMibChangeNotify2(this.handle);
			this.handle = IntPtr.Zero;
			return num == 0U;
		}
	}
}
