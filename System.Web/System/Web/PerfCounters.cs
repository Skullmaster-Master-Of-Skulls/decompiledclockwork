using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000E5 RID: 229
	internal sealed class PerfCounters
	{
		// Token: 0x06000E41 RID: 3649 RVA: 0x000030B5 File Offset: 0x000012B5
		private PerfCounters()
		{
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x000287C5 File Offset: 0x000269C5
		internal static void Open(string appName)
		{
			PerfCounters.OpenCounter(appName);
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x000287CD File Offset: 0x000269CD
		internal static void OpenStateCounters()
		{
			PerfCounters.OpenCounter(null);
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000287D8 File Offset: 0x000269D8
		private static void OpenCounter(string appName)
		{
			try
			{
				if (HttpRuntime.IsEngineLoaded)
				{
					if (PerfCounters._global == IntPtr.Zero)
					{
						PerfCounters._global = UnsafeNativeMethods.PerfOpenGlobalCounters();
					}
					if (appName == null)
					{
						if (PerfCounters._stateService == IntPtr.Zero)
						{
							PerfCounters._stateService = UnsafeNativeMethods.PerfOpenStateCounters();
						}
					}
					else if (appName != null)
					{
						PerfCounters._instance = UnsafeNativeMethods.PerfOpenAppCounters(appName);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0002884C File Offset: 0x00026A4C
		internal static void IncrementCounter(AppPerfCounter counter)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfIncrementCounter(PerfCounters._instance.UnsafeHandle, (int)counter);
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x00028865 File Offset: 0x00026A65
		internal static void DecrementCounter(AppPerfCounter counter)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfDecrementCounter(PerfCounters._instance.UnsafeHandle, (int)counter);
			}
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0002887E File Offset: 0x00026A7E
		internal static void IncrementCounterEx(AppPerfCounter counter, int delta)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfIncrementCounterEx(PerfCounters._instance.UnsafeHandle, (int)counter, delta);
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00028898 File Offset: 0x00026A98
		internal static void SetCounter(AppPerfCounter counter, int value)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfSetCounter(PerfCounters._instance.UnsafeHandle, (int)counter, value);
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000288B2 File Offset: 0x00026AB2
		internal static int GetGlobalCounter(GlobalPerfCounter counter)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				return UnsafeNativeMethods.PerfGetCounter(PerfCounters._global, (int)counter);
			}
			return -1;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000288D2 File Offset: 0x00026AD2
		internal static void IncrementGlobalCounter(GlobalPerfCounter counter)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				UnsafeNativeMethods.PerfIncrementCounter(PerfCounters._global, (int)counter);
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000288F0 File Offset: 0x00026AF0
		internal static void DecrementGlobalCounter(GlobalPerfCounter counter)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				UnsafeNativeMethods.PerfDecrementCounter(PerfCounters._global, (int)counter);
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0002890E File Offset: 0x00026B0E
		internal static void SetGlobalCounter(GlobalPerfCounter counter, int value)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				UnsafeNativeMethods.PerfSetCounter(PerfCounters._global, (int)counter, value);
			}
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00028930 File Offset: 0x00026B30
		internal static void IncrementStateServiceCounter(StateServicePerfCounter counter)
		{
			if (PerfCounters._stateService == IntPtr.Zero)
			{
				return;
			}
			UnsafeNativeMethods.PerfIncrementCounter(PerfCounters._stateService, (int)counter);
			switch (counter)
			{
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ACTIVE);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ABANDONED);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TIMED_OUT);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TOTAL);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00028994 File Offset: 0x00026B94
		internal static void DecrementStateServiceCounter(StateServicePerfCounter counter)
		{
			if (PerfCounters._stateService == IntPtr.Zero)
			{
				return;
			}
			UnsafeNativeMethods.PerfDecrementCounter(PerfCounters._stateService, (int)counter);
			switch (counter)
			{
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ACTIVE);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ABANDONED);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TIMED_OUT);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TOTAL);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000289F8 File Offset: 0x00026BF8
		internal static void SetStateServiceCounter(StateServicePerfCounter counter, int value)
		{
			if (PerfCounters._stateService == IntPtr.Zero)
			{
				return;
			}
			UnsafeNativeMethods.PerfSetCounter(PerfCounters._stateService, (int)counter, value);
			switch (counter)
			{
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ACTIVE, value);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ABANDONED, value);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TIMED_OUT, value);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TOTAL, value);
				return;
			default:
				return;
			}
		}

		// Token: 0x04000558 RID: 1368
		internal static readonly IPerfCounters Instance = new PerfCounters.PerfCountersInstance();

		// Token: 0x04000559 RID: 1369
		private static PerfInstanceDataHandle _instance = null;

		// Token: 0x0400055A RID: 1370
		private static IntPtr _global = IntPtr.Zero;

		// Token: 0x0400055B RID: 1371
		private static IntPtr _stateService = IntPtr.Zero;

		// Token: 0x020008E8 RID: 2280
		private sealed class PerfCountersInstance : IPerfCounters
		{
			// Token: 0x06006851 RID: 26705 RVA: 0x00173970 File Offset: 0x00171B70
			public void IncrementCounter(AppPerfCounter counter)
			{
				PerfCounters.IncrementCounter(counter);
			}

			// Token: 0x06006852 RID: 26706 RVA: 0x00173978 File Offset: 0x00171B78
			public void IncrementCounter(AppPerfCounter counter, int value)
			{
				PerfCounters.IncrementCounterEx(counter, value);
			}

			// Token: 0x06006853 RID: 26707 RVA: 0x00173981 File Offset: 0x00171B81
			public void DecrementCounter(AppPerfCounter counter)
			{
				PerfCounters.DecrementCounter(counter);
			}

			// Token: 0x06006854 RID: 26708 RVA: 0x00173989 File Offset: 0x00171B89
			public void SetCounter(AppPerfCounter counter, int value)
			{
				PerfCounters.SetCounter(counter, value);
			}
		}
	}
}
