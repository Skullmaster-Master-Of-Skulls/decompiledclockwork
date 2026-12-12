using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F2 RID: 498
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeGlobalFree : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012F6 RID: 4854 RVA: 0x000640BC File Offset: 0x000622BC
		private SafeGlobalFree()
			: base(true)
		{
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000640C5 File Offset: 0x000622C5
		private SafeGlobalFree(bool ownsHandle)
			: base(ownsHandle)
		{
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000640CE File Offset: 0x000622CE
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.GlobalFree(this.handle) == IntPtr.Zero;
		}
	}
}
