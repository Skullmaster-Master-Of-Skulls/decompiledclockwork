using System;

namespace System.Diagnostics
{
	/// <summary>Specifies the lifetime of a performance counter instance.</summary>
	// Token: 0x020004E0 RID: 1248
	public enum PerformanceCounterInstanceLifetime
	{
		/// <summary>Remove the performance counter instance when no counters are using the process category.</summary>
		// Token: 0x040027A8 RID: 10152
		Global,
		/// <summary>Remove the performance counter instance when the process is closed.</summary>
		// Token: 0x040027A9 RID: 10153
		Process
	}
}
