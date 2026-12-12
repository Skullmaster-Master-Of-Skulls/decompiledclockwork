using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E5 RID: 229
	internal interface IMimePartProvider
	{
		// Token: 0x06000747 RID: 1863
		MimePart GetStartPart();

		// Token: 0x06000748 RID: 1864
		MimePart GetMimePartForContentId(string cid);

		// Token: 0x06000749 RID: 1865
		void Close(bool saveUnreadToMemory);
	}
}
