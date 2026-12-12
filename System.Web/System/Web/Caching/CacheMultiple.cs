using System;
using System.Collections;
using System.Threading;
using System.Web.Util;

namespace System.Web.Caching
{
	// Token: 0x02000872 RID: 2162
	internal class CacheMultiple : CacheInternal
	{
		// Token: 0x060065DD RID: 26077 RVA: 0x00167098 File Offset: 0x00165298
		internal CacheMultiple(CacheCommon cacheCommon, int numSingleCaches)
			: base(cacheCommon)
		{
			this._cacheIndexMask = numSingleCaches - 1;
			this._cachesRefs = new DisposableGCHandleRef<CacheSingle>[numSingleCaches];
			for (int i = 0; i < numSingleCaches; i++)
			{
				this._cachesRefs[i] = new DisposableGCHandleRef<CacheSingle>(new CacheSingle(cacheCommon, this, i));
			}
		}

		// Token: 0x060065DE RID: 26078 RVA: 0x001670E4 File Offset: 0x001652E4
		protected override void Dispose(bool disposing)
		{
			if (disposing && Interlocked.Exchange(ref this._disposed, 1) == 0)
			{
				foreach (DisposableGCHandleRef<CacheSingle> disposableGCHandleRef in this._cachesRefs)
				{
					disposableGCHandleRef.Target.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x17001C86 RID: 7302
		// (get) Token: 0x060065DF RID: 26079 RVA: 0x00167130 File Offset: 0x00165330
		internal override int PublicCount
		{
			get
			{
				int num = 0;
				foreach (DisposableGCHandleRef<CacheSingle> disposableGCHandleRef in this._cachesRefs)
				{
					num += disposableGCHandleRef.Target.PublicCount;
				}
				return num;
			}
		}

		// Token: 0x17001C87 RID: 7303
		// (get) Token: 0x060065E0 RID: 26080 RVA: 0x00167168 File Offset: 0x00165368
		internal override long TotalCount
		{
			get
			{
				long num = 0L;
				foreach (DisposableGCHandleRef<CacheSingle> disposableGCHandleRef in this._cachesRefs)
				{
					num += disposableGCHandleRef.Target.TotalCount;
				}
				return num;
			}
		}

		// Token: 0x060065E1 RID: 26081 RVA: 0x001671A0 File Offset: 0x001653A0
		internal override IDictionaryEnumerator CreateEnumerator(bool getPrivateItems = false, CacheGetOptions options = CacheGetOptions.None)
		{
			IDictionaryEnumerator[] array = new IDictionaryEnumerator[this._cachesRefs.Length];
			int i = 0;
			int num = this._cachesRefs.Length;
			while (i < num)
			{
				array[i] = this._cachesRefs[i].Target.CreateEnumerator(getPrivateItems, options);
				i++;
			}
			return new AggregateEnumerator(array);
		}

		// Token: 0x060065E2 RID: 26082 RVA: 0x001671F0 File Offset: 0x001653F0
		internal CacheSingle GetCacheSingle(int hashCode)
		{
			if (hashCode < 0)
			{
				hashCode = ((hashCode == int.MinValue) ? 0 : (-hashCode));
			}
			int num = hashCode & this._cacheIndexMask;
			return this._cachesRefs[num].Target;
		}

		// Token: 0x060065E3 RID: 26083 RVA: 0x00167228 File Offset: 0x00165428
		internal override CacheEntry UpdateCache(CacheKey cacheKey, CacheEntry newEntry, bool replace, CacheItemRemovedReason removedReason, out object valueOld)
		{
			int hashCode = cacheKey.Key.GetHashCode();
			CacheSingle cacheSingle = this.GetCacheSingle(hashCode);
			return cacheSingle.UpdateCache(cacheKey, newEntry, replace, removedReason, out valueOld);
		}

		// Token: 0x060065E4 RID: 26084 RVA: 0x00167258 File Offset: 0x00165458
		internal override long TrimIfNecessary(int percent)
		{
			long num = 0L;
			foreach (DisposableGCHandleRef<CacheSingle> disposableGCHandleRef in this._cachesRefs)
			{
				num += disposableGCHandleRef.Target.TrimIfNecessary(percent);
			}
			return num;
		}

		// Token: 0x060065E5 RID: 26085 RVA: 0x00167294 File Offset: 0x00165494
		internal override void EnableExpirationTimer(bool enable)
		{
			foreach (DisposableGCHandleRef<CacheSingle> disposableGCHandleRef in this._cachesRefs)
			{
				disposableGCHandleRef.Target.EnableExpirationTimer(enable);
			}
		}

		// Token: 0x04003482 RID: 13442
		private int _disposed;

		// Token: 0x04003483 RID: 13443
		private DisposableGCHandleRef<CacheSingle>[] _cachesRefs;

		// Token: 0x04003484 RID: 13444
		private int _cacheIndexMask;
	}
}
