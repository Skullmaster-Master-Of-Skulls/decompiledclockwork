using System;

namespace System.Web
{
	/// <summary>Provides enumerated values that indicate cache validation status.</summary>
	// Token: 0x02000086 RID: 134
	public enum HttpValidationStatus
	{
		/// <summary>Indicates that the cache is invalid. The item is evicted from the cache and the request is handled as a cache miss. </summary>
		// Token: 0x040002BD RID: 701
		Invalid = 1,
		/// <summary>Indicates that the request is treated as a cache miss and the page is executed. The cache is not invalidated. </summary>
		// Token: 0x040002BE RID: 702
		IgnoreThisRequest,
		/// <summary>Indicates that the cache is valid. </summary>
		// Token: 0x040002BF RID: 703
		Valid
	}
}
