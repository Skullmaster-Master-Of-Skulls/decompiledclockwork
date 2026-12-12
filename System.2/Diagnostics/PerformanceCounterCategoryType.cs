using System;

namespace System.Diagnostics
{
	/// <summary>Indicates whether the performance counter category can have multiple instances.</summary>
	// Token: 0x020004DF RID: 1247
	public enum PerformanceCounterCategoryType
	{
		/// <summary>The instance functionality for the performance counter category is unknown.</summary>
		// Token: 0x040027A4 RID: 10148
		Unknown = -1,
		/// <summary>The performance counter category can have only a single instance.</summary>
		// Token: 0x040027A5 RID: 10149
		SingleInstance,
		/// <summary>The performance counter category can have multiple instances.</summary>
		// Token: 0x040027A6 RID: 10150
		MultiInstance
	}
}
