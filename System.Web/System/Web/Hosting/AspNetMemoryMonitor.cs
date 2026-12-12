using System;
using System.Threading;
using System.Web.Configuration;

namespace System.Web.Hosting
{
	/// <summary>ASP.NET default implementation of memory monitor.</summary>
	// Token: 0x02000787 RID: 1927
	public sealed class AspNetMemoryMonitor : IApplicationMonitor, IDisposable, IObservable<RecycleLimitInfo>, IObservable<LowPhysicalMemoryInfo>
	{
		// Token: 0x17001B08 RID: 6920
		// (get) Token: 0x06005C4E RID: 23630 RVA: 0x0013F410 File Offset: 0x0013D610
		internal static long ConfiguredProcessMemoryLimit
		{
			get
			{
				long num = AspNetMemoryMonitor.s_configuredProcessMemoryLimit;
				if (num == 0L)
				{
					if (UnsafeNativeMethods.GetModuleHandle("aspnet_wp.exe") != IntPtr.Zero)
					{
						num = (long)UnsafeNativeMethods.PMGetMemoryLimitInMB() << 20;
					}
					else if (UnsafeNativeMethods.GetModuleHandle("w3wp.exe") != IntPtr.Zero)
					{
						IServerConfig instance = ServerConfig.GetInstance();
						num = instance.GetW3WPMemoryLimitInKB() << 10;
					}
					Interlocked.Exchange(ref AspNetMemoryMonitor.s_configuredProcessMemoryLimit, num);
				}
				return num;
			}
		}

		// Token: 0x17001B09 RID: 6921
		// (get) Token: 0x06005C4F RID: 23631 RVA: 0x0013F47C File Offset: 0x0013D67C
		internal static long ProcessPrivateBytesLimit
		{
			get
			{
				long num = AspNetMemoryMonitor.s_processPrivateBytesLimit;
				if (num == -1L)
				{
					num = AspNetMemoryMonitor.ConfiguredProcessMemoryLimit;
					if (num == 0L)
					{
						bool flag = IntPtr.Size == 8;
						if (AspNetMemoryMonitor.s_totalPhysical != 0L)
						{
							long num2;
							if (flag)
							{
								num2 = 1099511627776L;
							}
							else if (AspNetMemoryMonitor.s_totalVirtual > (long)((ulong)(-2147483648)))
							{
								num2 = 1887436800L;
							}
							else
							{
								num2 = 838860800L;
							}
							long num3 = (HostingEnvironment.IsHosted ? (AspNetMemoryMonitor.s_totalPhysical * 3L / 5L) : AspNetMemoryMonitor.s_totalPhysical);
							num = Math.Min(num3, num2);
						}
						else
						{
							num = (flag ? 1099511627776L : 838860800L);
						}
					}
					Interlocked.Exchange(ref AspNetMemoryMonitor.s_processPrivateBytesLimit, num);
				}
				return num;
			}
		}

		// Token: 0x17001B0A RID: 6922
		// (get) Token: 0x06005C50 RID: 23632 RVA: 0x0013F522 File Offset: 0x0013D722
		internal static long PhysicalMemoryPercentageLimit
		{
			get
			{
				if (AspNetMemoryMonitor._firstMemoryMonitor != null && AspNetMemoryMonitor._firstMemoryMonitor._lowMemoryMonitor != null)
				{
					return (long)AspNetMemoryMonitor._firstMemoryMonitor._lowMemoryMonitor.PressureHigh;
				}
				return 0L;
			}
		}

		/// <summary>Gets or sets the default low-memory observer. Setting this property unsubscribes the 'default' observer that was there before. There can only be one 'default.' To provide additional observers, use the <see cref="Overload:System.Web.Hosting.AspNetMemoryMonitor.Subscribe" /> method.</summary>
		// Token: 0x17001B0B RID: 6923
		// (get) Token: 0x06005C51 RID: 23633 RVA: 0x0013F54A File Offset: 0x0013D74A
		// (set) Token: 0x06005C52 RID: 23634 RVA: 0x0013F552 File Offset: 0x0013D752
		public IObserver<LowPhysicalMemoryInfo> DefaultLowPhysicalMemoryObserver
		{
			get
			{
				return this._defaultLowMemObserver;
			}
			set
			{
				if (this._defaultLowMemSubscription != null)
				{
					this._defaultLowMemSubscription.Dispose();
					this._defaultLowMemSubscription = null;
				}
				this._defaultLowMemObserver = null;
				if (value != null)
				{
					this._defaultLowMemObserver = value;
					this._defaultLowMemSubscription = this.Subscribe(value);
				}
			}
		}

		/// <summary>Gets or sets the default recycle limit observer. Setting this property unsubscribes the 'default' observer that was there before. There can only be one 'default.' To provide additional observers, use the <see cref="Overload:System.Web.Hosting.AspNetMemoryMonitor.Subscribe" /> method.</summary>
		// Token: 0x17001B0C RID: 6924
		// (get) Token: 0x06005C53 RID: 23635 RVA: 0x0013F58C File Offset: 0x0013D78C
		// (set) Token: 0x06005C54 RID: 23636 RVA: 0x0013F594 File Offset: 0x0013D794
		public IObserver<RecycleLimitInfo> DefaultRecycleLimitObserver
		{
			get
			{
				return this._defaultRecycleObserver;
			}
			set
			{
				if (this._defaultRecycleSubscription != null)
				{
					this._defaultRecycleSubscription.Dispose();
					this._defaultRecycleSubscription = null;
				}
				this._defaultRecycleObserver = null;
				if (value != null)
				{
					this._defaultRecycleObserver = value;
					this._defaultRecycleSubscription = this.Subscribe(value);
				}
			}
		}

		// Token: 0x06005C55 RID: 23637 RVA: 0x0013F5D0 File Offset: 0x0013D7D0
		static AspNetMemoryMonitor()
		{
			UnsafeNativeMethods.MEMORYSTATUSEX memorystatusex = default(UnsafeNativeMethods.MEMORYSTATUSEX);
			memorystatusex.Init();
			if (UnsafeNativeMethods.GlobalMemoryStatusEx(ref memorystatusex) != 0)
			{
				AspNetMemoryMonitor.s_totalPhysical = memorystatusex.ullTotalPhys;
				AspNetMemoryMonitor.s_totalVirtual = memorystatusex.ullTotalVirtual;
			}
		}

		// Token: 0x06005C56 RID: 23638 RVA: 0x0013F620 File Offset: 0x0013D820
		internal AspNetMemoryMonitor()
		{
			this._recycleMonitor = new RecycleLimitMonitor();
			this.DefaultRecycleLimitObserver = new RecycleLimitObserver();
			this._lowMemoryMonitor = new LowPhysicalMemoryMonitor();
			this.DefaultLowPhysicalMemoryObserver = new LowPhysicalMemoryObserver();
			if (AspNetMemoryMonitor._firstMemoryMonitor == null)
			{
				AspNetMemoryMonitor._firstMemoryMonitor = this;
			}
		}

		/// <summary>Subscribes a low-memory observer in addition to the default low-memory observer.</summary>
		/// <param name="observer">The low-memory observer to subscribe to.</param>
		// Token: 0x06005C57 RID: 23639 RVA: 0x0013F66C File Offset: 0x0013D86C
		public IDisposable Subscribe(IObserver<LowPhysicalMemoryInfo> observer)
		{
			if (this._lowMemoryMonitor != null)
			{
				this._lowMemoryMonitor.Subscribe(observer);
			}
			return new AspNetMemoryMonitor.Unsubscriber(delegate
			{
				this._lowMemoryMonitor.Unsubscribe(observer);
			});
		}

		/// <summary>Subscribes a recycle limit observer in addition to the default recycle limit observer.</summary>
		/// <param name="observer">The recycle limit observer to subscribe to.</param>
		// Token: 0x06005C58 RID: 23640 RVA: 0x0013F6B8 File Offset: 0x0013D8B8
		public IDisposable Subscribe(IObserver<RecycleLimitInfo> observer)
		{
			if (this._recycleMonitor != null)
			{
				this._recycleMonitor.Subscribe(observer);
			}
			return new AspNetMemoryMonitor.Unsubscriber(delegate
			{
				this._recycleMonitor.Unsubscribe(observer);
			});
		}

		/// <summary>Start monitoring and firing notifications.</summary>
		// Token: 0x06005C59 RID: 23641 RVA: 0x0013F703 File Offset: 0x0013D903
		public void Start()
		{
			this._recycleMonitor.Start();
			this._lowMemoryMonitor.Start();
		}

		/// <summary>Stop monitoring and firing notifications.</summary>
		// Token: 0x06005C5A RID: 23642 RVA: 0x0013F71B File Offset: 0x0013D91B
		public void Stop()
		{
			this._recycleMonitor.Stop();
			this._lowMemoryMonitor.Stop();
		}

		/// <summary>Releases all resources used by the memory monitor.</summary>
		// Token: 0x06005C5B RID: 23643 RVA: 0x0013F733 File Offset: 0x0013D933
		public void Dispose()
		{
			this.DefaultLowPhysicalMemoryObserver = null;
			this.DefaultRecycleLimitObserver = null;
			this._recycleMonitor.Dispose();
		}

		// Token: 0x04003098 RID: 12440
		internal const long TERABYTE = 1099511627776L;

		// Token: 0x04003099 RID: 12441
		internal const long GIGABYTE = 1073741824L;

		// Token: 0x0400309A RID: 12442
		internal const long MEGABYTE = 1048576L;

		// Token: 0x0400309B RID: 12443
		internal const long KILOBYTE = 1024L;

		// Token: 0x0400309C RID: 12444
		internal const long PRIVATE_BYTES_LIMIT_2GB = 838860800L;

		// Token: 0x0400309D RID: 12445
		internal const long PRIVATE_BYTES_LIMIT_3GB = 1887436800L;

		// Token: 0x0400309E RID: 12446
		internal const long PRIVATE_BYTES_LIMIT_64BIT = 1099511627776L;

		// Token: 0x0400309F RID: 12447
		internal static long s_totalPhysical;

		// Token: 0x040030A0 RID: 12448
		internal static long s_totalVirtual;

		// Token: 0x040030A1 RID: 12449
		internal static long s_processPrivateBytesLimit = -1L;

		// Token: 0x040030A2 RID: 12450
		internal static long s_configuredProcessMemoryLimit = 0L;

		// Token: 0x040030A3 RID: 12451
		private static AspNetMemoryMonitor _firstMemoryMonitor = null;

		// Token: 0x040030A4 RID: 12452
		private RecycleLimitMonitor _recycleMonitor;

		// Token: 0x040030A5 RID: 12453
		private IObserver<RecycleLimitInfo> _defaultRecycleObserver;

		// Token: 0x040030A6 RID: 12454
		private IDisposable _defaultRecycleSubscription;

		// Token: 0x040030A7 RID: 12455
		private LowPhysicalMemoryMonitor _lowMemoryMonitor;

		// Token: 0x040030A8 RID: 12456
		private IObserver<LowPhysicalMemoryInfo> _defaultLowMemObserver;

		// Token: 0x040030A9 RID: 12457
		private IDisposable _defaultLowMemSubscription;

		// Token: 0x02000A4A RID: 2634
		private class Unsubscriber : IDisposable
		{
			// Token: 0x06006E9A RID: 28314 RVA: 0x00189E36 File Offset: 0x00188036
			public Unsubscriber(Action unsubscribeAction)
			{
				this._unsub = unsubscribeAction;
			}

			// Token: 0x06006E9B RID: 28315 RVA: 0x00189E45 File Offset: 0x00188045
			public void Dispose()
			{
				if (this._unsub != null)
				{
					this._unsub();
				}
			}

			// Token: 0x04003B31 RID: 15153
			private Action _unsub;
		}
	}
}
