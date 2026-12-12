using System;

namespace System.Web
{
	/// <summary>Provides enumerated values that indicate why a process has shut down.</summary>
	// Token: 0x020000E9 RID: 233
	public enum ProcessShutdownReason
	{
		/// <summary>Indicates that the process has not shut down.</summary>
		// Token: 0x04000566 RID: 1382
		None,
		/// <summary>Indicates that the process shut down unexpectedly.</summary>
		// Token: 0x04000567 RID: 1383
		Unexpected,
		/// <summary>Indicates that requests executed by the process exceeded the allowable limit.</summary>
		// Token: 0x04000568 RID: 1384
		RequestsLimit,
		/// <summary>Indicates that requests assigned to the process exceeded the allowable number in the queue.</summary>
		// Token: 0x04000569 RID: 1385
		RequestQueueLimit,
		/// <summary>Indicates that the process restarted because it was active longer than allowed.</summary>
		// Token: 0x0400056A RID: 1386
		Timeout,
		/// <summary>Indicates that the process exceeded the allowable idle time.</summary>
		// Token: 0x0400056B RID: 1387
		IdleTimeout,
		/// <summary>Indicates that the process exceeded the per-process memory limit.</summary>
		// Token: 0x0400056C RID: 1388
		MemoryLimitExceeded,
		/// <summary>Indicates that the worker process did not respond to a ping from the Internet Information Services (IIS) process.</summary>
		// Token: 0x0400056D RID: 1389
		PingFailed,
		/// <summary>Indicates that a deadlock was suspected because the response time limit was exceeded with requests in the queue.</summary>
		// Token: 0x0400056E RID: 1390
		DeadlockSuspected
	}
}
