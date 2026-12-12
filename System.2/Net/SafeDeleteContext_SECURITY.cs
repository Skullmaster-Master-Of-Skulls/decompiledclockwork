using System;
using System.Security;

namespace System.Net
{
	// Token: 0x020001FE RID: 510
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeDeleteContext_SECURITY : SafeDeleteContext
	{
		// Token: 0x0600132F RID: 4911 RVA: 0x000658D9 File Offset: 0x00063AD9
		internal SafeDeleteContext_SECURITY()
		{
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x000658E1 File Offset: 0x00063AE1
		protected override bool ReleaseHandle()
		{
			if (this._EffectiveCredential != null)
			{
				this._EffectiveCredential.DangerousRelease();
			}
			return UnsafeNclNativeMethods.SafeNetHandles_SECURITY.DeleteSecurityContext(ref this._handle) == 0;
		}
	}
}
