using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x020002E8 RID: 744
	[Serializable]
	internal class PartialCachingCacheEntry
	{
		// Token: 0x04001C4F RID: 7247
		internal Guid _cachedVaryId;

		// Token: 0x04001C50 RID: 7248
		internal string _dependenciesKey;

		// Token: 0x04001C51 RID: 7249
		internal string[] _dependencies;

		// Token: 0x04001C52 RID: 7250
		internal string OutputString;

		// Token: 0x04001C53 RID: 7251
		internal string CssStyleString;

		// Token: 0x04001C54 RID: 7252
		internal ArrayList RegisteredClientCalls;
	}
}
