using System;

namespace System.Net
{
	// Token: 0x020001B0 RID: 432
	internal enum FtpLoginState : byte
	{
		// Token: 0x040013DC RID: 5084
		NotLoggedIn,
		// Token: 0x040013DD RID: 5085
		LoggedIn,
		// Token: 0x040013DE RID: 5086
		LoggedInButNeedsRelogin,
		// Token: 0x040013DF RID: 5087
		ReloginFailed
	}
}
