using System;
using System.Threading;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000055 RID: 85
	internal class ThreadTimeoutManager : TimeoutManager
	{
		// Token: 0x06000312 RID: 786 RVA: 0x0000C1A4 File Offset: 0x0000B1A4
		internal ThreadTimeoutManager()
			: base(new TimeSpan(0, 0, 15))
		{
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000C1B5 File Offset: 0x0000B1B5
		internal ThreadTimeoutManager(TimeSpan timerPeriod)
			: base(timerPeriod)
		{
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000C1C0 File Offset: 0x0000B1C0
		internal ThreadTimeoutEntry Add(Thread thread, TimeSpan lifetime)
		{
			ThreadTimeoutEntry threadTimeoutEntry = new ThreadTimeoutEntry(thread, lifetime);
			base.AddEntry(threadTimeoutEntry);
			return threadTimeoutEntry;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000C1DD File Offset: 0x0000B1DD
		internal void Remove(ThreadTimeoutEntry entry)
		{
			base.RemoveEntry(entry);
		}
	}
}
