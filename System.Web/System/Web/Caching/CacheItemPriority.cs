using System;

namespace System.Web.Caching
{
	/// <summary>Specifies the relative priority of items stored in the <see cref="T:System.Web.Caching.Cache" /> object.</summary>
	// Token: 0x02000878 RID: 2168
	public enum CacheItemPriority
	{
		/// <summary>Cache items with this priority level are the most likely to be deleted from the cache as the server frees system memory.</summary>
		// Token: 0x0400348D RID: 13453
		Low = 1,
		/// <summary>Cache items with this priority level are more likely to be deleted from the cache as the server frees system memory than items assigned a <see cref="F:System.Web.Caching.CacheItemPriority.Normal" /> priority.</summary>
		// Token: 0x0400348E RID: 13454
		BelowNormal,
		/// <summary>Cache items with this priority level are likely to be deleted from the cache as the server frees system memory only after those items with <see cref="F:System.Web.Caching.CacheItemPriority.Low" /> or <see cref="F:System.Web.Caching.CacheItemPriority.BelowNormal" /> priority. This is the default.</summary>
		// Token: 0x0400348F RID: 13455
		Normal,
		/// <summary>Cache items with this priority level are less likely to be deleted as the server frees system memory than those assigned a <see cref="F:System.Web.Caching.CacheItemPriority.Normal" /> priority.</summary>
		// Token: 0x04003490 RID: 13456
		AboveNormal,
		/// <summary>Cache items with this priority level are the least likely to be deleted from the cache as the server frees system memory.</summary>
		// Token: 0x04003491 RID: 13457
		High,
		/// <summary>The cache items with this priority level will not be automatically deleted from the cache as the server frees system memory. However, items with this priority level are removed along with other items according to the item's absolute or sliding expiration time. </summary>
		// Token: 0x04003492 RID: 13458
		NotRemovable,
		/// <summary>The default value for a cached item's priority is <see cref="F:System.Web.Caching.CacheItemPriority.Normal" />.</summary>
		// Token: 0x04003493 RID: 13459
		Default = 3
	}
}
