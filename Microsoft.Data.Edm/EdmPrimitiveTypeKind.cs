using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Enumerates the kinds of Edm Primitives.
	/// </summary>
	// Token: 0x020001B7 RID: 439
	public enum EdmPrimitiveTypeKind
	{
		/// <summary>
		/// Represents a primitive type of unknown kind.
		/// </summary>
		// Token: 0x040004C1 RID: 1217
		None,
		/// <summary>
		/// Represents a Binary type.
		/// </summary>
		// Token: 0x040004C2 RID: 1218
		Binary,
		/// <summary>
		/// Represents a Boolean type.
		/// </summary>
		// Token: 0x040004C3 RID: 1219
		Boolean,
		/// <summary>
		/// Represents a Byte type.
		/// </summary>
		// Token: 0x040004C4 RID: 1220
		Byte,
		/// <summary>
		/// Represents a DateTime type.
		/// </summary>
		// Token: 0x040004C5 RID: 1221
		DateTime,
		/// <summary>
		/// Represents a DateTimeOffset type.
		/// </summary>
		// Token: 0x040004C6 RID: 1222
		DateTimeOffset,
		/// <summary>
		/// Represents a Decimal type.
		/// </summary>
		// Token: 0x040004C7 RID: 1223
		Decimal,
		/// <summary>
		/// Represents a Double type.
		/// </summary>
		// Token: 0x040004C8 RID: 1224
		Double,
		/// <summary>
		/// Represents a Guid type.
		/// </summary>
		// Token: 0x040004C9 RID: 1225
		Guid,
		/// <summary>
		/// Represents a Int16 type.
		/// </summary>
		// Token: 0x040004CA RID: 1226
		Int16,
		/// <summary>
		/// Represents a Int32 type.
		/// </summary>
		// Token: 0x040004CB RID: 1227
		Int32,
		/// <summary>
		/// Represents a Int64 type.
		/// </summary>
		// Token: 0x040004CC RID: 1228
		Int64,
		/// <summary>
		/// Represents a SByte type.
		/// </summary>
		// Token: 0x040004CD RID: 1229
		SByte,
		/// <summary>
		/// Represents a Single type.
		/// </summary>
		// Token: 0x040004CE RID: 1230
		Single,
		/// <summary>
		/// Represents a String type.
		/// </summary>
		// Token: 0x040004CF RID: 1231
		String,
		/// <summary>
		/// Represents a Stream type.
		/// </summary>
		// Token: 0x040004D0 RID: 1232
		Stream,
		/// <summary>
		/// Represents a Time type.
		/// </summary>
		// Token: 0x040004D1 RID: 1233
		Time,
		/// <summary>
		/// Represents an arbitrary Geography type.
		/// </summary>
		// Token: 0x040004D2 RID: 1234
		Geography,
		/// <summary>
		/// Represents a geography Point type.
		/// </summary>
		// Token: 0x040004D3 RID: 1235
		GeographyPoint,
		/// <summary>
		/// Represents a geography LineString type.
		/// </summary>
		// Token: 0x040004D4 RID: 1236
		GeographyLineString,
		/// <summary>
		/// Represents a geography Polygon type.
		/// </summary>
		// Token: 0x040004D5 RID: 1237
		GeographyPolygon,
		/// <summary>
		/// Represents a geography GeographyCollection type.
		/// </summary>
		// Token: 0x040004D6 RID: 1238
		GeographyCollection,
		/// <summary>
		/// Represents a geography MultiPolygon type.
		/// </summary>
		// Token: 0x040004D7 RID: 1239
		GeographyMultiPolygon,
		/// <summary>
		/// Represents a geography MultiLineString type.
		/// </summary>
		// Token: 0x040004D8 RID: 1240
		GeographyMultiLineString,
		/// <summary>
		/// Represents a geography MultiPoint type.
		/// </summary>
		// Token: 0x040004D9 RID: 1241
		GeographyMultiPoint,
		/// <summary>
		/// Represents an arbitrary Geometry type.
		/// </summary>
		// Token: 0x040004DA RID: 1242
		Geometry,
		/// <summary>
		/// Represents a geometry Point type.
		/// </summary>
		// Token: 0x040004DB RID: 1243
		GeometryPoint,
		/// <summary>
		/// Represents a geometry LineString type.
		/// </summary>
		// Token: 0x040004DC RID: 1244
		GeometryLineString,
		/// <summary>
		/// Represents a geometry Polygon type.
		/// </summary>
		// Token: 0x040004DD RID: 1245
		GeometryPolygon,
		/// <summary>
		/// Represents a geometry GeometryCollection type.
		/// </summary>
		// Token: 0x040004DE RID: 1246
		GeometryCollection,
		/// <summary>
		/// Represents a geometry MultiPolygon type.
		/// </summary>
		// Token: 0x040004DF RID: 1247
		GeometryMultiPolygon,
		/// <summary>
		/// Represents a geometry MultiLineString type.
		/// </summary>
		// Token: 0x040004E0 RID: 1248
		GeometryMultiLineString,
		/// <summary>
		/// Represents a geometry MultiPoint type.
		/// </summary>
		// Token: 0x040004E1 RID: 1249
		GeometryMultiPoint
	}
}
