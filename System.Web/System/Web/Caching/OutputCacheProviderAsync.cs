using System;
using System.Threading.Tasks;

namespace System.Web.Caching
{
	/// <summary>Provides an asynchronous <see cref="T:System.Web.Caching.OutputCacheProvider" /> class.</summary>
	// Token: 0x02000889 RID: 2185
	public abstract class OutputCacheProviderAsync : OutputCacheProvider
	{
		/// <summary>Asynchronously returns a reference to the specified entry in the output cache.
		/// </summary>
		/// <param name="key">
		/// A unique identifier for a cached entry in the output cache. 
		/// </param>
		/// <returns>
		/// The <paramref name="key" /> value that identifies the specified entry in the cache, or <see langword="null" /> if the specified entry is not in the cache.</returns>
		// Token: 0x060066CE RID: 26318
		public abstract Task<object> GetAsync(string key);

		/// <summary>Asynchronously inserts the specified entry into the output cache. 
		/// </summary>
		/// <param name="key">
		/// A unique identifier for entry.
		/// </param>
		/// <param name="entry">
		/// The content to add to the output cache.
		/// </param>
		/// <param name="utcExpiry">
		/// The time and date on which the cached entry expires.
		/// </param>
		/// <returns>
		///  The specified entry. 
		/// </returns>
		// Token: 0x060066CF RID: 26319
		public abstract Task<object> AddAsync(string key, object entry, DateTime utcExpiry);

		/// <summary>Asynchronously Inserts the specified entry into the output cache, overwriting the entry if it is already cached.</summary>
		/// <param name="key">A unique identifier for <paramref name="entry" /></param>
		/// <param name="entry">The content to add to the output cache.</param>
		/// <param name="utcExpiry">The time and date on which the cached <paramref name="entry" /> expires.</param>
		/// <returns>The status of the operation.</returns>
		// Token: 0x060066D0 RID: 26320
		public abstract Task SetAsync(string key, object entry, DateTime utcExpiry);

		/// <summary>Asynchronously removes the specified entry from the output cache.</summary>
		/// <param name="key">The unique identifier for the entry to remove from the output cache. </param>
		/// <returns>The status of the operation. </returns>
		// Token: 0x060066D1 RID: 26321
		public abstract Task RemoveAsync(string key);
	}
}
