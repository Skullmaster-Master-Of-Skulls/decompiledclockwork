using System;
using System.Threading;
using System.Web.Util;

namespace System.Web.Caching
{
	// Token: 0x0200089E RID: 2206
	internal sealed class CacheExpires
	{
		// Token: 0x06006750 RID: 26448 RVA: 0x0016DFA4 File Offset: 0x0016C1A4
		internal CacheExpires(CacheSingle cacheSingle)
		{
			DateTime utcNow = DateTime.UtcNow;
			this._cacheSingle = cacheSingle;
			this._buckets = new ExpiresBucket[30];
			byte b = 0;
			while ((int)b < this._buckets.Length)
			{
				this._buckets[(int)b] = new ExpiresBucket(this, b, utcNow);
				b += 1;
			}
		}

		// Token: 0x06006751 RID: 26449 RVA: 0x0016DFF8 File Offset: 0x0016C1F8
		private int UtcCalcExpiresBucket(DateTime utcDate)
		{
			long num = utcDate.Ticks % CacheExpires._tsPerCycle.Ticks;
			return (int)((num / CacheExpires._tsPerBucket.Ticks + 1L) % 30L);
		}

		// Token: 0x06006752 RID: 26450 RVA: 0x0016E034 File Offset: 0x0016C234
		private int FlushExpiredItems(bool checkDelta, bool useInsertBlock)
		{
			int num = 0;
			if (Interlocked.Exchange(ref this._inFlush, 1) == 0)
			{
				try
				{
					if (this._timerHandleRef == null)
					{
						return 0;
					}
					DateTime utcNow = DateTime.UtcNow;
					if (!checkDelta || utcNow - this._utcLastFlush >= CacheExpires.MIN_FLUSH_INTERVAL || utcNow < this._utcLastFlush)
					{
						this._utcLastFlush = utcNow;
						foreach (ExpiresBucket expiresBucket in this._buckets)
						{
							num += expiresBucket.FlushExpiredItems(utcNow, useInsertBlock);
						}
					}
				}
				finally
				{
					Interlocked.Exchange(ref this._inFlush, 0);
				}
				return num;
			}
			return num;
		}

		// Token: 0x06006753 RID: 26451 RVA: 0x0016E0E4 File Offset: 0x0016C2E4
		internal int FlushExpiredItems(bool useInsertBlock)
		{
			return this.FlushExpiredItems(true, useInsertBlock);
		}

		// Token: 0x06006754 RID: 26452 RVA: 0x0016E0EE File Offset: 0x0016C2EE
		private void TimerCallback(object state)
		{
			this.FlushExpiredItems(false, false);
		}

		// Token: 0x06006755 RID: 26453 RVA: 0x0016E0FC File Offset: 0x0016C2FC
		internal void EnableExpirationTimer(bool enable)
		{
			if (enable)
			{
				if (this._timerHandleRef == null)
				{
					DateTime utcNow = DateTime.UtcNow;
					TimeSpan timeSpan = CacheExpires._tsPerBucket - new TimeSpan(utcNow.Ticks % CacheExpires._tsPerBucket.Ticks);
					Timer timer = new Timer(new TimerCallback(this.TimerCallback), null, timeSpan.Ticks / 10000L, CacheExpires._tsPerBucket.Ticks / 10000L);
					this._timerHandleRef = new DisposableGCHandleRef<Timer>(timer);
					return;
				}
			}
			else
			{
				DisposableGCHandleRef<Timer> timerHandleRef = this._timerHandleRef;
				if (timerHandleRef != null && Interlocked.CompareExchange<DisposableGCHandleRef<Timer>>(ref this._timerHandleRef, null, timerHandleRef) == timerHandleRef)
				{
					timerHandleRef.Dispose();
					while (this._inFlush != 0)
					{
						Thread.Sleep(100);
					}
				}
			}
		}

		// Token: 0x17001CCF RID: 7375
		// (get) Token: 0x06006756 RID: 26454 RVA: 0x0016E1BA File Offset: 0x0016C3BA
		internal CacheSingle CacheSingle
		{
			get
			{
				return this._cacheSingle;
			}
		}

		// Token: 0x06006757 RID: 26455 RVA: 0x0016E1C4 File Offset: 0x0016C3C4
		internal void Add(CacheEntry cacheEntry)
		{
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow > cacheEntry.UtcExpires)
			{
				cacheEntry.UtcExpires = utcNow;
			}
			int num = this.UtcCalcExpiresBucket(cacheEntry.UtcExpires);
			this._buckets[num].AddCacheEntry(cacheEntry);
		}

		// Token: 0x06006758 RID: 26456 RVA: 0x0016E208 File Offset: 0x0016C408
		internal void Remove(CacheEntry cacheEntry)
		{
			byte expiresBucket = cacheEntry.ExpiresBucket;
			if (expiresBucket != 255)
			{
				this._buckets[(int)expiresBucket].RemoveCacheEntry(cacheEntry);
			}
		}

		// Token: 0x06006759 RID: 26457 RVA: 0x0016E234 File Offset: 0x0016C434
		internal void UtcUpdate(CacheEntry cacheEntry, DateTime utcNewExpires)
		{
			int expiresBucket = (int)cacheEntry.ExpiresBucket;
			int num = this.UtcCalcExpiresBucket(utcNewExpires);
			if (expiresBucket != num)
			{
				if (expiresBucket != 255)
				{
					this._buckets[expiresBucket].RemoveCacheEntry(cacheEntry);
					cacheEntry.UtcExpires = utcNewExpires;
					this._buckets[num].AddCacheEntry(cacheEntry);
					return;
				}
			}
			else if (expiresBucket != 255)
			{
				this._buckets[expiresBucket].UtcUpdateCacheEntry(cacheEntry, utcNewExpires);
			}
		}

		// Token: 0x04003579 RID: 13689
		internal static readonly TimeSpan MIN_UPDATE_DELTA = new TimeSpan(0, 0, 1);

		// Token: 0x0400357A RID: 13690
		internal static readonly TimeSpan MIN_FLUSH_INTERVAL = new TimeSpan(0, 0, 1);

		// Token: 0x0400357B RID: 13691
		internal static readonly TimeSpan _tsPerBucket = new TimeSpan(0, 0, 20);

		// Token: 0x0400357C RID: 13692
		private const int NUMBUCKETS = 30;

		// Token: 0x0400357D RID: 13693
		private static readonly TimeSpan _tsPerCycle = new TimeSpan(30L * CacheExpires._tsPerBucket.Ticks);

		// Token: 0x0400357E RID: 13694
		private readonly CacheSingle _cacheSingle;

		// Token: 0x0400357F RID: 13695
		private readonly ExpiresBucket[] _buckets;

		// Token: 0x04003580 RID: 13696
		private DisposableGCHandleRef<Timer> _timerHandleRef;

		// Token: 0x04003581 RID: 13697
		private DateTime _utcLastFlush;

		// Token: 0x04003582 RID: 13698
		private int _inFlush;
	}
}
