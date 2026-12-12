using System;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Defines the members that may be found in a GeoJSON object.
	/// </summary>
	// Token: 0x02000081 RID: 129
	internal enum GeoJsonMember
	{
		/// <summary>
		/// "type" member in a GeoJSON object.
		/// </summary>
		// Token: 0x040000F1 RID: 241
		Type,
		/// <summary>
		/// "coordinates" member in GeoJSON object.
		/// </summary>
		// Token: 0x040000F2 RID: 242
		Coordinates,
		/// <summary>
		/// "geometries" member in GeoJSON object.
		/// </summary>
		// Token: 0x040000F3 RID: 243
		Geometries,
		/// <summary>
		/// "crs" member in GeoJSON object.
		/// </summary>
		// Token: 0x040000F4 RID: 244
		Crs,
		/// <summary>
		/// 'properties' member in GeoJSON object
		/// </summary>
		// Token: 0x040000F5 RID: 245
		Properties,
		/// <summary>
		/// 'name' member in GeoJSON object
		/// </summary>
		// Token: 0x040000F6 RID: 246
		Name
	}
}
