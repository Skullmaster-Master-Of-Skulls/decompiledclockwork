using System;
using System.Data.Entity.Spatial;
using System.Data.Entity.SqlServer.Resources;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.SqlServer
{
	/// <summary>
	/// Contains function stubs that expose SqlServer methods in Linq to Entities.
	/// </summary>
	// Token: 0x02000026 RID: 38
	public static class SqlSpatialFunctions
	{
		/// <summary>Constructs a geography instance representing a Point instance from its x and y values and a spatial reference ID (SRID). </summary>
		/// <returns>The constructed geography instance.</returns>
		/// <param name="latitude">The x-coordinate of the Point being generated.</param>
		/// <param name="longitude">The y-coordinate of the Point being generated</param>
		/// <param name="spatialReferenceId">The SRID of the geography instance.</param>
		// Token: 0x06000234 RID: 564 RVA: 0x0000A943 File Offset: 0x00008B43
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "latitude")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "spatialReferenceId")]
		[DbFunction("SqlServer", "POINTGEOGRAPHY")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "longitude")]
		public static DbGeography PointGeography(double? latitude, double? longitude, int? spatialReferenceId)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns the Open Geospatial Consortium (OGC) Well-Known Text (WKT) representation of a geography instance augmented with any Z (elevation) and M (measure) values carried by the instance.</summary>
		/// <returns>The Open Geospatial Consortium (OGC) Well-Known Text (WKT) representation of a geography instance.</returns>
		/// <param name="geographyValue">The geography value.</param>
		// Token: 0x06000235 RID: 565 RVA: 0x0000A94F File Offset: 0x00008B4F
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		[DbFunction("SqlServer", "ASTEXTZM")]
		public static string AsTextZM(DbGeography geographyValue)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns a geometric object representing the union of all point values whose distance from a geography instance is less than or equal to a specified value, allowing for a specified tolerance.</summary>
		/// <returns>The union of all point values whose distance from a geography instance is less than or equal to a specified value</returns>
		/// <param name="geographyValue">The geography value.</param>
		/// <param name="distance">The distance.</param>
		/// <param name="tolerance">The specified tolerance.</param>
		/// <param name="relative">Specifying whether the tolerance value is relative or absolute.</param>
		// Token: 0x06000236 RID: 566 RVA: 0x0000A95B File Offset: 0x00008B5B
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "tolerance")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "distance")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "relative")]
		[DbFunction("SqlServer", "BUFFERWITHTOLERANCE")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		public static DbGeography BufferWithTolerance(DbGeography geographyValue, double? distance, double? tolerance, bool? relative)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns the maximum angle between the point returned by EnvelopeCenter() and a point in the geography instance in degrees.</summary>
		/// <returns>the maximum angle between the point returned by EnvelopeCenter().</returns>
		/// <param name="geographyValue">The geography value.</param>
		// Token: 0x06000237 RID: 567 RVA: 0x0000A967 File Offset: 0x00008B67
		[DbFunction("SqlServer", "ENVELOPEANGLE")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		public static double? EnvelopeAngle(DbGeography geographyValue)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns a point that can be used as the center of a bounding circle for the geography instance.</summary>
		/// <returns>A SqlGeography value that specifies the location of the center of a bounding circle.</returns>
		/// <param name="geographyValue">The geography value.</param>
		// Token: 0x06000238 RID: 568 RVA: 0x0000A973 File Offset: 0x00008B73
		[DbFunction("SqlServer", "ENVELOPECENTER")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		public static DbGeography EnvelopeCenter(DbGeography geographyValue)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Offers a fast, index-only intersection method to determine if a geography instance intersects another SqlGeography instance, assuming an index is available.</summary>
		/// <returns>True if a geography instance potentially intersects another SqlGeography instance; otherwise, false.</returns>
		/// <param name="geographyValue">The geography value.</param>
		/// <param name="geographyOther">Another geography instance to compare against the instance on which Filter is invoked.</param>
		// Token: 0x06000239 RID: 569 RVA: 0x0000A97F File Offset: 0x00008B7F
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyOther")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		[DbFunction("SqlServer", "FILTER")]
		public static bool? Filter(DbGeography geographyValue, DbGeography geographyOther)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Tests if the SqlGeography instance is the same as the specified type.</summary>
		/// <returns>A string that specifies one of the 12 types exposed in the geography type hierarchy.</returns>
		/// <param name="geographyValue">The geography value.</param>
		/// <param name="geometryTypeName">A string that specifies one of the 12 types exposed in the geography type hierarchy.</param>
		// Token: 0x0600023A RID: 570 RVA: 0x0000A98B File Offset: 0x00008B8B
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryTypeName")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		[DbFunction("SqlServer", "INSTANCEOF")]
		public static bool? InstanceOf(DbGeography geographyValue, string geometryTypeName)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns the total number of rings in a Polygon instance.</summary>
		/// <returns>The total number of rings.</returns>
		/// <param name="geographyValue">The geography value.</param>
		// Token: 0x0600023B RID: 571 RVA: 0x0000A997 File Offset: 0x00008B97
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "Naming convention prescribed by OGC specification")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		[DbFunction("SqlServer", "NUMRINGS")]
		public static int? NumRings(DbGeography geographyValue)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns an approximation of the given geography instance produced by running the Douglas-Peucker algorithm on the instance with the given tolerance.</summary>
		/// <returns>
		/// Returns <see cref="T:System.Data.Entity.Spatial.DbGeography" />.
		/// </returns>
		/// <param name="geographyValue">The geography value.</param>
		/// <param name="tolerance">The tolerance to input to the Douglas-Peucker algorithm. tolerance must be a positive number.</param>
		// Token: 0x0600023C RID: 572 RVA: 0x0000A9A3 File Offset: 0x00008BA3
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "tolerance")]
		[DbFunction("SqlServer", "REDUCE")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		public static DbGeography Reduce(DbGeography geographyValue, double? tolerance)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns the specified ring of the SqlGeography instance: 1 ≤ n ≤ NumRings().</summary>
		/// <returns>A SqlGeography object that represents the ring specified by n.</returns>
		/// <param name="geographyValue">The geography value.</param>
		/// <param name="index">An int expression between 1 and the number of rings in a polygon instance.</param>
		// Token: 0x0600023D RID: 573 RVA: 0x0000A9AF File Offset: 0x00008BAF
		[DbFunction("SqlServer", "RINGN")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geographyValue")]
		public static DbGeography RingN(DbGeography geographyValue, int? index)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Constructs a geometry instance representing a Point instance from its x and y values and a spatial reference ID (SRID). </summary>
		/// <returns>The constructed geometry instance.</returns>
		/// <param name="xCoordinate">The x-coordinate of the Point being generated.</param>
		/// <param name="yCoordinate">The y-coordinate of the Point being generated</param>
		/// <param name="spatialReferenceId">The SRID of the geography instance.</param>
		// Token: 0x0600023E RID: 574 RVA: 0x0000A9BB File Offset: 0x00008BBB
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xCoordinate")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yCoordinate")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "Naming convention prescribed by OGC specification")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "spatialReferenceId")]
		[DbFunction("SqlServer", "POINTGEOMETRY")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "Naming convention prescribed by OGC specification")]
		public static DbGeometry PointGeometry(double? xCoordinate, double? yCoordinate, int? spatialReferenceId)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns the Open Geospatial Consortium (OGC) Well-Known Text (WKT) representation of a geography instance augmented with any Z (elevation) and M (measure) values carried by the instance.</summary>
		/// <returns>The Open Geospatial Consortium (OGC) Well-Known Text (WKT) representation of a geometry instance.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		// Token: 0x0600023F RID: 575 RVA: 0x0000A9C7 File Offset: 0x00008BC7
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryValue")]
		[DbFunction("SqlServer", "ASTEXTZM")]
		public static string AsTextZM(DbGeometry geometryValue)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns a geometric object representing the union of all point values whose distance from a geometry instance is less than or equal to a specified value, allowing for a specified tolerance.</summary>
		/// <returns>The union of all point values whose distance from a geometry instance is less than or equal to a specified value</returns>
		/// <param name="geometryValue">The geometry value.</param>
		/// <param name="distance">The distance.</param>
		/// <param name="tolerance">The specified tolerance.</param>
		/// <param name="relative">Specifying whether the tolerance value is relative or absolute.</param>
		// Token: 0x06000240 RID: 576 RVA: 0x0000A9D3 File Offset: 0x00008BD3
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "distance")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryValue")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "relative")]
		[DbFunction("SqlServer", "BUFFERWITHTOLERANCE")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "tolerance")]
		public static DbGeometry BufferWithTolerance(DbGeometry geometryValue, double? distance, double? tolerance, bool? relative)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Tests if the SqlGeometry instance is the same as the specified type.</summary>
		/// <returns>A string that specifies one of the 12 types exposed in the geography type hierarchy.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		/// <param name="geometryTypeName">A string that specifies one of the 12 types exposed in the geography type hierarchy.</param>
		// Token: 0x06000241 RID: 577 RVA: 0x0000A9DF File Offset: 0x00008BDF
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryValue")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryTypeName")]
		[DbFunction("SqlServer", "INSTANCEOF")]
		public static bool? InstanceOf(DbGeometry geometryValue, string geometryTypeName)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Offers a fast, index-only intersection method to determine if a geography instance intersects another SqlGeometry instance, assuming an index is available.</summary>
		/// <returns>True if a geography instance potentially intersects another SqlGeography instance; otherwise, false.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		/// <param name="geometryOther">Another geography instance to compare against the instance on which Filter is invoked.</param>
		// Token: 0x06000242 RID: 578 RVA: 0x0000A9EB File Offset: 0x00008BEB
		[DbFunction("SqlServer", "FILTER")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryValue")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryOther")]
		public static bool? Filter(DbGeometry geometryValue, DbGeometry geometryOther)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Converts an invalid geometry instance into a geometry instance with a valid Open Geospatial Consortium (OGC) type. </summary>
		/// <returns>The converted geometry instance.</returns>
		/// <param name="geometryValue">The geometry value.</param>
		// Token: 0x06000243 RID: 579 RVA: 0x0000A9F7 File Offset: 0x00008BF7
		[DbFunction("SqlServer", "MAKEVALID")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryValue")]
		public static DbGeometry MakeValid(DbGeometry geometryValue)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}

		/// <summary>Returns an approximation of the given geography instance produced by running the Douglas-Peucker algorithm on the instance with the given tolerance.</summary>
		/// <returns>
		/// Returns <see cref="T:System.Data.Entity.Spatial.DbGeometry" />.
		/// </returns>
		/// <param name="geometryValue">The geometry value.</param>
		/// <param name="tolerance">The tolerance to input to the Douglas-Peucker algorithm. tolerance must be a positive number.</param>
		// Token: 0x06000244 RID: 580 RVA: 0x0000AA03 File Offset: 0x00008C03
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "tolerance")]
		[DbFunction("SqlServer", "REDUCE")]
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "geometryValue")]
		public static DbGeometry Reduce(DbGeometry geometryValue, double? tolerance)
		{
			throw new NotSupportedException(Strings.ELinq_DbFunctionDirectCall);
		}
	}
}
