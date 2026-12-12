using System;

namespace System.Net
{
	// Token: 0x020001C4 RID: 452
	internal static class GlobalSSPI
	{
		// Token: 0x04001463 RID: 5219
		internal static SSPIInterface SSPIAuth = new SSPIAuthType();

		// Token: 0x04001464 RID: 5220
		internal static SSPIInterface SSPISecureChannel = new SSPISecureChannelType();
	}
}
