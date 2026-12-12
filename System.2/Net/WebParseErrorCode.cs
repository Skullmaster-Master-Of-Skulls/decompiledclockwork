using System;

namespace System.Net
{
	// Token: 0x0200019F RID: 415
	internal enum WebParseErrorCode
	{
		// Token: 0x04001312 RID: 4882
		Generic,
		// Token: 0x04001313 RID: 4883
		InvalidHeaderName,
		// Token: 0x04001314 RID: 4884
		InvalidContentLength,
		// Token: 0x04001315 RID: 4885
		IncompleteHeaderLine,
		// Token: 0x04001316 RID: 4886
		CrLfError,
		// Token: 0x04001317 RID: 4887
		InvalidChunkFormat,
		// Token: 0x04001318 RID: 4888
		UnexpectedServerResponse
	}
}
