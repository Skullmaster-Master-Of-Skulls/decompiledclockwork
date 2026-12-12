using System;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Gml Constants
	/// </summary>
	// Token: 0x02000066 RID: 102
	internal class GmlConstants
	{
		/// <summary>
		/// Gml Namespace
		/// </summary>
		// Token: 0x04000080 RID: 128
		internal const string GmlNamespace = "http://www.opengis.net/gml";

		/// <summary>
		/// FullGlobe namespace
		/// </summary>
		// Token: 0x04000081 RID: 129
		internal const string FullGlobeNamespace = "http://schemas.microsoft.com/sqlserver/2011/geography";

		/// <summary>
		/// Gml Prefix
		/// </summary>
		// Token: 0x04000082 RID: 130
		internal const string GmlPrefix = "gml";

		/// <summary>
		/// System reference attribute name
		/// </summary>
		// Token: 0x04000083 RID: 131
		internal const string SrsName = "srsName";

		/// <summary>
		/// gml:id attribute name
		/// </summary>
		// Token: 0x04000084 RID: 132
		internal const string IdName = "id";

		/// <summary>
		/// System Reference Prefix
		/// </summary>
		// Token: 0x04000085 RID: 133
		internal const string SrsPrefix = "http://www.opengis.net/def/crs/EPSG/0/";

		/// <summary>
		/// Gml representation of a point
		/// </summary>
		// Token: 0x04000086 RID: 134
		internal const string Position = "pos";

		/// <summary>
		/// The Gml:name element name
		/// </summary>
		// Token: 0x04000087 RID: 135
		internal const string Name = "name";

		/// <summary>
		/// the Gml:Description element name
		/// </summary>
		// Token: 0x04000088 RID: 136
		internal const string Description = "description";

		/// <summary>
		/// the metadata property element name
		/// </summary>
		// Token: 0x04000089 RID: 137
		internal const string MetadataProperty = "metaDataProperty";

		/// <summary>
		/// Description Reference element name
		/// </summary>
		// Token: 0x0400008A RID: 138
		internal const string DescriptionReference = "descriptionReference";

		/// <summary>
		/// identifier element name
		/// </summary>
		// Token: 0x0400008B RID: 139
		internal const string IdentifierElement = "identifier";

		/// <summary>
		/// Gml representation of a point
		/// </summary>
		// Token: 0x0400008C RID: 140
		internal const string PointProperty = "pointProperty";

		/// <summary>
		/// Gml representation of a point array
		/// </summary>
		// Token: 0x0400008D RID: 141
		internal const string PositionList = "posList";

		/// <summary>
		/// Gml Point
		/// </summary>
		// Token: 0x0400008E RID: 142
		internal const string Point = "Point";

		/// <summary>
		/// Gml representation of a linestring
		/// </summary>
		// Token: 0x0400008F RID: 143
		internal const string LineString = "LineString";

		/// <summary>
		/// Gml Polygon
		/// </summary>
		// Token: 0x04000090 RID: 144
		internal const string Polygon = "Polygon";

		/// <summary>
		/// Gml MultiPoint
		/// </summary>
		// Token: 0x04000091 RID: 145
		internal const string MultiPoint = "MultiPoint";

		/// <summary>
		/// Gml MultiLineString
		/// </summary>
		// Token: 0x04000092 RID: 146
		internal const string MultiLineString = "MultiCurve";

		/// <summary>
		/// Gml MultiPolygon
		/// </summary>
		// Token: 0x04000093 RID: 147
		internal const string MultiPolygon = "MultiSurface";

		/// <summary>
		/// Gml Collection
		/// </summary>
		// Token: 0x04000094 RID: 148
		internal const string Collection = "MultiGeometry";

		/// <summary>
		/// Gml FullGlobe
		/// </summary>
		// Token: 0x04000095 RID: 149
		internal const string FullGlobe = "FullGlobe";

		/// <summary>
		/// Gml Polygon exterior ring
		/// </summary>
		// Token: 0x04000096 RID: 150
		internal const string ExteriorRing = "exterior";

		/// <summary>
		/// Gml Polygon interior ring
		/// </summary>
		// Token: 0x04000097 RID: 151
		internal const string InteriorRing = "interior";

		/// <summary>
		/// Gml Ring
		/// </summary>
		// Token: 0x04000098 RID: 152
		internal const string LinearRing = "LinearRing";

		/// <summary>
		/// Member Tag for MultiPoint
		/// </summary>
		// Token: 0x04000099 RID: 153
		internal const string PointMember = "pointMember";

		/// <summary>
		/// Members Tag for MultiPoint
		/// </summary>
		// Token: 0x0400009A RID: 154
		internal const string PointMembers = "pointMembers";

		/// <summary>
		/// Member Tag for MultiLineString
		/// </summary>
		// Token: 0x0400009B RID: 155
		internal const string LineStringMember = "curveMember";

		/// <summary>
		/// Members Tag for MultiLineString
		/// </summary>
		// Token: 0x0400009C RID: 156
		internal const string LineStringMembers = "curveMembers";

		/// <summary>
		/// Member Tag for MultiPolygon
		/// </summary>
		// Token: 0x0400009D RID: 157
		internal const string PolygonMember = "surfaceMember";

		/// <summary>
		/// Members Tag for MultiPolygon
		/// </summary>
		// Token: 0x0400009E RID: 158
		internal const string PolygonMembers = "surfaceMembers";

		/// <summary>
		/// Member Tag for Collection
		/// </summary>
		// Token: 0x0400009F RID: 159
		internal const string CollectionMember = "geometryMember";

		/// <summary>
		/// Members Tag for Collection
		/// </summary>
		// Token: 0x040000A0 RID: 160
		internal const string CollectionMembers = "geometryMembers";

		/// <summary>
		/// Attribute name for Axis Labels
		/// </summary>
		// Token: 0x040000A1 RID: 161
		internal const string AxisLabels = "axisLabels";

		/// <summary>
		/// Attribute name for unit of measure labels
		/// </summary>
		// Token: 0x040000A2 RID: 162
		internal const string UomLabels = "uomLabels";

		/// <summary>
		/// Attribute name for count 
		/// </summary>
		// Token: 0x040000A3 RID: 163
		internal const string Count = "count";
	}
}
