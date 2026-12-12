using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F0 RID: 752
	[SuppressUnmanagedCodeSecurity]
	internal class SafeFreeMibTable : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001A55 RID: 6741 RVA: 0x0007FC2C File Offset: 0x0007DE2C
		public SafeFreeMibTable()
			: base(true)
		{
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0007FC35 File Offset: 0x0007DE35
		protected override bool ReleaseHandle()
		{
			UnsafeNetInfoNativeMethods.FreeMibTable(this.handle);
			this.handle = IntPtr.Zero;
			return true;
		}
	}
}
