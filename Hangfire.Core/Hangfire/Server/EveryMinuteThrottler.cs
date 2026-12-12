using System;
using System.Threading;

namespace Hangfire.Server
{
	// Token: 0x02000078 RID: 120
	internal class EveryMinuteThrottler : IThrottler
	{
		// Token: 0x060003DA RID: 986 RVA: 0x00009AA8 File Offset: 0x00007CA8
		public void Throttle(CancellationToken token)
		{
			while (DateTime.Now.Second != 0)
			{
				EveryMinuteThrottler.WaitASecondOrThrowIfCanceled(token);
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00009AD4 File Offset: 0x00007CD4
		public void Delay(CancellationToken token)
		{
			EveryMinuteThrottler.WaitASecondOrThrowIfCanceled(token);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00009ADC File Offset: 0x00007CDC
		private static void WaitASecondOrThrowIfCanceled(CancellationToken token)
		{
			token.WaitHandle.WaitOne(TimeSpan.FromSeconds(1.0));
			token.ThrowIfCancellationRequested();
		}
	}
}
