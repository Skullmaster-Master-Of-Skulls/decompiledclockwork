using System;

namespace System.Net
{
	// Token: 0x020001E5 RID: 485
	internal class RequestLifetimeSetter
	{
		// Token: 0x060012D0 RID: 4816 RVA: 0x00063C56 File Offset: 0x00061E56
		internal RequestLifetimeSetter(long requestStartTimestamp)
		{
			this.m_RequestStartTimestamp = requestStartTimestamp;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00063C65 File Offset: 0x00061E65
		internal static void Report(RequestLifetimeSetter tracker)
		{
			if (tracker != null)
			{
				NetworkingPerfCounters.Instance.IncrementAverage(NetworkingPerfCounterName.HttpWebRequestAvgLifeTime, tracker.m_RequestStartTimestamp);
			}
		}

		// Token: 0x04001519 RID: 5401
		private long m_RequestStartTimestamp;
	}
}
