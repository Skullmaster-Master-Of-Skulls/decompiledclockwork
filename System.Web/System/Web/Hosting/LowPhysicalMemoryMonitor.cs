using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x0200078B RID: 1931
	internal class LowPhysicalMemoryMonitor
	{
		// Token: 0x17001B0D RID: 6925
		// (get) Token: 0x06005C6E RID: 23662 RVA: 0x0013FBAD File Offset: 0x0013DDAD
		internal int PressureLast
		{
			get
			{
				return this._pressureHist[this._i0];
			}
		}

		// Token: 0x17001B0E RID: 6926
		// (get) Token: 0x06005C6F RID: 23663 RVA: 0x0013FBBC File Offset: 0x0013DDBC
		internal int PressureHigh
		{
			get
			{
				return this._pressureHigh;
			}
		}

		// Token: 0x17001B0F RID: 6927
		// (get) Token: 0x06005C70 RID: 23664 RVA: 0x0013FBC4 File Offset: 0x0013DDC4
		internal int PressureLow
		{
			get
			{
				return this._pressureLow;
			}
		}

		// Token: 0x06005C71 RID: 23665 RVA: 0x0013FBCC File Offset: 0x0013DDCC
		internal LowPhysicalMemoryMonitor()
		{
			long s_totalPhysical = AspNetMemoryMonitor.s_totalPhysical;
			if (s_totalPhysical >= 4294967296L)
			{
				this._pressureHigh = 99;
			}
			else if (s_totalPhysical >= (long)((ulong)(-2147483648)))
			{
				this._pressureHigh = 98;
			}
			else if (s_totalPhysical >= 1073741824L)
			{
				this._pressureHigh = 97;
			}
			else if (s_totalPhysical >= 805306368L)
			{
				this._pressureHigh = 96;
			}
			else
			{
				this._pressureHigh = 95;
			}
			this._pressureLow = this._pressureHigh - 9;
			this.InitHistory();
			this._appManager = ApplicationManager.GetApplicationManager();
			this._observers = new List<IObserver<LowPhysicalMemoryInfo>>();
			CacheSection cacheSection = null;
			RuntimeConfig appLKGConfig = RuntimeConfig.GetAppLKGConfig();
			try
			{
				RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
				cacheSection = appConfig.Cache;
			}
			catch (Exception)
			{
				cacheSection = appLKGConfig.Cache;
			}
			this.ReadConfig(cacheSection);
			PerfCounters.SetCounter(AppPerfCounter.CACHE_PERCENT_MACH_MEM_LIMIT_USED_BASE, this._pressureHigh);
			this._timer = new Timer(new TimerCallback(this.MonitorThread), null, this._currentPollInterval, this._currentPollInterval);
		}

		// Token: 0x06005C72 RID: 23666 RVA: 0x0013FCE4 File Offset: 0x0013DEE4
		private void InitHistory()
		{
			int currentPressure = this.GetCurrentPressure();
			this._pressureHist = new int[6];
			for (int i = 0; i < 6; i++)
			{
				this._pressureHist[i] = currentPressure;
			}
		}

		// Token: 0x06005C73 RID: 23667 RVA: 0x0013FD1C File Offset: 0x0013DF1C
		private void ReadConfig(CacheSection cacheSection)
		{
			if (cacheSection == null)
			{
				return;
			}
			LowPhysicalMemoryMonitor.s_configuredPollInterval = (int)Math.Min(cacheSection.PrivateBytesPollTime.TotalMilliseconds, 2147483647.0);
			int percentagePhysicalMemoryUsedLimit = cacheSection.PercentagePhysicalMemoryUsedLimit;
			if (percentagePhysicalMemoryUsedLimit == 0)
			{
				return;
			}
			this._pressureHigh = Math.Max(3, percentagePhysicalMemoryUsedLimit);
			this._pressureLow = Math.Max(1, this._pressureHigh - 9);
		}

		// Token: 0x06005C74 RID: 23668 RVA: 0x0013FD7C File Offset: 0x0013DF7C
		private void Update()
		{
			int currentPressure = this.GetCurrentPressure();
			this._i0 = (this._i0 + 1) % 6;
			this._pressureHist[this._i0] = currentPressure;
		}

		// Token: 0x06005C75 RID: 23669 RVA: 0x0013FDB0 File Offset: 0x0013DFB0
		private int GetCurrentPressure()
		{
			UnsafeNativeMethods.MEMORYSTATUSEX memorystatusex = default(UnsafeNativeMethods.MEMORYSTATUSEX);
			memorystatusex.Init();
			if (UnsafeNativeMethods.GlobalMemoryStatusEx(ref memorystatusex) == 0)
			{
				return 0;
			}
			int dwMemoryLoad = memorystatusex.dwMemoryLoad;
			if (this._pressureHigh != 0)
			{
				PerfCounters.SetCounter(AppPerfCounter.CACHE_PERCENT_MACH_MEM_LIMIT_USED, dwMemoryLoad);
			}
			return dwMemoryLoad;
		}

		// Token: 0x06005C76 RID: 23670 RVA: 0x0013FDF0 File Offset: 0x0013DFF0
		internal void AdjustTimer(bool disable = false)
		{
			object timerLock = this._timerLock;
			lock (timerLock)
			{
				if (this._timer != null)
				{
					if (disable)
					{
						this._currentPollInterval = -1;
						this._timer.Change(-1, -1);
					}
					else
					{
						int num = LowPhysicalMemoryMonitor.s_configuredPollInterval;
						if (this.PressureLast >= this.PressureHigh)
						{
							num = Math.Min(num, 5000);
						}
						else if (this.PressureLast > this.PressureLow / 2)
						{
							num = Math.Min(num, 30000);
						}
						if (num != this._currentPollInterval)
						{
							this._currentPollInterval = num;
							this._timer.Change(this._currentPollInterval, this._currentPollInterval);
						}
					}
				}
			}
		}

		// Token: 0x06005C77 RID: 23671 RVA: 0x0013FEB8 File Offset: 0x0013E0B8
		internal void MonitorThread(object state)
		{
			if (Interlocked.Exchange(ref this._inMonitorThread, 1) != 0)
			{
				return;
			}
			try
			{
				if (this._timer != null)
				{
					this.Update();
					this.AdjustTimer(false);
					if (this.PressureLast >= this.PressureHigh)
					{
						long num = HttpRuntime.Cache.InternalCache.ItemCount + HttpRuntime.Cache.ObjectCache.ItemCount;
						Stopwatch stopwatch = Stopwatch.StartNew();
						bool flag = this.RaiseLowMemoryEvent(this.PressureLast, this.PressureHigh);
						stopwatch.Stop();
						long num2 = Math.Max(0L, num - HttpRuntime.Cache.InternalCache.ItemCount - HttpRuntime.Cache.ObjectCache.ItemCount);
						if (flag && !this._appManager.ShutdownInProgress)
						{
							Stopwatch stopwatch2 = Stopwatch.StartNew();
							GC.Collect();
							stopwatch2.Stop();
						}
					}
				}
			}
			finally
			{
				Interlocked.Exchange(ref this._inMonitorThread, 0);
			}
		}

		// Token: 0x06005C78 RID: 23672 RVA: 0x0013FFB0 File Offset: 0x0013E1B0
		private bool RaiseLowMemoryEvent(int current, int limit)
		{
			LowPhysicalMemoryInfo lowPhysicalMemoryInfo = new LowPhysicalMemoryInfo(current, limit);
			List<IObserver<LowPhysicalMemoryInfo>> observers = this._observers;
			IObserver<LowPhysicalMemoryInfo>[] array;
			lock (observers)
			{
				array = this._observers.ToArray();
			}
			foreach (IObserver<LowPhysicalMemoryInfo> observer in array)
			{
				try
				{
					observer.OnNext(lowPhysicalMemoryInfo);
				}
				catch (Exception ex)
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Unhandled_Monitor_Exception", new object[] { "RaiseLowMemoryEvent", "LowMemoryMonitor" }) });
				}
			}
			return lowPhysicalMemoryInfo.RequestGC;
		}

		// Token: 0x06005C79 RID: 23673 RVA: 0x0014006C File Offset: 0x0013E26C
		internal void Subscribe(IObserver<LowPhysicalMemoryInfo> observer)
		{
			if (this._observers != null && observer != null)
			{
				List<IObserver<LowPhysicalMemoryInfo>> observers = this._observers;
				lock (observers)
				{
					if (this._observers != null && observer != null)
					{
						this._observers.Add(observer);
					}
				}
			}
		}

		// Token: 0x06005C7A RID: 23674 RVA: 0x001400C8 File Offset: 0x0013E2C8
		internal void Unsubscribe(IObserver<LowPhysicalMemoryInfo> observer)
		{
			if (this._observers != null && observer != null)
			{
				List<IObserver<LowPhysicalMemoryInfo>> observers = this._observers;
				lock (observers)
				{
					if (this._observers != null && observer != null)
					{
						this._observers.Remove(observer);
					}
				}
			}
		}

		// Token: 0x06005C7B RID: 23675 RVA: 0x00140128 File Offset: 0x0013E328
		public void Start()
		{
			this.AdjustTimer(false);
		}

		// Token: 0x06005C7C RID: 23676 RVA: 0x00140131 File Offset: 0x0013E331
		public void Stop()
		{
			this.AdjustTimer(true);
		}

		// Token: 0x040030B6 RID: 12470
		private const int HISTORY_COUNT = 6;

		// Token: 0x040030B7 RID: 12471
		private static int s_configuredPollInterval = int.MaxValue;

		// Token: 0x040030B8 RID: 12472
		private int _pressureHigh;

		// Token: 0x040030B9 RID: 12473
		private int _pressureLow;

		// Token: 0x040030BA RID: 12474
		private int[] _pressureHist;

		// Token: 0x040030BB RID: 12475
		private int _i0;

		// Token: 0x040030BC RID: 12476
		private object _timerLock = new object();

		// Token: 0x040030BD RID: 12477
		private Timer _timer;

		// Token: 0x040030BE RID: 12478
		private int _currentPollInterval = -1;

		// Token: 0x040030BF RID: 12479
		private int _inMonitorThread;

		// Token: 0x040030C0 RID: 12480
		private ApplicationManager _appManager;

		// Token: 0x040030C1 RID: 12481
		private List<IObserver<LowPhysicalMemoryInfo>> _observers;
	}
}
