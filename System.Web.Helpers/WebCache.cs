using System;
using System.Globalization;
using System.Runtime.Caching;
using System.Runtime.CompilerServices;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Helpers
{
	/// <summary>Provides a cache to store frequently accessed data.</summary>
	// Token: 0x02000016 RID: 22
	public static class WebCache
	{
		/// <summary>Inserts an item into the <see cref="T:System.Web.Helpers.WebCache" /> object.</summary>
		/// <param name="key">The identifier for the cache item.</param>
		/// <param name="value">The data to insert into the cache.</param>
		/// <param name="minutesToCache">Optional. The number of minutes to keep an item in the cache. The default is 20.</param>
		/// <param name="slidingExpiration">Optional. true to indicate that the cache item expiration is reset each time the item is accessed, or false to indicate that the expiration is based the absolute time since the item was added to the cache. The default is true. In that case, if you also use the default value for the <paramref name="minutesToCache" /> parameter, a cached item expires 20 minutes after it was last accessed.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of <paramref name="minutesToCache" /> is less than or equal to zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Sliding expiration is enabled and the value of <paramref name="minutesToCache" /> is greater than a year.</exception>
		// Token: 0x060000F4 RID: 244 RVA: 0x0000545C File Offset: 0x0000365C
		public static void Set(string key, object value, int minutesToCache = 20, bool slidingExpiration = true)
		{
			if (minutesToCache <= 0)
			{
				throw new ArgumentOutOfRangeException("minutesToCache", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_GreaterThan, new object[] { 0 }));
			}
			if (slidingExpiration && minutesToCache > 525600)
			{
				throw new ArgumentOutOfRangeException("minutesToCache", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_LessThanOrEqualTo, new object[] { 525600 }));
			}
			CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
			TimeSpan timeSpan = new TimeSpan(0, minutesToCache, 0);
			if (slidingExpiration)
			{
				cacheItemPolicy.SlidingExpiration = timeSpan;
			}
			else
			{
				cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.Now.AddMinutes((double)minutesToCache);
			}
			MemoryCache.Default.Set(key, value, cacheItemPolicy, null);
		}

		/// <summary>Retrieves the specified item from the <see cref="T:System.Web.Helpers.WebCache" /> object.</summary>
		/// <returns>The item retrieved from the cache, or null if the item is not found.</returns>
		/// <param name="key">The identifier for the cache item to retrieve.</param>
		// Token: 0x060000F5 RID: 245 RVA: 0x00005512 File Offset: 0x00003712
		[return: Dynamic]
		public static dynamic Get(string key)
		{
			return MemoryCache.Default.Get(key, null);
		}

		/// <summary>Removes the specified item from the <see cref="T:System.Web.Helpers.WebCache" /> object.</summary>
		/// <returns>The item removed from the <see cref="T:System.Web.Helpers.WebCache" /> object. If the item is not found, returns null.</returns>
		/// <param name="key">The identifier for the cache item to remove.</param>
		// Token: 0x060000F6 RID: 246 RVA: 0x00005520 File Offset: 0x00003720
		[return: Dynamic]
		public static dynamic Remove(string key)
		{
			return MemoryCache.Default.Remove(key, null);
		}
	}
}
