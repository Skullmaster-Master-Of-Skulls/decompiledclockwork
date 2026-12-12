using System;

namespace System.Web.Optimization
{
	/// <summary> OptimizationMode used by IgnoreList and FileExtensionReplacement. </summary>
	// Token: 0x02000025 RID: 37
	public enum OptimizationMode
	{
		/// <summary> Always: Always ignore </summary>
		// Token: 0x04000063 RID: 99
		Always,
		/// <summary> WhenEnabled: Only when BundleTable.EnableOptimization = true </summary>
		// Token: 0x04000064 RID: 100
		WhenEnabled,
		/// <summary> WhenDisabled: Only when BundleTable.EnableOptimization = false </summary>
		// Token: 0x04000065 RID: 101
		WhenDisabled
	}
}
