using System;

namespace System.Web
{
	/// <summary>Provides enumerated values that are used to set revalidation-specific <see langword="Cache-Control" /> HTTP headers.</summary>
	// Token: 0x02000084 RID: 132
	public enum HttpCacheRevalidation
	{
		/// <summary>Sets the HTTP header to <see langword="Cache-Control: must-revalidate" />.</summary>
		// Token: 0x040002B6 RID: 694
		AllCaches = 1,
		/// <summary>Sets the HTTP header to <see langword="Cache-Control: proxy-revalidate" />.</summary>
		// Token: 0x040002B7 RID: 695
		ProxyCaches,
		/// <summary>If this value is set, no cache-revalidation directive is sent. The default value. </summary>
		// Token: 0x040002B8 RID: 696
		None
	}
}
