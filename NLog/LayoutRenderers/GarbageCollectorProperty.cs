using System;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Gets or sets the property of System.GC to retrieve.
	/// </summary>
	// Token: 0x020000D2 RID: 210
	public enum GarbageCollectorProperty
	{
		/// <summary>
		/// Total memory allocated.
		/// </summary>
		// Token: 0x04000185 RID: 389
		TotalMemory,
		/// <summary>
		/// Total memory allocated (perform full garbage collection first).
		/// </summary>
		// Token: 0x04000186 RID: 390
		TotalMemoryForceCollection,
		/// <summary>
		/// Gets the number of Gen0 collections.
		/// </summary>
		// Token: 0x04000187 RID: 391
		CollectionCount0,
		/// <summary>
		/// Gets the number of Gen1 collections.
		/// </summary>
		// Token: 0x04000188 RID: 392
		CollectionCount1,
		/// <summary>
		/// Gets the number of Gen2 collections.
		/// </summary>
		// Token: 0x04000189 RID: 393
		CollectionCount2,
		/// <summary>
		/// Maximum generation number supported by GC.
		/// </summary>
		// Token: 0x0400018A RID: 394
		MaxGeneration
	}
}
