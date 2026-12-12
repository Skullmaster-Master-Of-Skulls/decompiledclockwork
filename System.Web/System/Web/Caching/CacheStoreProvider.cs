using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration.Provider;

namespace System.Web.Caching
{
	/// <summary>Provides the base interface required of any cache store that wants to be plugged in as the default object cache implementation used by <see cref="T:System.Runtime.Caching.MemoryCache" />.</summary>
	// Token: 0x02000875 RID: 2165
	public abstract class CacheStoreProvider : ProviderBase, IDisposable
	{
		/// <summary>Gets the number of items stored in the cache.</summary>
		/// <returns>The number of items stored in the cache.</returns>
		// Token: 0x17001C91 RID: 7313
		// (get) Token: 0x060065F8 RID: 26104
		public abstract long ItemCount { get; }

		/// <summary>Gets the approximate size in bytes of the cache.</summary>
		/// <returns>The approximate size in bytes of the cache.</returns>
		// Token: 0x17001C92 RID: 7314
		// (get) Token: 0x060065F9 RID: 26105
		public abstract long SizeInBytes { get; }

		/// <summary>Initializes the named cache.</summary>
		/// <param name="name">The name to use to look up configuration information.</param>
		/// <param name="config">A collection of name/value pairs of configuration information to use for configuring the cache.
		/// </param>
		// Token: 0x060065FA RID: 26106
		public new abstract void Initialize(string name, NameValueCollection config);

		/// <summary>Adds the specified item to the cache with options.</summary>
		/// <param name="key">The key used to reference the item.</param>
		/// <param name="item">The item to be added to the cache.</param>
		/// <param name="options">The cache options.</param>
		/// <returns>The object that was added to the cache.</returns>
		// Token: 0x060065FB RID: 26107
		public abstract object Add(string key, object item, CacheInsertOptions options);

		/// <summary>Retrieves the specified item from the cache if it exists.</summary>
		/// <param name="key">The key.</param>
		/// <returns>The specified item from the cache if it exists; otherwise <see langword="null" />.</returns>
		// Token: 0x060065FC RID: 26108
		public abstract object Get(string key);

		/// <summary>Inserts an object and dependencies into the cache.</summary>
		/// <param name="key">The key that is used to reference the object.</param>
		/// <param name="item">The item to insert into the cache.</param>
		/// <param name="options">The cache options.</param>
		// Token: 0x060065FD RID: 26109
		public abstract void Insert(string key, object item, CacheInsertOptions options);

		/// <summary>Removes the item from the cache.</summary>
		/// <param name="key">The identifier for the cache item.</param>
		/// <returns>The item if it exits; otherwise <see langword="null" />.</returns>
		// Token: 0x060065FE RID: 26110
		public abstract object Remove(string key);

		/// <summary>Removes the specified item from the cache if it exists.</summary>
		/// <param name="key">The identifier for the cache item to remove.</param>
		/// <param name="reason">The reason the item was removed.</param>
		/// <returns>The removed item.</returns>
		// Token: 0x060065FF RID: 26111
		public abstract object Remove(string key, CacheItemRemovedReason reason);

		/// <summary>Removes a specified percentage of cache entries.</summary>
		/// <param name="percent">The percentage of total cache entries to remove.</param>
		/// <returns>The specified percentage of cache entries removed from the cache.</returns>
		// Token: 0x06006600 RID: 26112
		public abstract long Trim(int percent);

		/// <summary>Adds a dependant entity to the cache.</summary>
		/// <param name="key">The key.</param>
		/// <param name="dependency">The dependant item.</param>
		/// <param name="utcLastUpdated" />
		/// <returns>The time the parent entry was created, if it exits; otherwise <see cref="T:System.DateTime" /><see cref="F:System.DateTime.MinValue" />.</returns>
		// Token: 0x06006601 RID: 26113
		public abstract bool AddDependent(string key, CacheDependency dependency, out DateTime utcLastUpdated);

		/// <summary>Removes the specified dependency.</summary>
		/// <param name="key">The key.</param>
		/// <param name="dependency">The dependency.</param>
		// Token: 0x06006602 RID: 26114
		public abstract void RemoveDependent(string key, CacheDependency dependency);

		/// <summary>Releases all resources that are used by the current instance of the cache object.</summary>
		// Token: 0x06006603 RID: 26115
		public abstract void Dispose();

		/// <summary>Retrieves a dictionary enumerator used to iterate through the key settings and their values contained in the cache.
		/// </summary>
		/// <returns>A dictionary enumerator used to iterate through the key settings and their values contained in the cache.
		/// </returns>
		// Token: 0x06006604 RID: 26116
		public abstract IDictionaryEnumerator GetEnumerator();
	}
}
