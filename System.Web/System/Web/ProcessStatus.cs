using System;

namespace System.Web
{
	/// <summary>Provides enumerated values that indicate the current status of a process.</summary>
	// Token: 0x020000E8 RID: 232
	public enum ProcessStatus
	{
		/// <summary>Indicates that the process is running.</summary>
		// Token: 0x04000561 RID: 1377
		Alive = 1,
		/// <summary>Indicates that the process has begun to shut down.</summary>
		// Token: 0x04000562 RID: 1378
		ShuttingDown,
		/// <summary>Indicates that the process has shut down normally after receiving a shutdown message from the Internet Information Services (IIS) process.</summary>
		// Token: 0x04000563 RID: 1379
		ShutDown,
		/// <summary>Indicates that the process was forced to terminate by the Internet Information Services (IIS) process.</summary>
		// Token: 0x04000564 RID: 1380
		Terminated
	}
}
