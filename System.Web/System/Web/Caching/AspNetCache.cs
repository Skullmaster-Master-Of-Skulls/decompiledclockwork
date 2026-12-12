using System;
using System.Collections;
using System.Collections.Specialized;
using System.Threading;
using System.Web.Configuration;

namespace System.Web.Caching
{
	// Token: 0x0200086C RID: 2156
	internal sealed class AspNetCache : CacheStoreProvider
	{
		// Token: 0x06006593 RID: 26003 RVA: 0x00165CEC File Offset: 0x00163EEC
		public AspNetCache()
		{
			this._cacheInternal = CacheInternal.Create();
			Interlocked.Exchange(ref this._cacheInternal._refCount, 1);
		}

		// Token: 0x06006594 RID: 26004 RVA: 0x00165D18 File Offset: 0x00163F18
		internal AspNetCache(bool isPublic)
		{
			this._isPublic = isPublic;
			this._cacheInternal = CacheInternal.Create();
			Interlocked.Exchange(ref this._cacheInternal._refCount, 1);
		}

		// Token: 0x06006595 RID: 26005 RVA: 0x00165D4B File Offset: 0x00163F4B
		internal AspNetCache(AspNetCache cache, bool isPublic)
		{
			this._isPublic = isPublic;
			this._cacheInternal = cache._cacheInternal;
			Interlocked.Increment(ref this._cacheInternal._refCount);
		}

		// Token: 0x17001C7C RID: 7292
		// (get) Token: 0x06006596 RID: 26006 RVA: 0x00165D7E File Offset: 0x00163F7E
		public override long ItemCount
		{
			get
			{
				if (this._isPublic)
				{
					return (long)this._cacheInternal.PublicCount;
				}
				return this._cacheInternal.TotalCount - (long)this._cacheInternal.PublicCount;
			}
		}

		// Token: 0x17001C7D RID: 7293
		// (get) Token: 0x06006597 RID: 26007 RVA: 0x00165DAD File Offset: 0x00163FAD
		public override long SizeInBytes
		{
			get
			{
				return this._cacheInternal.ApproximateSize;
			}
		}

		// Token: 0x06006598 RID: 26008 RVA: 0x00165DBC File Offset: 0x00163FBC
		public override void Initialize(string name, NameValueCollection config)
		{
			bool isPublic = this._isPublic;
			if (bool.TryParse(config["isPublic"], out isPublic))
			{
				this._isPublic = isPublic;
			}
			CacheSection cache = RuntimeConfig.GetAppConfig().Cache;
			this._cacheInternal.ReadCacheInternalConfig(cache);
		}

		// Token: 0x06006599 RID: 26009 RVA: 0x00165E04 File Offset: 0x00164004
		public override object Add(string key, object item, CacheInsertOptions options)
		{
			CacheInsertOptions cacheInsertOptions = options ?? AspNetCache.DefaultInsertOptions;
			return this._cacheInternal.DoInsert(this._isPublic, key, item, cacheInsertOptions.Dependencies, cacheInsertOptions.AbsoluteExpiration, cacheInsertOptions.SlidingExpiration, cacheInsertOptions.Priority, cacheInsertOptions.OnRemovedCallback, false);
		}

		// Token: 0x0600659A RID: 26010 RVA: 0x00165E4E File Offset: 0x0016404E
		public override object Get(string key)
		{
			return this._cacheInternal.DoGet(this._isPublic, key, CacheGetOptions.None);
		}

		// Token: 0x0600659B RID: 26011 RVA: 0x00165E64 File Offset: 0x00164064
		public override void Insert(string key, object item, CacheInsertOptions options)
		{
			CacheInsertOptions cacheInsertOptions = options ?? AspNetCache.DefaultInsertOptions;
			this._cacheInternal.DoInsert(this._isPublic, key, item, cacheInsertOptions.Dependencies, cacheInsertOptions.AbsoluteExpiration, cacheInsertOptions.SlidingExpiration, cacheInsertOptions.Priority, cacheInsertOptions.OnRemovedCallback, true);
		}

		// Token: 0x0600659C RID: 26012 RVA: 0x00165EAF File Offset: 0x001640AF
		public override object Remove(string key)
		{
			return this.Remove(key, CacheItemRemovedReason.Removed);
		}

		// Token: 0x0600659D RID: 26013 RVA: 0x00165EBC File Offset: 0x001640BC
		public override object Remove(string key, CacheItemRemovedReason reason)
		{
			CacheKey cacheKey = new CacheKey(key, this._isPublic);
			return this._cacheInternal.Remove(cacheKey, reason);
		}

		// Token: 0x0600659E RID: 26014 RVA: 0x00165EE3 File Offset: 0x001640E3
		public override long Trim(int percent)
		{
			return this._cacheInternal.TrimCache(percent);
		}

		// Token: 0x0600659F RID: 26015 RVA: 0x00165EF4 File Offset: 0x001640F4
		public override bool AddDependent(string key, CacheDependency dependency, out DateTime utcLastUpdated)
		{
			CacheEntry cacheEntry = (CacheEntry)this._cacheInternal.DoGet(this._isPublic, key, CacheGetOptions.ReturnCacheEntry);
			if (cacheEntry != null)
			{
				utcLastUpdated = cacheEntry.UtcCreated;
				cacheEntry.AddDependent(dependency);
				if (cacheEntry.State == CacheEntry.EntryState.AddedToCache)
				{
					return true;
				}
			}
			utcLastUpdated = DateTime.MinValue;
			return false;
		}

		// Token: 0x060065A0 RID: 26016 RVA: 0x00165F48 File Offset: 0x00164148
		public override void RemoveDependent(string key, CacheDependency dependency)
		{
			CacheEntry cacheEntry = (CacheEntry)this._cacheInternal.DoGet(this._isPublic, key, CacheGetOptions.ReturnCacheEntry);
			if (cacheEntry != null)
			{
				cacheEntry.RemoveDependent(dependency);
			}
		}

		// Token: 0x060065A1 RID: 26017 RVA: 0x00165F78 File Offset: 0x00164178
		public override IDictionaryEnumerator GetEnumerator()
		{
			return this._cacheInternal.CreateEnumerator(!this._isPublic, CacheGetOptions.None);
		}

		// Token: 0x060065A2 RID: 26018 RVA: 0x00165F90 File Offset: 0x00164190
		public override bool Equals(object obj)
		{
			AspNetCache aspNetCache = obj as AspNetCache;
			if (aspNetCache != null)
			{
				return this._cacheInternal == aspNetCache._cacheInternal;
			}
			return base.Equals(obj);
		}

		// Token: 0x060065A3 RID: 26019 RVA: 0x00165FBD File Offset: 0x001641BD
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060065A4 RID: 26020 RVA: 0x00165FC8 File Offset: 0x001641C8
		public override void Dispose()
		{
			if (!this._isDisposed)
			{
				lock (this)
				{
					if (!this._isDisposed)
					{
						this._isDisposed = true;
						Interlocked.Decrement(ref this._cacheInternal._refCount);
						this._cacheInternal.Dispose();
					}
				}
			}
		}

		// Token: 0x0400343F RID: 13375
		private static CacheInsertOptions DefaultInsertOptions = new CacheInsertOptions();

		// Token: 0x04003440 RID: 13376
		internal CacheInternal _cacheInternal;

		// Token: 0x04003441 RID: 13377
		private bool _isPublic = true;

		// Token: 0x04003442 RID: 13378
		private bool _isDisposed;
	}
}
