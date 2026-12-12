using System;
using System.Diagnostics;
using System.Threading;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Caching
{
	// Token: 0x0200086E RID: 2158
	internal class CacheCommon
	{
		// Token: 0x060065A6 RID: 26022 RVA: 0x0016603C File Offset: 0x0016423C
		internal CacheCommon()
		{
			this._srefMultiple = new SRefMultiple();
			this._cacheSizeMonitor = new CacheSizeMonitor(this._srefMultiple);
			this._enableMemoryCollection = true;
			this._enableExpiration = true;
		}

		// Token: 0x060065A7 RID: 26023 RVA: 0x0016608F File Offset: 0x0016428F
		internal void Dispose(bool disposing)
		{
			if (disposing && Interlocked.Exchange(ref this._disposed, 1) == 0)
			{
				this.EnableCacheMemoryTimer(false);
				this._cacheSizeMonitor.Dispose();
			}
		}

		// Token: 0x060065A8 RID: 26024 RVA: 0x001660B4 File Offset: 0x001642B4
		internal void AddSRefTarget(object o)
		{
			this._srefMultiple.AddSRefTarget(o);
		}

		// Token: 0x060065A9 RID: 26025 RVA: 0x001660C2 File Offset: 0x001642C2
		internal void SetCacheInternal(CacheInternal cacheInternal)
		{
			this._cacheInternal = cacheInternal;
		}

		// Token: 0x060065AA RID: 26026 RVA: 0x001660CC File Offset: 0x001642CC
		internal void ReadCacheInternalConfig(CacheSection cacheSection)
		{
			if (this._internalConfigRead)
			{
				return;
			}
			lock (this)
			{
				if (!this._internalConfigRead)
				{
					this._internalConfigRead = true;
					if (cacheSection != null)
					{
						this._enableMemoryCollection = !cacheSection.DisableMemoryCollection;
						this._enableExpiration = !cacheSection.DisableExpiration;
						this._cacheSizeMonitor.ReadConfig(cacheSection);
						this._currentPollInterval = CacheSizeMonitor.PollInterval;
						this.ResetFromConfigSettings();
					}
				}
			}
		}

		// Token: 0x060065AB RID: 26027 RVA: 0x0016615C File Offset: 0x0016435C
		internal void ResetFromConfigSettings()
		{
			this.EnableCacheMemoryTimer(this._enableMemoryCollection);
			this._cacheInternal.EnableExpirationTimer(this._enableExpiration);
		}

		// Token: 0x060065AC RID: 26028 RVA: 0x0016617C File Offset: 0x0016437C
		internal void EnableCacheMemoryTimer(bool enable)
		{
			object timerLock = this._timerLock;
			lock (timerLock)
			{
				if (enable)
				{
					if (this._timerHandleRef == null)
					{
						Timer timer = new Timer(new TimerCallback(this.CacheManagerTimerCallback), null, this._currentPollInterval, this._currentPollInterval);
						this._timerHandleRef = new DisposableGCHandleRef<Timer>(timer);
					}
					else
					{
						this._timerHandleRef.Target.Change(this._currentPollInterval, this._currentPollInterval);
					}
				}
				else
				{
					DisposableGCHandleRef<Timer> timerHandleRef = this._timerHandleRef;
					if (timerHandleRef != null && Interlocked.CompareExchange<DisposableGCHandleRef<Timer>>(ref this._timerHandleRef, null, timerHandleRef) == timerHandleRef)
					{
						timerHandleRef.Dispose();
					}
				}
			}
			if (!enable)
			{
				while (this._inCacheManagerThread != 0)
				{
					Thread.Sleep(100);
				}
			}
		}

		// Token: 0x060065AD RID: 26029 RVA: 0x00166244 File Offset: 0x00164444
		private void AdjustTimer()
		{
			object timerLock = this._timerLock;
			lock (timerLock)
			{
				if (this._timerHandleRef != null)
				{
					if (this._cacheSizeMonitor.IsAboveHighPressure())
					{
						if (this._currentPollInterval > 5000)
						{
							this._currentPollInterval = 5000;
							this._timerHandleRef.Target.Change(this._currentPollInterval, this._currentPollInterval);
						}
					}
					else if (this._cacheSizeMonitor.PressureLast > this._cacheSizeMonitor.PressureLow / 2)
					{
						int num = Math.Min(CacheSizeMonitor.PollInterval, 30000);
						if (this._currentPollInterval != num)
						{
							this._currentPollInterval = num;
							this._timerHandleRef.Target.Change(this._currentPollInterval, this._currentPollInterval);
						}
					}
					else if (this._currentPollInterval != CacheSizeMonitor.PollInterval)
					{
						this._currentPollInterval = CacheSizeMonitor.PollInterval;
						this._timerHandleRef.Target.Change(this._currentPollInterval, this._currentPollInterval);
					}
				}
			}
		}

		// Token: 0x060065AE RID: 26030 RVA: 0x00166360 File Offset: 0x00164560
		private void CacheManagerTimerCallback(object state)
		{
			this.CacheManagerThread(0);
		}

		// Token: 0x060065AF RID: 26031 RVA: 0x0016636C File Offset: 0x0016456C
		internal long CacheManagerThread(int minPercent)
		{
			if (Interlocked.Exchange(ref this._inCacheManagerThread, 1) != 0)
			{
				return 0L;
			}
			long num;
			try
			{
				if (this._timerHandleRef == null)
				{
					num = 0L;
				}
				else
				{
					this._cacheSizeMonitor.Update();
					this.AdjustTimer();
					int num2 = Math.Max(minPercent, this._cacheSizeMonitor.GetPercentToTrim());
					long totalCount = this._cacheInternal.TotalCount;
					Stopwatch stopwatch = Stopwatch.StartNew();
					long num3 = this._cacheInternal.TrimIfNecessary(num2);
					stopwatch.Stop();
					if (num2 > 0 && num3 > 0L)
					{
						this._cacheSizeMonitor.SetTrimStats(stopwatch.Elapsed.Ticks, totalCount, num3);
					}
					num = num3;
				}
			}
			finally
			{
				Interlocked.Exchange(ref this._inCacheManagerThread, 0);
			}
			return num;
		}

		// Token: 0x04003446 RID: 13382
		internal const int MEMORYSTATUS_INTERVAL_5_SECONDS = 5000;

		// Token: 0x04003447 RID: 13383
		internal const int MEMORYSTATUS_INTERVAL_30_SECONDS = 30000;

		// Token: 0x04003448 RID: 13384
		internal CacheInternal _cacheInternal;

		// Token: 0x04003449 RID: 13385
		protected internal CacheSizeMonitor _cacheSizeMonitor;

		// Token: 0x0400344A RID: 13386
		private object _timerLock = new object();

		// Token: 0x0400344B RID: 13387
		private DisposableGCHandleRef<Timer> _timerHandleRef;

		// Token: 0x0400344C RID: 13388
		private int _currentPollInterval = 30000;

		// Token: 0x0400344D RID: 13389
		internal int _inCacheManagerThread;

		// Token: 0x0400344E RID: 13390
		internal bool _enableMemoryCollection;

		// Token: 0x0400344F RID: 13391
		internal bool _enableExpiration;

		// Token: 0x04003450 RID: 13392
		internal bool _internalConfigRead;

		// Token: 0x04003451 RID: 13393
		internal SRefMultiple _srefMultiple;

		// Token: 0x04003452 RID: 13394
		private int _disposed;
	}
}
