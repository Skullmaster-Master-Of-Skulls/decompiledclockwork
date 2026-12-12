using System;

namespace System.Spatial
{
	/// <summary>
	/// Base class for Spatial Type Validator implementations
	/// </summary>
	// Token: 0x0200003E RID: 62
	public static class SpatialValidator
	{
		/// <summary>Creates the currently registered SpatialValidator implementation.</summary>
		/// <returns>The created SpatialValidator.</returns>
		// Token: 0x0600019C RID: 412 RVA: 0x00004D35 File Offset: 0x00002F35
		public static SpatialPipeline Create()
		{
			return SpatialImplementation.CurrentImplementation.CreateValidator();
		}
	}
}
