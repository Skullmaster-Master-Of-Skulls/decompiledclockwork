using System;

namespace System.Web.Caching
{
	/// <summary>Specifies the reason that a cached item is being removed from the <see cref="T:System.Web.Caching.Cache" /> object.</summary>
	// Token: 0x0200087A RID: 2170
	public enum CacheItemUpdateReason
	{
		/// <summary>Specifies that the item is being removed from the cache because the absolute or sliding expiration interval expired.</summary>
		// Token: 0x0400349A RID: 13466
		Expired = 1,
		/// <summary>Specifies that the item is being removed from the cache because the associated <see cref="T:System.Web.Caching.CacheDependency" /> object changed.</summary>
		// Token: 0x0400349B RID: 13467
		DependencyChanged
	}
}
