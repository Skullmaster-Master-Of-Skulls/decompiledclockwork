using System;

namespace System.Net
{
	// Token: 0x0200019B RID: 411
	internal enum ReadState
	{
		// Token: 0x040012FD RID: 4861
		Start,
		// Token: 0x040012FE RID: 4862
		StatusLine,
		// Token: 0x040012FF RID: 4863
		Headers,
		// Token: 0x04001300 RID: 4864
		Data
	}
}
