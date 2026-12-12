using System;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Well Known Text Constants
	/// </summary>
	// Token: 0x02000067 RID: 103
	internal class WellKnownTextConstants
	{
		/// <summary>
		/// SRID
		/// </summary>
		// Token: 0x040000A4 RID: 164
		internal const string WktSrid = "SRID";

		/// <summary>
		/// POINT
		/// </summary>
		// Token: 0x040000A5 RID: 165
		internal const string WktPoint = "POINT";

		/// <summary>
		/// LINESTRING
		/// </summary>
		// Token: 0x040000A6 RID: 166
		internal const string WktLineString = "LINESTRING";

		/// <summary>
		/// POLYGON
		/// </summary>
		// Token: 0x040000A7 RID: 167
		internal const string WktPolygon = "POLYGON";

		/// <summary>
		/// GEOMETRYCOLLECTION
		/// DEVNOTE: Because there is no inherent Geography support in the WKT specification,
		/// this constant is used for both GeographyCollection and GeometryCollection
		/// </summary>
		// Token: 0x040000A8 RID: 168
		internal const string WktCollection = "GEOMETRYCOLLECTION";

		/// <summary>
		/// MULTIPOINT
		/// </summary>
		// Token: 0x040000A9 RID: 169
		internal const string WktMultiPoint = "MULTIPOINT";

		/// <summary>
		/// MULTILINESTRING
		/// </summary>
		// Token: 0x040000AA RID: 170
		internal const string WktMultiLineString = "MULTILINESTRING";

		/// <summary>
		/// MULTIPOLYGON
		/// </summary>
		// Token: 0x040000AB RID: 171
		internal const string WktMultiPolygon = "MULTIPOLYGON";

		/// <summary>
		/// FULLGLOBE
		/// </summary>
		// Token: 0x040000AC RID: 172
		internal const string WktFullGlobe = "FULLGLOBE";

		/// <summary>
		/// NULL
		/// </summary>
		// Token: 0x040000AD RID: 173
		internal const string WktEmpty = "EMPTY";

		/// <summary>
		/// NULL
		/// </summary>
		// Token: 0x040000AE RID: 174
		internal const string WktNull = "NULL";

		/// <summary>
		/// Equals Operator '='
		/// </summary>
		// Token: 0x040000AF RID: 175
		internal const string WktEquals = "=";

		/// <summary>
		/// Semicolon ';'
		/// </summary>
		// Token: 0x040000B0 RID: 176
		internal const string WktSemiColon = ";";

		/// <summary>
		/// Delimiter ',' + WktWhiteSpace
		/// </summary>
		// Token: 0x040000B1 RID: 177
		internal const string WktDelimiterWithWhiteSpace = ", ";

		/// <summary>
		/// Open Parenthesis '('
		/// </summary>
		// Token: 0x040000B2 RID: 178
		internal const string WktOpenParen = "(";

		/// <summary>
		/// Close Parenthesis ');
		/// </summary>
		// Token: 0x040000B3 RID: 179
		internal const string WktCloseParen = ")";

		/// <summary>
		/// Whitespace ' '
		/// </summary>
		// Token: 0x040000B4 RID: 180
		internal const string WktWhitespace = " ";

		/// <summary>
		/// Period/Dot '.'
		/// </summary>
		// Token: 0x040000B5 RID: 181
		internal const string WktPeriod = ".";
	}
}
