using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder.Spatial
{
	/// <summary>
	/// Provides an API to construct <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s that invoke spatial realted canonical EDM functions, and, where appropriate, allows that API to be accessed as extension methods on the expression type itself.
	/// </summary>
	// Token: 0x02000121 RID: 289
	public static class SpatialEdmFunctions
	{
		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryFromText' function with the specified argument, which must have a string result type. The result type of the expression is Edm.Geometry. Its value has the default coordinate system id (SRID) of the underlying provider.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry value based on the specified value.</returns>
		/// <param name="wellKnownText">An expression that provides the well known text representation of the geometry value.</param>
		// Token: 0x060008CB RID: 2251 RVA: 0x0002D780 File Offset: 0x0002B980
		public static DbFunctionExpression GeometryFromText(DbExpression wellKnownText)
		{
			Check.NotNull<DbExpression>(wellKnownText, "wellKnownText");
			return EdmFunctions.InvokeCanonicalFunction("GeometryFromText", new DbExpression[] { wellKnownText });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryFromText' function with the specified arguments. wellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry value based on the specified values.</returns>
		/// <param name="wellKnownText">An expression that provides the well known text representation of the geometry value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry value's coordinate system.</param>
		// Token: 0x060008CC RID: 2252 RVA: 0x0002D7B0 File Offset: 0x0002B9B0
		public static DbFunctionExpression GeometryFromText(DbExpression wellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(wellKnownText, "wellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryFromText", new DbExpression[] { wellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryPointFromText' function with the specified arguments. pointWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry point value based on the specified values.</returns>
		/// <param name="pointWellKnownText">An expression that provides the well known text representation of the geometry point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry point value's coordinate system.</param>
		// Token: 0x060008CD RID: 2253 RVA: 0x0002D7F0 File Offset: 0x0002B9F0
		public static DbFunctionExpression GeometryPointFromText(DbExpression pointWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(pointWellKnownText, "pointWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryPointFromText", new DbExpression[] { pointWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryLineFromText' function with the specified arguments. lineWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry line value based on the specified values.</returns>
		/// <param name="lineWellKnownText">An expression that provides the well known text representation of the geometry line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry line value's coordinate system.</param>
		// Token: 0x060008CE RID: 2254 RVA: 0x0002D830 File Offset: 0x0002BA30
		public static DbFunctionExpression GeometryLineFromText(DbExpression lineWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(lineWellKnownText, "lineWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryLineFromText", new DbExpression[] { lineWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryPolygonFromText' function with the specified arguments. polygonWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry polygon value based on the specified values.</returns>
		/// <param name="polygonWellKnownText">An expression that provides the well known text representation of the geometry polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry polygon value's coordinate system.</param>
		// Token: 0x060008CF RID: 2255 RVA: 0x0002D870 File Offset: 0x0002BA70
		public static DbFunctionExpression GeometryPolygonFromText(DbExpression polygonWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(polygonWellKnownText, "polygonWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryPolygonFromText", new DbExpression[] { polygonWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryMultiPointFromText' function with the specified arguments. multiPointWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry multi-point value based on the specified values.</returns>
		/// <param name="multiPointWellKnownText">An expression that provides the well known text representation of the geometry multi-point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry multi-point value's coordinate system.</param>
		// Token: 0x060008D0 RID: 2256 RVA: 0x0002D8B0 File Offset: 0x0002BAB0
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiPoint", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeometryMultiPointFromText(DbExpression multiPointWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPointWellKnownText, "multiPointWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryMultiPointFromText", new DbExpression[] { multiPointWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryMultiLineFromText' function with the specified arguments. multiLineWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry multi-line value based on the specified values.</returns>
		/// <param name="multiLineWellKnownText">An expression that provides the well known text representation of the geometry multi-line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry multi-line value's coordinate system.</param>
		// Token: 0x060008D1 RID: 2257 RVA: 0x0002D8F0 File Offset: 0x0002BAF0
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeometryMultiLineFromText(DbExpression multiLineWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiLineWellKnownText, "multiLineWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryMultiLineFromText", new DbExpression[] { multiLineWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryMultiPolygonFromText' function with the specified arguments. multiPolygonWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry multi-polygon value based on the specified values.</returns>
		/// <param name="multiPolygonWellKnownText">An expression that provides the well known text representation of the geometry multi-polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry multi-polygon value's coordinate system.</param>
		// Token: 0x060008D2 RID: 2258 RVA: 0x0002D930 File Offset: 0x0002BB30
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeometryMultiPolygonFromText(DbExpression multiPolygonWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPolygonWellKnownText, "multiPolygonWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryMultiPolygonFromText", new DbExpression[] { multiPolygonWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryCollectionFromText' function with the specified arguments. geometryCollectionWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry collection value based on the specified values.</returns>
		/// <param name="geometryCollectionWellKnownText">An expression that provides the well known text representation of the geometry collection value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry collection value's coordinate system.</param>
		// Token: 0x060008D3 RID: 2259 RVA: 0x0002D970 File Offset: 0x0002BB70
		public static DbFunctionExpression GeometryCollectionFromText(DbExpression geometryCollectionWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(geometryCollectionWellKnownText, "geometryCollectionWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryCollectionFromText", new DbExpression[] { geometryCollectionWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryFromBinary' function with the specified argument, which must have a binary result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry value based on the specified binary value.</returns>
		/// <param name="wellKnownBinaryValue">An expression that provides the well known binary representation of the geometry value.</param>
		// Token: 0x060008D4 RID: 2260 RVA: 0x0002D9B0 File Offset: 0x0002BBB0
		public static DbFunctionExpression GeometryFromBinary(DbExpression wellKnownBinaryValue)
		{
			Check.NotNull<DbExpression>(wellKnownBinaryValue, "wellKnownBinaryValue");
			return EdmFunctions.InvokeCanonicalFunction("GeometryFromBinary", new DbExpression[] { wellKnownBinaryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryFromBinary' function with the specified arguments. wellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry value based on the specified values.</returns>
		/// <param name="wellKnownBinaryValue">An expression that provides the well known binary representation of the geometry value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry value's coordinate system.</param>
		// Token: 0x060008D5 RID: 2261 RVA: 0x0002D9E0 File Offset: 0x0002BBE0
		public static DbFunctionExpression GeometryFromBinary(DbExpression wellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(wellKnownBinaryValue, "wellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryFromBinary", new DbExpression[] { wellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryPointFromBinary' function with the specified arguments. pointWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry point value based on the specified values.</returns>
		/// <param name="pointWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry point value's coordinate system.</param>
		// Token: 0x060008D6 RID: 2262 RVA: 0x0002DA20 File Offset: 0x0002BC20
		public static DbFunctionExpression GeometryPointFromBinary(DbExpression pointWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(pointWellKnownBinaryValue, "pointWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryPointFromBinary", new DbExpression[] { pointWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryLineFromBinary' function with the specified arguments. lineWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry line value based on the specified values.</returns>
		/// <param name="lineWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry line value's coordinate system.</param>
		// Token: 0x060008D7 RID: 2263 RVA: 0x0002DA60 File Offset: 0x0002BC60
		public static DbFunctionExpression GeometryLineFromBinary(DbExpression lineWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(lineWellKnownBinaryValue, "lineWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryLineFromBinary", new DbExpression[] { lineWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryPolygonFromBinary' function with the specified arguments. polygonWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry polygon value based on the specified values.</returns>
		/// <param name="polygonWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry polygon value's coordinate system.</param>
		// Token: 0x060008D8 RID: 2264 RVA: 0x0002DAA0 File Offset: 0x0002BCA0
		public static DbFunctionExpression GeometryPolygonFromBinary(DbExpression polygonWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(polygonWellKnownBinaryValue, "polygonWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryPolygonFromBinary", new DbExpression[] { polygonWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryMultiPointFromBinary' function with the specified arguments. multiPointWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry multi-point value based on the specified values.</returns>
		/// <param name="multiPointWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry multi-point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry multi-point value's coordinate system.</param>
		// Token: 0x060008D9 RID: 2265 RVA: 0x0002DAE0 File Offset: 0x0002BCE0
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeometryMultiPointFromBinary(DbExpression multiPointWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPointWellKnownBinaryValue, "multiPointWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryMultiPointFromBinary", new DbExpression[] { multiPointWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryMultiLineFromBinary' function with the specified arguments. multiLineWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry multi-line value based on the specified values.</returns>
		/// <param name="multiLineWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry multi-line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry multi-line value's coordinate system.</param>
		// Token: 0x060008DA RID: 2266 RVA: 0x0002DB20 File Offset: 0x0002BD20
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeometryMultiLineFromBinary(DbExpression multiLineWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiLineWellKnownBinaryValue, "multiLineWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryMultiLineFromBinary", new DbExpression[] { multiLineWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryMultiPolygonFromBinary' function with the specified arguments. multiPolygonWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry multi-polygon value based on the specified values.</returns>
		/// <param name="multiPolygonWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry multi-polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry multi-polygon value's coordinate system.</param>
		// Token: 0x060008DB RID: 2267 RVA: 0x0002DB60 File Offset: 0x0002BD60
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeometryMultiPolygonFromBinary(DbExpression multiPolygonWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPolygonWellKnownBinaryValue, "multiPolygonWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryMultiPolygonFromBinary", new DbExpression[] { multiPolygonWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryCollectionFromBinary' function with the specified arguments. geometryCollectionWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry collection value based on the specified values.</returns>
		/// <param name="geometryCollectionWellKnownBinaryValue">An expression that provides the well known binary representation of the geometry collection value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry collection value's coordinate system.</param>
		// Token: 0x060008DC RID: 2268 RVA: 0x0002DBA0 File Offset: 0x0002BDA0
		public static DbFunctionExpression GeometryCollectionFromBinary(DbExpression geometryCollectionWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(geometryCollectionWellKnownBinaryValue, "geometryCollectionWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryCollectionFromBinary", new DbExpression[] { geometryCollectionWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryFromGml' function with the specified argument, which must have a string result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry value based on the specified value with the default coordinate system id (SRID) of the underlying provider.</returns>
		/// <param name="geometryMarkup">An expression that provides the Geography Markup Language (GML) representation of the geometry value.</param>
		// Token: 0x060008DD RID: 2269 RVA: 0x0002DBE0 File Offset: 0x0002BDE0
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml", Justification = "Abbreviation more meaningful than what it stands for")]
		public static DbFunctionExpression GeometryFromGml(DbExpression geometryMarkup)
		{
			Check.NotNull<DbExpression>(geometryMarkup, "geometryMarkup");
			return EdmFunctions.InvokeCanonicalFunction("GeometryFromGml", new DbExpression[] { geometryMarkup });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeometryFromGml' function with the specified arguments. geometryMarkup must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geometry value based on the specified values.</returns>
		/// <param name="geometryMarkup">An expression that provides the Geography Markup Language (GML) representation of the geometry value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geometry value's coordinate system.</param>
		// Token: 0x060008DE RID: 2270 RVA: 0x0002DC10 File Offset: 0x0002BE10
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml", Justification = "Abbreviation more meaningful than what it stands for")]
		public static DbFunctionExpression GeometryFromGml(DbExpression geometryMarkup, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(geometryMarkup, "geometryMarkup");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeometryFromGml", new DbExpression[] { geometryMarkup, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyFromText' function with the specified argument, which must have a string result type. The result type of the expression is Edm.Geography. Its value has the default coordinate system id (SRID) of the underlying provider.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography value based on the specified value.</returns>
		/// <param name="wellKnownText">An expression that provides the well known text representation of the geography value.</param>
		// Token: 0x060008DF RID: 2271 RVA: 0x0002DC50 File Offset: 0x0002BE50
		public static DbFunctionExpression GeographyFromText(DbExpression wellKnownText)
		{
			Check.NotNull<DbExpression>(wellKnownText, "wellKnownText");
			return EdmFunctions.InvokeCanonicalFunction("GeographyFromText", new DbExpression[] { wellKnownText });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyFromText' function with the specified arguments. wellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography value based on the specified values.</returns>
		/// <param name="wellKnownText">An expression that provides the well known text representation of the geography value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography value's coordinate system.</param>
		// Token: 0x060008E0 RID: 2272 RVA: 0x0002DC80 File Offset: 0x0002BE80
		public static DbFunctionExpression GeographyFromText(DbExpression wellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(wellKnownText, "wellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyFromText", new DbExpression[] { wellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyPointFromText' function with the specified arguments.
		/// </summary>
		/// <returns>The canonical 'GeographyPointFromText' function.</returns>
		/// <param name="pointWellKnownText">An expression that provides the well-known text representation of the geography point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography point value's coordinate systempointWellKnownTextValue.</param>
		// Token: 0x060008E1 RID: 2273 RVA: 0x0002DCC0 File Offset: 0x0002BEC0
		public static DbFunctionExpression GeographyPointFromText(DbExpression pointWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(pointWellKnownText, "pointWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyPointFromText", new DbExpression[] { pointWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyLineFromText' function with the specified arguments. lineWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography line value based on the specified values.</returns>
		/// <param name="lineWellKnownText">An expression that provides the well known text representation of the geography line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography line value's coordinate system.</param>
		// Token: 0x060008E2 RID: 2274 RVA: 0x0002DD00 File Offset: 0x0002BF00
		public static DbFunctionExpression GeographyLineFromText(DbExpression lineWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(lineWellKnownText, "lineWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyLineFromText", new DbExpression[] { lineWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyPolygonFromText' function with the specified arguments. polygonWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography polygon value based on the specified values.</returns>
		/// <param name="polygonWellKnownText">An expression that provides the well known text representation of the geography polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography polygon value's coordinate system.</param>
		// Token: 0x060008E3 RID: 2275 RVA: 0x0002DD40 File Offset: 0x0002BF40
		public static DbFunctionExpression GeographyPolygonFromText(DbExpression polygonWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(polygonWellKnownText, "polygonWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyPolygonFromText", new DbExpression[] { polygonWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyMultiPointFromText' function with the specified arguments. multiPointWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography multi-point value based on the specified values.</returns>
		/// <param name="multiPointWellKnownText">An expression that provides the well known text representation of the geography multi-point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography multi-point value's coordinate system.</param>
		// Token: 0x060008E4 RID: 2276 RVA: 0x0002DD80 File Offset: 0x0002BF80
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeographyMultiPointFromText(DbExpression multiPointWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPointWellKnownText, "multiPointWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyMultiPointFromText", new DbExpression[] { multiPointWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyMultiLineFromText' function with the specified arguments. multiLineWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography multi-line value based on the specified values.</returns>
		/// <param name="multiLineWellKnownText">An expression that provides the well known text representation of the geography multi-line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography multi-line value's coordinate system.</param>
		// Token: 0x060008E5 RID: 2277 RVA: 0x0002DDC0 File Offset: 0x0002BFC0
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeographyMultiLineFromText(DbExpression multiLineWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiLineWellKnownText, "multiLineWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyMultiLineFromText", new DbExpression[] { multiLineWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyMultiPolygonFromText' function with the specified arguments. multiPolygonWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography multi-polygon value based on the specified values.</returns>
		/// <param name="multiPolygonWellKnownText">An expression that provides the well known text representation of the geography multi-polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography multi-polygon value's coordinate system.</param>
		// Token: 0x060008E6 RID: 2278 RVA: 0x0002DE00 File Offset: 0x0002C000
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeographyMultiPolygonFromText(DbExpression multiPolygonWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPolygonWellKnownText, "multiPolygonWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyMultiPolygonFromText", new DbExpression[] { multiPolygonWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyCollectionFromText' function with the specified arguments. geographyCollectionWellKnownText must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography collection value based on the specified values.</returns>
		/// <param name="geographyCollectionWellKnownText">An expression that provides the well known text representation of the geography collection value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography collection value's coordinate system.</param>
		// Token: 0x060008E7 RID: 2279 RVA: 0x0002DE40 File Offset: 0x0002C040
		public static DbFunctionExpression GeographyCollectionFromText(DbExpression geographyCollectionWellKnownText, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(geographyCollectionWellKnownText, "geographyCollectionWellKnownText");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyCollectionFromText", new DbExpression[] { geographyCollectionWellKnownText, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyFromBinary' function with the specified argument, which must have a binary result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography value based on the specified binary value.</returns>
		/// <param name="wellKnownBinaryValue">An expression that provides the well known binary representation of the geography value.</param>
		// Token: 0x060008E8 RID: 2280 RVA: 0x0002DE80 File Offset: 0x0002C080
		public static DbFunctionExpression GeographyFromBinary(DbExpression wellKnownBinaryValue)
		{
			Check.NotNull<DbExpression>(wellKnownBinaryValue, "wellKnownBinaryValue");
			return EdmFunctions.InvokeCanonicalFunction("GeographyFromBinary", new DbExpression[] { wellKnownBinaryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyFromBinary' function with the specified arguments. wellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography value based on the specified values.</returns>
		/// <param name="wellKnownBinaryValue">An expression that provides the well known binary representation of the geography value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography value's coordinate system.</param>
		// Token: 0x060008E9 RID: 2281 RVA: 0x0002DEB0 File Offset: 0x0002C0B0
		public static DbFunctionExpression GeographyFromBinary(DbExpression wellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(wellKnownBinaryValue, "wellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyFromBinary", new DbExpression[] { wellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyPointFromBinary' function with the specified arguments. pointWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography point value based on the specified values.</returns>
		/// <param name="pointWellKnownBinaryValue">An expression that provides the well known binary representation of the geography point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography point value's coordinate systempointWellKnownBinaryValue.</param>
		// Token: 0x060008EA RID: 2282 RVA: 0x0002DEF0 File Offset: 0x0002C0F0
		public static DbFunctionExpression GeographyPointFromBinary(DbExpression pointWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(pointWellKnownBinaryValue, "pointWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyPointFromBinary", new DbExpression[] { pointWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyLineFromBinary' function with the specified arguments. lineWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography line value based on the specified values.</returns>
		/// <param name="lineWellKnownBinaryValue">An expression that provides the well known binary representation of the geography line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography line value's coordinate system.</param>
		// Token: 0x060008EB RID: 2283 RVA: 0x0002DF30 File Offset: 0x0002C130
		public static DbFunctionExpression GeographyLineFromBinary(DbExpression lineWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(lineWellKnownBinaryValue, "lineWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyLineFromBinary", new DbExpression[] { lineWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyPolygonFromBinary' function with the specified arguments. polygonWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography polygon value based on the specified values.</returns>
		/// <param name="polygonWellKnownBinaryValue">An expression that provides the well known binary representation of the geography polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography polygon value's coordinate system.</param>
		// Token: 0x060008EC RID: 2284 RVA: 0x0002DF70 File Offset: 0x0002C170
		public static DbFunctionExpression GeographyPolygonFromBinary(DbExpression polygonWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(polygonWellKnownBinaryValue, "polygonWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyPolygonFromBinary", new DbExpression[] { polygonWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyMultiPointFromBinary' function with the specified arguments. multiPointWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography multi-point value based on the specified values.</returns>
		/// <param name="multiPointWellKnownBinaryValue">An expression that provides the well known binary representation of the geography multi-point value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography multi-point value's coordinate system.</param>
		// Token: 0x060008ED RID: 2285 RVA: 0x0002DFB0 File Offset: 0x0002C1B0
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeographyMultiPointFromBinary(DbExpression multiPointWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPointWellKnownBinaryValue, "multiPointWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyMultiPointFromBinary", new DbExpression[] { multiPointWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyMultiLineFromBinary' function with the specified arguments. multiLineWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography multi-line value based on the specified values.</returns>
		/// <param name="multiLineWellKnownBinaryValue">An expression that provides the well known binary representation of the geography multi-line value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography multi-line value's coordinate system.</param>
		// Token: 0x060008EE RID: 2286 RVA: 0x0002DFF0 File Offset: 0x0002C1F0
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeographyMultiLineFromBinary(DbExpression multiLineWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiLineWellKnownBinaryValue, "multiLineWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyMultiLineFromBinary", new DbExpression[] { multiLineWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyMultiPolygonFromBinary' function with the specified arguments. multiPolygonWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography multi-polygon value based on the specified values.</returns>
		/// <param name="multiPolygonWellKnownBinaryValue">An expression that provides the well known binary representation of the geography multi-polygon value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography multi-polygon value's coordinate system.</param>
		// Token: 0x060008EF RID: 2287 RVA: 0x0002E030 File Offset: 0x0002C230
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		public static DbFunctionExpression GeographyMultiPolygonFromBinary(DbExpression multiPolygonWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(multiPolygonWellKnownBinaryValue, "multiPolygonWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyMultiPolygonFromBinary", new DbExpression[] { multiPolygonWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyCollectionFromBinary' function with the specified arguments. geographyCollectionWellKnownBinaryValue must have a binary result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography collection value based on the specified values.</returns>
		/// <param name="geographyCollectionWellKnownBinaryValue">An expression that provides the well known binary representation of the geography collection value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography collection value's coordinate system.</param>
		// Token: 0x060008F0 RID: 2288 RVA: 0x0002E070 File Offset: 0x0002C270
		public static DbFunctionExpression GeographyCollectionFromBinary(DbExpression geographyCollectionWellKnownBinaryValue, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(geographyCollectionWellKnownBinaryValue, "geographyCollectionWellKnownBinaryValue");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyCollectionFromBinary", new DbExpression[] { geographyCollectionWellKnownBinaryValue, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyFromGml' function with the specified argument, which must have a string result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography value based on the specified value with the default coordinate system id (SRID) of the underlying provider.</returns>
		/// <param name="geographyMarkup">An expression that provides the Geography Markup Language (GML) representation of the geography value.</param>
		// Token: 0x060008F1 RID: 2289 RVA: 0x0002E0B0 File Offset: 0x0002C2B0
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml")]
		public static DbFunctionExpression GeographyFromGml(DbExpression geographyMarkup)
		{
			Check.NotNull<DbExpression>(geographyMarkup, "geographyMarkup");
			return EdmFunctions.InvokeCanonicalFunction("GeographyFromGml", new DbExpression[] { geographyMarkup });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GeographyFromGml' function with the specified arguments. geographyMarkup must have a string result type, while coordinateSystemId must have an integer numeric result type. The result type of the expression is Edm.Geography.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new geography value based on the specified values.</returns>
		/// <param name="geographyMarkup">An expression that provides the Geography Markup Language (GML) representation of the geography value.</param>
		/// <param name="coordinateSystemId">An expression that provides the coordinate system id (SRID) of the geography value's coordinate system.</param>
		// Token: 0x060008F2 RID: 2290 RVA: 0x0002E0E0 File Offset: 0x0002C2E0
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml")]
		public static DbFunctionExpression GeographyFromGml(DbExpression geographyMarkup, DbExpression coordinateSystemId)
		{
			Check.NotNull<DbExpression>(geographyMarkup, "geographyMarkup");
			Check.NotNull<DbExpression>(coordinateSystemId, "coordinateSystemId");
			return EdmFunctions.InvokeCanonicalFunction("GeographyFromGml", new DbExpression[] { geographyMarkup, coordinateSystemId });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CoordinateSystemId' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer SRID value from spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the value from which the coordinate system id (SRID) should be retrieved.</param>
		// Token: 0x060008F3 RID: 2291 RVA: 0x0002E120 File Offset: 0x0002C320
		public static DbFunctionExpression CoordinateSystemId(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("CoordinateSystemId", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialTypeName' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.String.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the string Geometry Type name from spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the value from which the Geometry Type name should be retrieved.</param>
		// Token: 0x060008F4 RID: 2292 RVA: 0x0002E150 File Offset: 0x0002C350
		public static DbFunctionExpression SpatialTypeName(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialTypeName", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialDimension' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the Dimension value from spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the value from which the Dimension value should be retrieved.</param>
		// Token: 0x060008F5 RID: 2293 RVA: 0x0002E180 File Offset: 0x0002C380
		public static DbFunctionExpression SpatialDimension(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialDimension", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialEnvelope' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the the minimum bounding box for geometryValue.</returns>
		/// <param name="geometryValue">An expression that specifies the value from which the Envelope value should be retrieved.</param>
		// Token: 0x060008F6 RID: 2294 RVA: 0x0002E1B0 File Offset: 0x0002C3B0
		public static DbFunctionExpression SpatialEnvelope(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialEnvelope", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AsBinary' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Binary.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the well known binary representation of spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial value from which the well known binary representation should be produced.</param>
		// Token: 0x060008F7 RID: 2295 RVA: 0x0002E1E0 File Offset: 0x0002C3E0
		public static DbFunctionExpression AsBinary(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("AsBinary", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AsGml' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.String.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the Geography Markup Language (GML) representation of spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial value from which the Geography Markup Language (GML) representation should be produced.</param>
		// Token: 0x060008F8 RID: 2296 RVA: 0x0002E210 File Offset: 0x0002C410
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml")]
		public static DbFunctionExpression AsGml(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("AsGml", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AsText' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.String.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the well known text representation of spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial value from which the well known text representation should be produced.</param>
		// Token: 0x060008F9 RID: 2297 RVA: 0x0002E240 File Offset: 0x0002C440
		public static DbFunctionExpression AsText(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("AsText", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'IsEmptySpatial' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether spatialValue is empty.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial value from which the IsEmptySptiaal value should be retrieved.</param>
		// Token: 0x060008FA RID: 2298 RVA: 0x0002E270 File Offset: 0x0002C470
		public static DbFunctionExpression IsEmptySpatial(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("IsEmptySpatial", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'IsSimpleGeometry' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue is a simple geometry.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		// Token: 0x060008FB RID: 2299 RVA: 0x0002E2A0 File Offset: 0x0002C4A0
		public static DbFunctionExpression IsSimpleGeometry(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("IsSimpleGeometry", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialBoundary' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the the boundary for geometryValue.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry value from which the SpatialBoundary value should be retrieved.</param>
		// Token: 0x060008FC RID: 2300 RVA: 0x0002E2D0 File Offset: 0x0002C4D0
		public static DbFunctionExpression SpatialBoundary(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialBoundary", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'IsValidGeometry' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue is valid.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry value which should be tested for spatial validity.</param>
		// Token: 0x060008FD RID: 2301 RVA: 0x0002E300 File Offset: 0x0002C500
		public static DbFunctionExpression IsValidGeometry(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("IsValidGeometry", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialEquals' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether spatialValue1 and spatialValue2 are equal.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value that should be compared with spatialValue1 for equality.</param>
		// Token: 0x060008FE RID: 2302 RVA: 0x0002E330 File Offset: 0x0002C530
		public static DbFunctionExpression SpatialEquals(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialEquals", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialDisjoint' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether spatialValue1 and spatialValue2 are spatially disjoint.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value that should be compared with spatialValue1 for disjointness.</param>
		// Token: 0x060008FF RID: 2303 RVA: 0x0002E370 File Offset: 0x0002C570
		public static DbFunctionExpression SpatialDisjoint(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialDisjoint", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialIntersects' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether spatialValue1 and spatialValue2 intersect.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value that should be compared with spatialValue1 for intersection.</param>
		// Token: 0x06000900 RID: 2304 RVA: 0x0002E3B0 File Offset: 0x0002C5B0
		public static DbFunctionExpression SpatialIntersects(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialIntersects", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialTouches' function with the specified arguments, which must each have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue1 touches geometryValue2.</returns>
		/// <param name="geometryValue1">An expression that specifies the first geometry value.</param>
		/// <param name="geometryValue2">An expression that specifies the geometry value that should be compared with geometryValue1.</param>
		// Token: 0x06000901 RID: 2305 RVA: 0x0002E3F0 File Offset: 0x0002C5F0
		public static DbFunctionExpression SpatialTouches(this DbExpression geometryValue1, DbExpression geometryValue2)
		{
			Check.NotNull<DbExpression>(geometryValue1, "geometryValue1");
			Check.NotNull<DbExpression>(geometryValue2, "geometryValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialTouches", new DbExpression[] { geometryValue1, geometryValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialCrosses' function with the specified arguments, which must each have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue1 crosses geometryValue2 intersect.</returns>
		/// <param name="geometryValue1">An expression that specifies the first geometry value.</param>
		/// <param name="geometryValue2">An expression that specifies the geometry value that should be compared with geometryValue1.</param>
		// Token: 0x06000902 RID: 2306 RVA: 0x0002E430 File Offset: 0x0002C630
		public static DbFunctionExpression SpatialCrosses(this DbExpression geometryValue1, DbExpression geometryValue2)
		{
			Check.NotNull<DbExpression>(geometryValue1, "geometryValue1");
			Check.NotNull<DbExpression>(geometryValue2, "geometryValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialCrosses", new DbExpression[] { geometryValue1, geometryValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialWithin' function with the specified arguments, which must each have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue1 is spatially within geometryValue2.</returns>
		/// <param name="geometryValue1">An expression that specifies the first geometry value.</param>
		/// <param name="geometryValue2">An expression that specifies the geometry value that should be compared with geometryValue1.</param>
		// Token: 0x06000903 RID: 2307 RVA: 0x0002E470 File Offset: 0x0002C670
		public static DbFunctionExpression SpatialWithin(this DbExpression geometryValue1, DbExpression geometryValue2)
		{
			Check.NotNull<DbExpression>(geometryValue1, "geometryValue1");
			Check.NotNull<DbExpression>(geometryValue2, "geometryValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialWithin", new DbExpression[] { geometryValue1, geometryValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialContains' function with the specified arguments, which must each have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue1 spatially contains geometryValue2.</returns>
		/// <param name="geometryValue1">An expression that specifies the first geometry value.</param>
		/// <param name="geometryValue2">An expression that specifies the geometry value that should be compared with geometryValue1.</param>
		// Token: 0x06000904 RID: 2308 RVA: 0x0002E4B0 File Offset: 0x0002C6B0
		public static DbFunctionExpression SpatialContains(this DbExpression geometryValue1, DbExpression geometryValue2)
		{
			Check.NotNull<DbExpression>(geometryValue1, "geometryValue1");
			Check.NotNull<DbExpression>(geometryValue2, "geometryValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialContains", new DbExpression[] { geometryValue1, geometryValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialOverlaps' function with the specified arguments, which must each have an Edm.Geometry result type. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue1 spatially overlaps geometryValue2.</returns>
		/// <param name="geometryValue1">An expression that specifies the first geometry value.</param>
		/// <param name="geometryValue2">An expression that specifies the geometry value that should be compared with geometryValue1.</param>
		// Token: 0x06000905 RID: 2309 RVA: 0x0002E4F0 File Offset: 0x0002C6F0
		public static DbFunctionExpression SpatialOverlaps(this DbExpression geometryValue1, DbExpression geometryValue2)
		{
			Check.NotNull<DbExpression>(geometryValue1, "geometryValue1");
			Check.NotNull<DbExpression>(geometryValue2, "geometryValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialOverlaps", new DbExpression[] { geometryValue1, geometryValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialRelate' function with the specified arguments, which must have Edm.Geometry and string result types. The result type of the expression is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether geometryValue1 is spatially related to geometryValue2 according to the spatial relationship designated by intersectionPatternMatrix.</returns>
		/// <param name="geometryValue1">An expression that specifies the first geometry value.</param>
		/// <param name="geometryValue2">An expression that specifies the geometry value that should be compared with geometryValue1.</param>
		/// <param name="intersectionPatternMatrix">An expression that specifies the text representation of the Dimensionally Extended Nine-Intersection Model (DE-9IM) intersection pattern used to compare geometryValue1 and geometryValue2.</param>
		// Token: 0x06000906 RID: 2310 RVA: 0x0002E530 File Offset: 0x0002C730
		public static DbFunctionExpression SpatialRelate(this DbExpression geometryValue1, DbExpression geometryValue2, DbExpression intersectionPatternMatrix)
		{
			Check.NotNull<DbExpression>(geometryValue1, "geometryValue1");
			Check.NotNull<DbExpression>(geometryValue2, "geometryValue2");
			Check.NotNull<DbExpression>(intersectionPatternMatrix, "intersectionPatternMatrix");
			return EdmFunctions.InvokeCanonicalFunction("SpatialRelate", new DbExpression[] { geometryValue1, geometryValue2, intersectionPatternMatrix });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialBuffer' function with the specified arguments, which must have a Edm.Geography or Edm.Geometry and Edm.Double result types. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a geometry value representing all points less than or equal to distance from spatialValue.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial value.</param>
		/// <param name="distance">An expression that specifies the buffer distance.</param>
		// Token: 0x06000907 RID: 2311 RVA: 0x0002E580 File Offset: 0x0002C780
		public static DbFunctionExpression SpatialBuffer(this DbExpression spatialValue, DbExpression distance)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			Check.NotNull<DbExpression>(distance, "distance");
			return EdmFunctions.InvokeCanonicalFunction("SpatialBuffer", new DbExpression[] { spatialValue, distance });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Distance' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type.  The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the distance between the closest points in spatialValue1 and spatialValue1.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value from which the distance from spatialValue1 should be measured.</param>
		// Token: 0x06000908 RID: 2312 RVA: 0x0002E5C0 File Offset: 0x0002C7C0
		public static DbFunctionExpression Distance(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("Distance", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialConvexHull' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the the convex hull for geometryValue.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry value from which the convex hull value should be retrieved.</param>
		// Token: 0x06000909 RID: 2313 RVA: 0x0002E600 File Offset: 0x0002C800
		public static DbFunctionExpression SpatialConvexHull(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialConvexHull", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialIntersection' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is the same as the type of spatialValue1 and spatialValue2.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the spatial value representing the intersection of spatialValue1 and spatialValue2.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value for which the intersection with spatialValue1 should be computed.</param>
		// Token: 0x0600090A RID: 2314 RVA: 0x0002E630 File Offset: 0x0002C830
		public static DbFunctionExpression SpatialIntersection(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialIntersection", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialUnion' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is the same as the type of spatialValue1 and spatialValue2.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the spatial value representing the union of spatialValue1 and spatialValue2.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value for which the union with spatialValue1 should be computed.</param>
		// Token: 0x0600090B RID: 2315 RVA: 0x0002E670 File Offset: 0x0002C870
		public static DbFunctionExpression SpatialUnion(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialUnion", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialDifference' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is the same as the type of spatialValue1 and spatialValue2.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the geometry value representing the difference of spatialValue2 with spatialValue1.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value for which the difference with spatialValue1 should be computed.</param>
		// Token: 0x0600090C RID: 2316 RVA: 0x0002E6B0 File Offset: 0x0002C8B0
		public static DbFunctionExpression SpatialDifference(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialDifference", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialSymmetricDifference' function with the specified arguments, which must each have an Edm.Geography or Edm.Geometry result type. The result type of spatialValue1 must match the result type of spatialValue2. The result type of the expression is the same as the type of spatialValue1 and spatialValue2.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the geometry value representing the symmetric difference of spatialValue2 with spatialValue1.</returns>
		/// <param name="spatialValue1">An expression that specifies the first spatial value.</param>
		/// <param name="spatialValue2">An expression that specifies the spatial value for which the symmetric difference with spatialValue1 should be computed.</param>
		// Token: 0x0600090D RID: 2317 RVA: 0x0002E6F0 File Offset: 0x0002C8F0
		public static DbFunctionExpression SpatialSymmetricDifference(this DbExpression spatialValue1, DbExpression spatialValue2)
		{
			Check.NotNull<DbExpression>(spatialValue1, "spatialValue1");
			Check.NotNull<DbExpression>(spatialValue2, "spatialValue2");
			return EdmFunctions.InvokeCanonicalFunction("SpatialSymmetricDifference", new DbExpression[] { spatialValue1, spatialValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialElementCount' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the number of elements in spatialValue or null if spatialValue is not a collection.</returns>
		/// <param name="spatialValue">An expression that specifies the geography or geometry collection value from which the number of elements should be retrieved.</param>
		// Token: 0x0600090E RID: 2318 RVA: 0x0002E730 File Offset: 0x0002C930
		public static DbFunctionExpression SpatialElementCount(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialElementCount", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialElementAt' function with the specified arguments. The first argument must have an Edm.Geography or Edm.Geometry result type. The second argument must have an integer numeric result type. The result type of the expression is the same as that of spatialValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the collection element at position indexValue in spatialValue or null if spatialValue is not a collection.</returns>
		/// <param name="spatialValue">An expression that specifies the geography or geometry collection value.</param>
		/// <param name="indexValue">An expression that specifies the position of the element to be retrieved from within the geometry or geography collection.</param>
		// Token: 0x0600090F RID: 2319 RVA: 0x0002E760 File Offset: 0x0002C960
		public static DbFunctionExpression SpatialElementAt(this DbExpression spatialValue, DbExpression indexValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			Check.NotNull<DbExpression>(indexValue, "indexValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialElementAt", new DbExpression[] { spatialValue, indexValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'XCoordinate' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the X co-ordinate value of geometryValue or null if geometryValue is not a point.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry point value from which the X co-ordinate value should be retrieved.</param>
		// Token: 0x06000910 RID: 2320 RVA: 0x0002E7A0 File Offset: 0x0002C9A0
		public static DbFunctionExpression XCoordinate(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("XCoordinate", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'YCoordinate' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the Y co-ordinate value of geometryValue or null if geometryValue is not a point.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry point value from which the Y co-ordinate value should be retrieved.</param>
		// Token: 0x06000911 RID: 2321 RVA: 0x0002E7D0 File Offset: 0x0002C9D0
		public static DbFunctionExpression YCoordinate(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("YCoordinate", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Elevation' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the elevation value of spatialValue or null if spatialValue is not a point.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial point value from which the elevation (Z co-ordinate) value should be retrieved.</param>
		// Token: 0x06000912 RID: 2322 RVA: 0x0002E800 File Offset: 0x0002CA00
		public static DbFunctionExpression Elevation(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("Elevation", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Measure' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the Measure of spatialValue or null if spatialValue is not a point.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial point value from which the Measure (M) co-ordinate value should be retrieved.</param>
		// Token: 0x06000913 RID: 2323 RVA: 0x0002E830 File Offset: 0x0002CA30
		public static DbFunctionExpression Measure(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("Measure", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Latitude' function with the specified argument, which must have an Edm.Geography result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the Latitude value of geographyValue or null if geographyValue is not a point.</returns>
		/// <param name="geographyValue">An expression that specifies the geography point value from which the Latitude value should be retrieved.</param>
		// Token: 0x06000914 RID: 2324 RVA: 0x0002E860 File Offset: 0x0002CA60
		public static DbFunctionExpression Latitude(this DbExpression geographyValue)
		{
			Check.NotNull<DbExpression>(geographyValue, "geographyValue");
			return EdmFunctions.InvokeCanonicalFunction("Latitude", new DbExpression[] { geographyValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Longitude' function with the specified argument, which must have an Edm.Geography result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the Longitude value of geographyValue or null if geographyValue is not a point.</returns>
		/// <param name="geographyValue">An expression that specifies the geography point value from which the Longitude value should be retrieved.</param>
		// Token: 0x06000915 RID: 2325 RVA: 0x0002E890 File Offset: 0x0002CA90
		public static DbFunctionExpression Longitude(this DbExpression geographyValue)
		{
			Check.NotNull<DbExpression>(geographyValue, "geographyValue");
			return EdmFunctions.InvokeCanonicalFunction("Longitude", new DbExpression[] { geographyValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'SpatialLength' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the length of spatialValue or null if spatialValue is not a curve.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial curve value from which the length should be retrieved.</param>
		// Token: 0x06000916 RID: 2326 RVA: 0x0002E8C0 File Offset: 0x0002CAC0
		public static DbFunctionExpression SpatialLength(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("SpatialLength", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'StartPoint' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type is the same as that of spatialValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the start point of spatialValue or null if spatialValue is not a curve.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial curve value from which the start point should be retrieved.</param>
		// Token: 0x06000917 RID: 2327 RVA: 0x0002E8F0 File Offset: 0x0002CAF0
		public static DbFunctionExpression StartPoint(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("StartPoint", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'EndPoint' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type is the same as that of spatialValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the end point of spatialValue or null if spatialValue is not a curve.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial curve value from which the end point should be retrieved.</param>
		// Token: 0x06000918 RID: 2328 RVA: 0x0002E920 File Offset: 0x0002CB20
		public static DbFunctionExpression EndPoint(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("EndPoint", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'IsClosedSpatial' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either a Boolean value indicating whether spatialValue is closed, or null if spatialValue is not a curve.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial curve value from which the IsClosedSpatial value should be retrieved.</param>
		// Token: 0x06000919 RID: 2329 RVA: 0x0002E950 File Offset: 0x0002CB50
		public static DbFunctionExpression IsClosedSpatial(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("IsClosedSpatial", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'IsRing' function with the specified argument, which must have an Edm.Geometry result type. The result type is Edm.Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either a Boolean value indicating whether geometryValue is a ring (both closed and simple), or null if geometryValue is not a curve.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry curve value from which the IsRing value should be retrieved.</param>
		// Token: 0x0600091A RID: 2330 RVA: 0x0002E980 File Offset: 0x0002CB80
		public static DbFunctionExpression IsRing(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("IsRing", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'PointCount' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the number of points in spatialValue or null if spatialValue is not a line string.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial line string value from which the number of points should be retrieved.</param>
		// Token: 0x0600091B RID: 2331 RVA: 0x0002E9B0 File Offset: 0x0002CBB0
		public static DbFunctionExpression PointCount(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("PointCount", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'PointAt' function with the specified arguments. The first argument must have an Edm.Geography or Edm.Geometry result type. The second argument must have an integer numeric result type. The result type of the expression is the same as that of spatialValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the point at position indexValue in spatialValue or null if spatialValue is not a line string.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial line string value.</param>
		/// <param name="indexValue">An expression that specifies the position of the point to be retrieved from within the line string.</param>
		// Token: 0x0600091C RID: 2332 RVA: 0x0002E9E0 File Offset: 0x0002CBE0
		public static DbFunctionExpression PointAt(this DbExpression spatialValue, DbExpression indexValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			Check.NotNull<DbExpression>(indexValue, "indexValue");
			return EdmFunctions.InvokeCanonicalFunction("PointAt", new DbExpression[] { spatialValue, indexValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Area' function with the specified argument, which must have an Edm.Geography or Edm.Geometry result type. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the area of spatialValue or null if spatialValue is not a surface.</returns>
		/// <param name="spatialValue">An expression that specifies the spatial surface value for which the area should be calculated.</param>
		// Token: 0x0600091D RID: 2333 RVA: 0x0002EA20 File Offset: 0x0002CC20
		public static DbFunctionExpression Area(this DbExpression spatialValue)
		{
			Check.NotNull<DbExpression>(spatialValue, "spatialValue");
			return EdmFunctions.InvokeCanonicalFunction("Area", new DbExpression[] { spatialValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Centroid' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the centroid point of geometryValue (which may not be on the surface itself) or null if geometryValue is not a surface.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry surface value from which the centroid should be retrieved.</param>
		// Token: 0x0600091E RID: 2334 RVA: 0x0002EA50 File Offset: 0x0002CC50
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Centroid", Justification = "Standard bame")]
		public static DbFunctionExpression Centroid(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("Centroid", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'PointOnSurface' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either a point guaranteed to be on the surface geometryValue or null if geometryValue is not a surface.</returns>
		/// <param name="geometryValue">An expression that specifies the geometry surface value from which the point should be retrieved.</param>
		// Token: 0x0600091F RID: 2335 RVA: 0x0002EA80 File Offset: 0x0002CC80
		public static DbFunctionExpression PointOnSurface(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("PointOnSurface", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'ExteriorRing' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the exterior ring of the polygon geometryValue or null if geometryValue is not a polygon.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		// Token: 0x06000920 RID: 2336 RVA: 0x0002EAB0 File Offset: 0x0002CCB0
		public static DbFunctionExpression ExteriorRing(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("ExteriorRing", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'InteriorRingCount' function with the specified argument, which must have an Edm.Geometry result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the number of interior rings in the polygon geometryValue or null if geometryValue is not a polygon.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		// Token: 0x06000921 RID: 2337 RVA: 0x0002EAE0 File Offset: 0x0002CCE0
		public static DbFunctionExpression InteriorRingCount(this DbExpression geometryValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			return EdmFunctions.InvokeCanonicalFunction("InteriorRingCount", new DbExpression[] { geometryValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'InteriorRingAt' function with the specified arguments. The first argument must have an Edm.Geometry result type. The second argument must have an integer numeric result types. The result type of the expression is Edm.Geometry.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns either the interior ring at position indexValue in geometryValue or null if geometryValue is not a polygon.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		/// <param name="indexValue">An expression that specifies the position of the interior ring to be retrieved from within the polygon.</param>
		// Token: 0x06000922 RID: 2338 RVA: 0x0002EB10 File Offset: 0x0002CD10
		public static DbFunctionExpression InteriorRingAt(this DbExpression geometryValue, DbExpression indexValue)
		{
			Check.NotNull<DbExpression>(geometryValue, "geometryValue");
			Check.NotNull<DbExpression>(indexValue, "indexValue");
			return EdmFunctions.InvokeCanonicalFunction("InteriorRingAt", new DbExpression[] { geometryValue, indexValue });
		}
	}
}
