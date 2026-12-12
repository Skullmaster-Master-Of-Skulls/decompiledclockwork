using System;
using System.Security;

namespace System.Net
{
	// Token: 0x020001F0 RID: 496
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeContextBuffer_SECURITY : SafeFreeContextBuffer
	{
		// Token: 0x060012EF RID: 4847 RVA: 0x0006403C File Offset: 0x0006223C
		internal SafeFreeContextBuffer_SECURITY()
		{
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00064044 File Offset: 0x00062244
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles_SECURITY.FreeContextBuffer(this.handle) == 0;
		}
	}
}
