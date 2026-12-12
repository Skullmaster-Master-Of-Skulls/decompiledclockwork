using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Caching
{
	/// <summary>Implements the cache for a Web application. This class cannot be inherited.</summary>
	// Token: 0x0200087B RID: 2171
	public sealed class Cache : IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.Cache" /> class.</summary>
		// Token: 0x0600660E RID: 26126 RVA: 0x000030B5 File Offset: 0x000012B5
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public Cache()
		{
		}

		// Token: 0x0600660F RID: 26127 RVA: 0x000030B5 File Offset: 0x000012B5
		internal Cache(int dummy)
		{
		}

		/// <summary>Gets the number of items stored in the cache.</summary>
		/// <returns>The number of items stored in the cache.</returns>
		// Token: 0x17001C93 RID: 7315
		// (get) Token: 0x06006610 RID: 26128 RVA: 0x0016741C File Offset: 0x0016561C
		public int Count
		{
			get
			{
				return Convert.ToInt32(this.ObjectCache.ItemCount);
			}
		}

		// Token: 0x06006611 RID: 26129 RVA: 0x00167430 File Offset: 0x00165630
		internal CacheStoreProvider GetInternalCache(bool createIfDoesNotExist)
		{
			if (Cache._internalCache == null && createIfDoesNotExist)
			{
				lock (this)
				{
					if (Cache._internalCache == null)
					{
						NameValueCollection cacheStoreProviderSettings = HostingEnvironment.CacheStoreProviderSettings;
						if (cacheStoreProviderSettings != null)
						{
							string text = cacheStoreProviderSettings["name"];
							cacheStoreProviderSettings["isPublic"] = "false";
							Cache._internalCache = (CacheStoreProvider)ProvidersHelper.InstantiateProvider(cacheStoreProviderSettings, typeof(CacheStoreProvider));
							Cache._internalCache.Initialize(text, cacheStoreProviderSettings);
						}
						else
						{
							if (Cache._objectCache is AspNetCache)
							{
								Cache._internalCache = new AspNetCache((AspNetCache)Cache._objectCache, false);
							}
							else
							{
								Cache._internalCache = new AspNetCache(false);
							}
							Cache._internalCache.Initialize(null, new NameValueCollection());
						}
					}
				}
			}
			return Cache._internalCache;
		}

		// Token: 0x06006612 RID: 26130 RVA: 0x00167510 File Offset: 0x00165710
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal CacheStoreProvider GetObjectCache(bool createIfDoesNotExist)
		{
			if (Cache._objectCache == null && createIfDoesNotExist)
			{
				lock (this)
				{
					if (Cache._objectCache == null)
					{
						NameValueCollection cacheStoreProviderSettings = HostingEnvironment.CacheStoreProviderSettings;
						if (cacheStoreProviderSettings != null)
						{
							string text = cacheStoreProviderSettings["name"];
							cacheStoreProviderSettings["isPublic"] = "true";
							Cache._objectCache = (CacheStoreProvider)ProvidersHelper.InstantiateProvider(cacheStoreProviderSettings, typeof(CacheStoreProvider));
							Cache._objectCache.Initialize(text, cacheStoreProviderSettings);
						}
						else
						{
							if (Cache._internalCache is AspNetCache)
							{
								Cache._objectCache = new AspNetCache((AspNetCache)Cache._internalCache, true);
							}
							else
							{
								Cache._objectCache = new AspNetCache(true);
							}
							Cache._objectCache.Initialize(null, new NameValueCollection());
						}
					}
				}
			}
			return Cache._objectCache;
		}

		// Token: 0x17001C94 RID: 7316
		// (get) Token: 0x06006613 RID: 26131 RVA: 0x001675F0 File Offset: 0x001657F0
		internal CacheStoreProvider InternalCache
		{
			get
			{
				return this.GetInternalCache(true);
			}
		}

		// Token: 0x17001C95 RID: 7317
		// (get) Token: 0x06006614 RID: 26132 RVA: 0x001675F9 File Offset: 0x001657F9
		internal CacheStoreProvider ObjectCache
		{
			get
			{
				return this.GetObjectCache(true);
			}
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Web.Caching.Cache" /> object collection.</summary>
		/// <returns>An enumerator that can iterate through the <see cref="T:System.Web.Caching.Cache" /> object collection.</returns>
		// Token: 0x06006615 RID: 26133 RVA: 0x00167602 File Offset: 0x00165802
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.ObjectCache.GetEnumerator();
		}

		/// <summary>Retrieves a dictionary enumerator used to iterate through the key settings and their values contained in the cache.</summary>
		/// <returns>An enumerator to iterate through the <see cref="T:System.Web.Caching.Cache" /> object.</returns>
		// Token: 0x06006616 RID: 26134 RVA: 0x00167602 File Offset: 0x00165802
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.ObjectCache.GetEnumerator();
		}

		/// <summary>Gets or sets the cache item at the specified key.</summary>
		/// <param name="key">A <see cref="T:System.String" /> object that represents the key for the cache item.</param>
		/// <returns>The specified cache item.</returns>
		// Token: 0x17001C96 RID: 7318
		public object this[string key]
		{
			get
			{
				return this.Get(key);
			}
			set
			{
				this.Insert(key, value);
			}
		}

		/// <summary>Retrieves the specified item from the <see cref="T:System.Web.Caching.Cache" /> object.</summary>
		/// <param name="key">The identifier for the cache item to retrieve.</param>
		/// <returns>The retrieved cache item, or <see langword="null" /> if the key is not found.</returns>
		// Token: 0x06006619 RID: 26137 RVA: 0x00167622 File Offset: 0x00165822
		public object Get(string key)
		{
			return this.ObjectCache.Get(key);
		}

		/// <summary>Inserts an item into the <see cref="T:System.Web.Caching.Cache" /> object with a cache key to reference its location, using default values provided by the <see cref="T:System.Web.Caching.CacheItemPriority" /> enumeration.</summary>
		/// <param name="key">The cache key used to reference the item. </param>
		/// <param name="value">The object to be inserted into the cache.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> or <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600661A RID: 26138 RVA: 0x00167630 File Offset: 0x00165830
		public void Insert(string key, object value)
		{
			this.ObjectCache.Insert(key, value, null);
		}

		/// <summary>Inserts an object into the <see cref="T:System.Web.Caching.Cache" /> that has file or key dependencies.</summary>
		/// <param name="key">The cache key used to identify the item.</param>
		/// <param name="value">The object to be inserted in the cache.</param>
		/// <param name="dependencies">The file or cache key dependencies for the inserted object. When any dependency changes, the object becomes invalid and is removed from the cache. If there are no dependencies, this parameter contains <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> or <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600661B RID: 26139 RVA: 0x00167640 File Offset: 0x00165840
		public void Insert(string key, object value, CacheDependency dependencies)
		{
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies
			});
		}

		/// <summary>Inserts an object into the <see cref="T:System.Web.Caching.Cache" /> with dependencies and expiration policies.</summary>
		/// <param name="key">The cache key used to reference the object. </param>
		/// <param name="value">The object to be inserted in the cache. </param>
		/// <param name="dependencies">The file or cache key dependencies for the inserted object. When any dependency changes, the object becomes invalid and is removed from the cache. If there are no dependencies, this parameter contains <see langword="null" />.</param>
		/// <param name="absoluteExpiration">The time at which the inserted object expires and is removed from the cache. To avoid possible issues with local time such as changes from standard time to daylight saving time, use <see cref="P:System.DateTime.UtcNow" /> rather than <see cref="P:System.DateTime.Now" /> for this parameter value. If you are using absolute expiration, the <paramref name="slidingExpiration" /> parameter must be <see cref="F:System.Web.Caching.Cache.NoSlidingExpiration" />.</param>
		/// <param name="slidingExpiration">The interval between the time the inserted object is last accessed and the time at which that object expires. If this value is the equivalent of 20 minutes, the object will expire and be removed from the cache 20 minutes after it was last accessed. If you are using sliding expiration, the <paramref name="absoluteExpiration" /> parameter must be <see cref="F:System.Web.Caching.Cache.NoAbsoluteExpiration" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> or <paramref name="value" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">You set the <paramref name="slidingExpiration" /> parameter to less than <see langword="TimeSpan.Zero" /> or the equivalent of more than one year.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="absoluteExpiration" /> and <paramref name="slidingExpiration" /> parameters are both set for the item you are trying to add to the <see langword="Cache" />.</exception>
		// Token: 0x0600661C RID: 26140 RVA: 0x0016765C File Offset: 0x0016585C
		public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = dateTime,
				SlidingExpiration = slidingExpiration
			});
		}

		/// <summary>Inserts an object into the <see cref="T:System.Web.Caching.Cache" /> object with dependencies, expiration and priority policies, and a delegate you can use to notify your application when the inserted item is removed from the <see langword="Cache" />.</summary>
		/// <param name="key">The cache key used to reference the object.</param>
		/// <param name="value">The object to be inserted in the cache.</param>
		/// <param name="dependencies">The file or cache key dependencies for the item. When any dependency changes, the object becomes invalid and is removed from the cache. If there are no dependencies, this parameter contains <see langword="null" />.</param>
		/// <param name="absoluteExpiration">The time at which the inserted object expires and is removed from the cache. To avoid possible issues with local time such as changes from standard time to daylight saving time, use <see cref="P:System.DateTime.UtcNow" /> rather than <see cref="P:System.DateTime.Now" /> for this parameter value. If you are using absolute expiration, the <paramref name="slidingExpiration" /> parameter must be <see cref="F:System.Web.Caching.Cache.NoSlidingExpiration" />.</param>
		/// <param name="slidingExpiration">The interval between the time the inserted object was last accessed and the time at which that object expires. If this value is the equivalent of 20 minutes, the object will expire and be removed from the cache 20 minutes after it was last accessed. If you are using sliding expiration, the <paramref name="absoluteExpiration" /> parameter must be <see cref="F:System.Web.Caching.Cache.NoAbsoluteExpiration" />.</param>
		/// <param name="priority">The cost of the object relative to other items stored in the cache, as expressed by the <see cref="T:System.Web.Caching.CacheItemPriority" /> enumeration. This value is used by the cache when it evicts objects; objects with a lower cost are removed from the cache before objects with a higher cost.</param>
		/// <param name="onRemoveCallback">A delegate that, if provided, will be called when an object is removed from the cache. You can use this to notify applications when their objects are deleted from the cache.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> or <paramref name="value" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">You set the <paramref name="slidingExpiration" /> parameter to less than <see langword="TimeSpan.Zero" /> or the equivalent of more than one year.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="absoluteExpiration" /> and <paramref name="slidingExpiration" /> parameters are both set for the item you are trying to add to the <see langword="Cache" />.</exception>
		// Token: 0x0600661D RID: 26141 RVA: 0x0016769C File Offset: 0x0016589C
		public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemPriority priority, CacheItemRemovedCallback onRemoveCallback)
		{
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = dateTime,
				SlidingExpiration = slidingExpiration,
				Priority = priority,
				OnRemovedCallback = onRemoveCallback
			});
		}

		/// <summary>Inserts an object into the <see cref="T:System.Web.Caching.Cache" /> object together with dependencies, expiration policies, and a delegate that you can use to notify the application before the item is removed from the cache.</summary>
		/// <param name="key">The cache key that is used to reference the object.</param>
		/// <param name="value">The object to insert into the cache.</param>
		/// <param name="dependencies">The file or cache key dependencies for the item. When any dependency changes, the object becomes invalid and is removed from the cache. If there are no dependencies, this parameter contains <see langword="null" />.</param>
		/// <param name="absoluteExpiration">The time at which the inserted object expires and is removed from the cache. To avoid possible issues with local time such as changes from standard time to daylight saving time, use <see cref="P:System.DateTime.UtcNow" /> instead of <see cref="P:System.DateTime.Now" /> for this parameter value. If you are using absolute expiration, the <paramref name="slidingExpiration" /> parameter must be set to <see cref="F:System.Web.Caching.Cache.NoSlidingExpiration" />.</param>
		/// <param name="slidingExpiration">The interval between the time that the cached object was last accessed and the time at which that object expires. If this value is the equivalent of 20 minutes, the object will expire and be removed from the cache 20 minutes after it was last accessed. If you are using sliding expiration, the <paramref name="absoluteExpiration" /> parameter must be set to <see cref="F:System.Web.Caching.Cache.NoAbsoluteExpiration" />.</param>
		/// <param name="onUpdateCallback">A delegate that will be called before the object is removed from the cache. You can use this to update the cached item and ensure that it is not removed from the cache.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" />, <paramref name="value" />, or <paramref name="onUpdateCallback" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">You set the <paramref name="slidingExpiration" /> parameter to less than <see langword="TimeSpan.Zero" /> or the equivalent of more than one year.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="absoluteExpiration" /> and <paramref name="slidingExpiration" /> parameters are both set for the item you are trying to add to the <see langword="Cache" />.-or-The <paramref name="dependencies" /> parameter is <see langword="null" />, and the <paramref name="absoluteExpiration" /> parameter is set to <see cref="F:System.Web.Caching.Cache.NoAbsoluteExpiration" />, and the <paramref name="slidingExpiration" /> parameter is set to <see cref="F:System.Web.Caching.Cache.NoSlidingExpiration" />.</exception>
		// Token: 0x0600661E RID: 26142 RVA: 0x001676EC File Offset: 0x001658EC
		public void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemUpdateCallback onUpdateCallback)
		{
			if (dependencies == null && absoluteExpiration == Cache.NoAbsoluteExpiration && slidingExpiration == Cache.NoSlidingExpiration)
			{
				throw new ArgumentException(SR.GetString("Invalid_Parameters_To_Insert"));
			}
			if (onUpdateCallback == null)
			{
				throw new ArgumentNullException("onUpdateCallback");
			}
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			this.ObjectCache.Insert(key, value, new CacheInsertOptions
			{
				Priority = CacheItemPriority.NotRemovable
			});
			string[] array = new string[] { key };
			CacheDependency cacheDependency = new CacheDependency(null, array);
			if (dependencies == null)
			{
				dependencies = cacheDependency;
			}
			else
			{
				AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
				aggregateCacheDependency.Add(new CacheDependency[] { dependencies, cacheDependency });
				dependencies = aggregateCacheDependency;
			}
			HttpRuntime.Cache.InternalCache.Insert("w" + key, new Cache.SentinelEntry(key, cacheDependency, onUpdateCallback), new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = dateTime,
				SlidingExpiration = slidingExpiration,
				Priority = CacheItemPriority.NotRemovable,
				OnRemovedCallback = Cache.s_sentinelRemovedCallback
			});
		}

		/// <summary>Adds the specified item to the <see cref="T:System.Web.Caching.Cache" /> object with dependencies, expiration and priority policies, and a delegate you can use to notify your application when the inserted item is removed from the <see langword="Cache" />.</summary>
		/// <param name="key">The cache key used to reference the item. </param>
		/// <param name="value">The item to be added to the cache. </param>
		/// <param name="dependencies">The file or cache key dependencies for the item. When any dependency changes, the object becomes invalid and is removed from the cache. If there are no dependencies, this parameter contains <see langword="null" />.</param>
		/// <param name="absoluteExpiration">The time at which the added object expires and is removed from the cache. If you are using sliding expiration, the <paramref name="absoluteExpiration" /> parameter must be <see cref="F:System.Web.Caching.Cache.NoAbsoluteExpiration" />.</param>
		/// <param name="slidingExpiration">The interval between the time the added object was last accessed and the time at which that object expires. If this value is the equivalent of 20 minutes, the object expires and is removed from the cache 20 minutes after it is last accessed. If you are using absolute expiration, the <paramref name="slidingExpiration" /> parameter must be <see cref="F:System.Web.Caching.Cache.NoSlidingExpiration" />.</param>
		/// <param name="priority">The relative cost of the object, as expressed by the <see cref="T:System.Web.Caching.CacheItemPriority" /> enumeration. The cache uses this value when it evicts objects; objects with a lower cost are removed from the cache before objects with a higher cost. </param>
		/// <param name="onRemoveCallback">A delegate that, if provided, is called when an object is removed from the cache. You can use this to notify applications when their objects are deleted from the cache.</param>
		/// <returns>An object that represents the item that was added if the item was previously stored in the cache; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> or <paramref name="value" /> parameter is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="slidingExpiration" /> parameter is set to less than <see langword="TimeSpan.Zero" /> or more than one year.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="absoluteExpiration" /> and <paramref name="slidingExpiration" /> parameters are both set for the item you are trying to add to the <see langword="Cache" />.</exception>
		// Token: 0x0600661F RID: 26143 RVA: 0x001677E0 File Offset: 0x001659E0
		public object Add(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemPriority priority, CacheItemRemovedCallback onRemoveCallback)
		{
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(absoluteExpiration);
			return this.ObjectCache.Add(key, value, new CacheInsertOptions
			{
				Dependencies = dependencies,
				AbsoluteExpiration = dateTime,
				SlidingExpiration = slidingExpiration,
				Priority = priority,
				OnRemovedCallback = onRemoveCallback
			});
		}

		/// <summary>Removes the specified item from the application's <see cref="T:System.Web.Caching.Cache" /> object.</summary>
		/// <param name="key">A <see cref="T:System.String" /> identifier for the cache item to remove.</param>
		/// <returns>The item removed from the <see langword="Cache" />. If the value in the key parameter is not found, returns <see langword="null" />.</returns>
		// Token: 0x06006620 RID: 26144 RVA: 0x0016782D File Offset: 0x00165A2D
		public object Remove(string key)
		{
			return this.ObjectCache.Remove(key, CacheItemRemovedReason.Removed);
		}

		/// <summary>Gets the number of bytes available for the cache.</summary>
		/// <returns>The number of bytes available for the cache.</returns>
		// Token: 0x17001C97 RID: 7319
		// (get) Token: 0x06006621 RID: 26145 RVA: 0x0016783C File Offset: 0x00165A3C
		public long EffectivePrivateBytesLimit
		{
			get
			{
				return AspNetMemoryMonitor.ProcessPrivateBytesLimit;
			}
		}

		/// <summary>Gets the percentage of physical memory that can be consumed by an application before ASP.NET starts removing items from the cache.</summary>
		/// <returns>The percentage of physical memory available to the application.</returns>
		// Token: 0x17001C98 RID: 7320
		// (get) Token: 0x06006622 RID: 26146 RVA: 0x00167843 File Offset: 0x00165A43
		public long EffectivePercentagePhysicalMemoryLimit
		{
			get
			{
				return AspNetMemoryMonitor.PhysicalMemoryPercentageLimit;
			}
		}

		/// <summary>Used in the <paramref name="absoluteExpiration" /> parameter in an <see cref="M:System.Web.Caching.Cache.Insert(System.String,System.Object)" /> method call to indicate the item should never expire. This field is read-only.</summary>
		// Token: 0x0400349C RID: 13468
		public static readonly DateTime NoAbsoluteExpiration = DateTime.MaxValue;

		/// <summary>Used as the <paramref name="slidingExpiration" /> parameter in an <see cref="M:System.Web.Caching.Cache.Insert(System.String,System.Object)" /> or <see cref="M:System.Web.Caching.Cache.Add(System.String,System.Object,System.Web.Caching.CacheDependency,System.DateTime,System.TimeSpan,System.Web.Caching.CacheItemPriority,System.Web.Caching.CacheItemRemovedCallback)" /> method call to disable sliding expirations. This field is read-only.</summary>
		// Token: 0x0400349D RID: 13469
		public static readonly TimeSpan NoSlidingExpiration = TimeSpan.Zero;

		// Token: 0x0400349E RID: 13470
		private static CacheStoreProvider _objectCache = null;

		// Token: 0x0400349F RID: 13471
		private static CacheStoreProvider _internalCache = null;

		// Token: 0x040034A0 RID: 13472
		private static CacheItemRemovedCallback s_sentinelRemovedCallback = new CacheItemRemovedCallback(Cache.SentinelEntry.OnCacheItemRemovedCallback);

		// Token: 0x02000A71 RID: 2673
		private class SentinelEntry
		{
			// Token: 0x06006F25 RID: 28453 RVA: 0x0018B424 File Offset: 0x00189624
			public SentinelEntry(string key, CacheDependency expensiveObjectDependency, CacheItemUpdateCallback callback)
			{
				this._key = key;
				this._expensiveObjectDependency = expensiveObjectDependency;
				this._cacheItemUpdateCallback = callback;
			}

			// Token: 0x17001E47 RID: 7751
			// (get) Token: 0x06006F26 RID: 28454 RVA: 0x0018B441 File Offset: 0x00189641
			public string Key
			{
				get
				{
					return this._key;
				}
			}

			// Token: 0x17001E48 RID: 7752
			// (get) Token: 0x06006F27 RID: 28455 RVA: 0x0018B449 File Offset: 0x00189649
			public CacheDependency ExpensiveObjectDependency
			{
				get
				{
					return this._expensiveObjectDependency;
				}
			}

			// Token: 0x17001E49 RID: 7753
			// (get) Token: 0x06006F28 RID: 28456 RVA: 0x0018B451 File Offset: 0x00189651
			public CacheItemUpdateCallback CacheItemUpdateCallback
			{
				get
				{
					return this._cacheItemUpdateCallback;
				}
			}

			// Token: 0x06006F29 RID: 28457 RVA: 0x0018B45C File Offset: 0x0018965C
			public static void OnCacheItemRemovedCallback(string key, object value, CacheItemRemovedReason reason)
			{
				Cache.SentinelEntry sentinelEntry = value as Cache.SentinelEntry;
				CacheItemUpdateReason cacheItemUpdateReason;
				switch (reason)
				{
				case CacheItemRemovedReason.Expired:
					cacheItemUpdateReason = CacheItemUpdateReason.Expired;
					break;
				case CacheItemRemovedReason.Underused:
					return;
				case CacheItemRemovedReason.DependencyChanged:
					cacheItemUpdateReason = CacheItemUpdateReason.DependencyChanged;
					if (sentinelEntry.ExpensiveObjectDependency.HasChanged)
					{
						return;
					}
					break;
				default:
					return;
				}
				CacheItemUpdateCallback cacheItemUpdateCallback = sentinelEntry.CacheItemUpdateCallback;
				try
				{
					object obj;
					CacheDependency cacheDependency;
					DateTime dateTime;
					TimeSpan timeSpan;
					cacheItemUpdateCallback(sentinelEntry.Key, cacheItemUpdateReason, out obj, out cacheDependency, out dateTime, out timeSpan);
					if (obj != null && (cacheDependency == null || !cacheDependency.HasChanged))
					{
						HttpRuntime.Cache.Insert(sentinelEntry.Key, obj, cacheDependency, dateTime, timeSpan, sentinelEntry.CacheItemUpdateCallback);
					}
					else
					{
						HttpRuntime.Cache.Remove(sentinelEntry.Key);
					}
				}
				catch (Exception ex)
				{
					HttpRuntime.Cache.Remove(sentinelEntry.Key);
					try
					{
						WebBaseEvent.RaiseRuntimeError(ex, value);
					}
					catch
					{
					}
				}
			}

			// Token: 0x04003BA5 RID: 15269
			private string _key;

			// Token: 0x04003BA6 RID: 15270
			private CacheDependency _expensiveObjectDependency;

			// Token: 0x04003BA7 RID: 15271
			private CacheItemUpdateCallback _cacheItemUpdateCallback;
		}
	}
}
