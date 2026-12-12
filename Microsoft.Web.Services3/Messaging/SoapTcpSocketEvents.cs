using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000CB RID: 203
	[Flags]
	internal enum SoapTcpSocketEvents
	{
		// Token: 0x04000518 RID: 1304
		NONE = 0,
		// Token: 0x04000519 RID: 1305
		FD_READ = 1,
		// Token: 0x0400051A RID: 1306
		FD_WRITE = 2,
		// Token: 0x0400051B RID: 1307
		FD_OOB = 4,
		// Token: 0x0400051C RID: 1308
		FD_ACCEPT = 8,
		// Token: 0x0400051D RID: 1309
		FD_CONNECT = 16,
		// Token: 0x0400051E RID: 1310
		FD_CLOSE = 32
	}
}
