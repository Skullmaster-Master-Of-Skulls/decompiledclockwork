using System;

namespace Microsoft.Web.Services3.Messaging.Framing
{
	// Token: 0x02000092 RID: 146
	[Flags]
	public enum FramingTypeFormat
	{
		// Token: 0x0400048F RID: 1167
		Unchanged = 0,
		// Token: 0x04000490 RID: 1168
		MediaType = 16,
		// Token: 0x04000491 RID: 1169
		AbsoluteUri = 32,
		// Token: 0x04000492 RID: 1170
		Unknown = 48,
		// Token: 0x04000493 RID: 1171
		None = 64
	}
}
