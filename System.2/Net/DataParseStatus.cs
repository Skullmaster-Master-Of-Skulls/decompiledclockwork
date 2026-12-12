using System;

namespace System.Net
{
	// Token: 0x0200019C RID: 412
	internal enum DataParseStatus
	{
		// Token: 0x04001302 RID: 4866
		NeedMoreData,
		// Token: 0x04001303 RID: 4867
		ContinueParsing,
		// Token: 0x04001304 RID: 4868
		Done,
		// Token: 0x04001305 RID: 4869
		Invalid,
		// Token: 0x04001306 RID: 4870
		DataTooBig
	}
}
