using System;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Constants for the GeoJSON format
	/// See http://geojson.org/geojson-spec.html for full details on GeoJson format.
	/// </summary>
	// Token: 0x02000082 RID: 130
	internal static class GeoJsonConstants
	{
		/// <summary>
		/// Name of the type member that identifies the spatial type.
		/// </summary>
		// Token: 0x040000F7 RID: 247
		internal const string TypeMemberName = "type";

		/// <summary>
		/// Value of the type member for Point values.
		/// </summary>
		// Token: 0x040000F8 RID: 248
		internal const string TypeMemberValuePoint = "Point";

		/// <summary>
		/// Value of the type member for LineString values.
		/// </summary>
		// Token: 0x040000F9 RID: 249
		internal const string TypeMemberValueLineString = "LineString";

		/// <summary>
		/// Value of the type member for Polygon values.
		/// </summary>
		// Token: 0x040000FA RID: 250
		internal const string TypeMemberValuePolygon = "Polygon";

		/// <summary>
		/// Value of the type member for MultiPoint values.
		/// </summary>
		// Token: 0x040000FB RID: 251
		internal const string TypeMemberValueMultiPoint = "MultiPoint";

		/// <summary>
		/// Value of the type member for MultiLineString values.
		/// </summary>
		// Token: 0x040000FC RID: 252
		internal const string TypeMemberValueMultiLineString = "MultiLineString";

		/// <summary>
		/// Value of the type member for MultiPolygon values.
		/// </summary>
		// Token: 0x040000FD RID: 253
		internal const string TypeMemberValueMultiPolygon = "MultiPolygon";

		/// <summary>
		/// Value of the type member for GeometryCollection values.
		/// </summary>
		// Token: 0x040000FE RID: 254
		internal const string TypeMemberValueGeometryCollection = "GeometryCollection";

		/// <summary>
		/// Name of the coordinates member that contains the spatial data.
		/// </summary>
		// Token: 0x040000FF RID: 255
		internal const string CoordinatesMemberName = "coordinates";

		/// <summary>
		/// Name of the geometries member that contains the spatial data.
		/// </summary>
		// Token: 0x04000100 RID: 256
		internal const string GeometriesMemberName = "geometries";

		/// <summary>
		/// Name of the crs member that contains the coordinate reference system details.
		/// </summary>
		// Token: 0x04000101 RID: 257
		internal const string CrsMemberName = "crs";

		/// <summary>
		/// Value of the type member inside of the crs object.
		/// </summary>
		// Token: 0x04000102 RID: 258
		internal const string CrsTypeMemberValue = "name";

		/// <summary>
		/// Name of the name member inside of the properties member in the crs object.
		/// </summary>
		// Token: 0x04000103 RID: 259
		internal const string CrsNameMemberName = "name";

		/// <summary>
		/// Name of the properties member inside of the crs object.
		/// </summary>
		// Token: 0x04000104 RID: 260
		internal const string CrsPropertiesMemberName = "properties";

		/// <summary>
		/// Prefix to use when specifying the coordinate reference system inside the crs object.
		/// </summary>
		// Token: 0x04000105 RID: 261
		internal const string CrsValuePrefix = "EPSG";
	}
}
