using System;

namespace System.Spatial
{
	/// <summary> Defines a list of allowed OpenGisTypes types.  </summary>
	// Token: 0x02000035 RID: 53
	public enum SpatialType : byte
	{
		/// <summary>
		/// Unknown
		/// </summary>
		// Token: 0x04000020 RID: 32
		Unknown,
		/// <summary>
		/// Point
		/// </summary>
		// Token: 0x04000021 RID: 33
		Point,
		/// <summary>
		/// Line String
		/// </summary>
		// Token: 0x04000022 RID: 34
		LineString,
		/// <summary>
		/// Polygon
		/// </summary>
		// Token: 0x04000023 RID: 35
		Polygon,
		/// <summary>
		/// Multi-Point
		/// </summary>
		// Token: 0x04000024 RID: 36
		MultiPoint,
		/// <summary>
		/// Multi-Line-String
		/// </summary>
		// Token: 0x04000025 RID: 37
		MultiLineString,
		/// <summary>
		/// Multi-Polygon
		/// </summary>
		// Token: 0x04000026 RID: 38
		MultiPolygon,
		/// <summary>
		/// Collection
		/// </summary>
		// Token: 0x04000027 RID: 39
		Collection,
		/// <summary>
		/// Full Globe
		/// </summary>
		// Token: 0x04000028 RID: 40
		FullGlobe = 11
	}
}
