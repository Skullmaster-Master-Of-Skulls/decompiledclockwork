using System;
using System.Collections.Generic;

namespace System.Threading
{
	// Token: 0x02000012 RID: 18
	internal static class TimerManager
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00003044 File Offset: 0x00001244
		public static void Add(Timer timer)
		{
			lock (TimerManager.s_rootedTimers)
			{
				TimerManager.s_rootedTimers.Add(timer, null);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000308C File Offset: 0x0000128C
		public static void Remove(Timer timer)
		{
			lock (TimerManager.s_rootedTimers)
			{
				TimerManager.s_rootedTimers.Remove(timer);
			}
		}

		// Token: 0x04000019 RID: 25
		private static Dictionary<Timer, object> s_rootedTimers = new Dictionary<Timer, object>();
	}
}
