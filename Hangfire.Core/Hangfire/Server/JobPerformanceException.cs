using System;

namespace Hangfire.Server
{
	// Token: 0x02000085 RID: 133
	public class JobPerformanceException : Exception
	{
		// Token: 0x0600040D RID: 1037 RVA: 0x0000A710 File Offset: 0x00008910
		public JobPerformanceException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
