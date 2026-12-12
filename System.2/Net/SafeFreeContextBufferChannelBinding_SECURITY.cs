using System;
using System.Security;

namespace System.Net
{
	// Token: 0x02000204 RID: 516
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeContextBufferChannelBinding_SECURITY : SafeFreeContextBufferChannelBinding
	{
		// Token: 0x06001352 RID: 4946 RVA: 0x00065DE0 File Offset: 0x00063FE0
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles_SECURITY.FreeContextBuffer(this.handle) == 0;
		}
	}
}
