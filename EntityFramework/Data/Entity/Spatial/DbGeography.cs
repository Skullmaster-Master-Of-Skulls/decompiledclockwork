using System;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.Serialization;

namespace System.Data.Entity.Spatial
{
	/// <summary>
	/// Represents data in a geodetic (round earth) coordinate system.
	/// </summary>
	// Token: 0x02000719 RID: 1817
	[DataContract]
	[Serializable]
	public class DbGeography
	{
		// Token: 0x06004978 RID: 18808 RVA: 0x0015F878 File Offset: 0x0015DA78
		internal DbGeography()
		{
		}

		// Token: 0x06004979 RID: 18809 RVA: 0x0015F880 File Offset: 0x0015DA80
		internal DbGeography(DbSpatialServices spatialServices, object spatialProviderValue)
		{
			this._spatialProvider = spatialServices;
			this._providerValue = spatialProviderValue;
		}

		/// <summary> Gets the default coordinate system id (SRID) for geography values (WGS 84) </summary>
		/// <returns>The default coordinate system id (SRID) for geography values (WGS 84)</returns>
		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x0600497A RID: 18810 RVA: 0x0015F896 File Offset: 0x0015DA96
		public static int DefaultCoordinateSystemId
		{
			get
			{
				return 4326;
			}
		}

		/// <summary> Gets a representation of this DbGeography value that is specific to the underlying provider that constructed it. </summary>
		/// <returns>A representation of this DbGeography value.</returns>
		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x0600497B RID: 18811 RVA: 0x0015F89D File Offset: 0x0015DA9D
		public object ProviderValue
		{
			get
			{
				return this._providerValue;
			}
		}

		/// <summary>
		/// Gets the spatial provider that will be used for operations on this spatial type.
		/// </summary>
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600497C RID: 18812 RVA: 0x0015F8A5 File Offset: 0x0015DAA5
		public virtual DbSpatialServices Provider
		{
			get
			{
				return this._spatialProvider;
			}
		}

		/// <summary> Gets or sets a data contract serializable well known representation of this DbGeography value. </summary>
		/// <returns>A data contract serializable well known representation of this DbGeography value.</returns>
		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600497D RID: 18813 RVA: 0x0015F8AD File Offset: 0x0015DAAD
		// (set) Token: 0x0600497E RID: 18814 RVA: 0x0015F8BC File Offset: 0x0015DABC
		[DataMember(Name = "Geography")]
		public DbGeographyWellKnownValue WellKnownValue
		{
			get
			{
				return this._spatialProvider.CreateWellKnownValue(this);
			}
			set
			{
				if (this._spatialProvider != null)
				{
					throw new InvalidOperationException(Strings.Spatial_WellKnownValueSerializationPropertyNotDirectlySettable);
				}
				DbSpatialServices @default = DbSpatialServices.Default;
				this._providerValue = @default.CreateProviderValue(value);
				this._spatialProvider = @default;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value based on the specified well known binary value.
		/// </summary>
		/// <returns>
		/// A new DbGeography value as defined by the well known binary value with the default geography coordinate system identifier (SRID)(
		/// <see cref="P:System.Data.Entity.Spatial.DbGeography.DefaultCoordinateSystemId" />
		/// ).
		/// </returns>
		/// <param name="wellKnownBinary">A byte array that contains a well known binary representation of the geography value.</param>
		// Token: 0x0600497F RID: 18815 RVA: 0x0015F8F6 File Offset: 0x0015DAF6
		public static DbGeography FromBinary(byte[] wellKnownBinary)
		{
			Check.NotNull<byte[]>(wellKnownBinary, "wellKnownBinary");
			return DbSpatialServices.Default.GeographyFromBinary(wellKnownBinary);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value based on the specified well known binary value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known binary value with the specified coordinate system identifier.</returns>
		/// <param name="wellKnownBinary">A byte array that contains a well known binary representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004980 RID: 18816 RVA: 0x0015F90F File Offset: 0x0015DB0F
		public static DbGeography FromBinary(byte[] wellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(wellKnownBinary, "wellKnownBinary");
			return DbSpatialServices.Default.GeographyFromBinary(wellKnownBinary, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> line value based on the specified well known binary value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known binary value with the specified coordinate system identifier.</returns>
		/// <param name="lineWellKnownBinary">A byte array that contains a well known binary representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004981 RID: 18817 RVA: 0x0015F929 File Offset: 0x0015DB29
		public static DbGeography LineFromBinary(byte[] lineWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(lineWellKnownBinary, "lineWellKnownBinary");
			return DbSpatialServices.Default.GeographyLineFromBinary(lineWellKnownBinary, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> point value based on the specified well known binary value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known binary value with the specified coordinate system identifier.</returns>
		/// <param name="pointWellKnownBinary">A byte array that contains a well known binary representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004982 RID: 18818 RVA: 0x0015F943 File Offset: 0x0015DB43
		public static DbGeography PointFromBinary(byte[] pointWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(pointWellKnownBinary, "pointWellKnownBinary");
			return DbSpatialServices.Default.GeographyPointFromBinary(pointWellKnownBinary, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> polygon value based on the specified well known binary value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known binary value with the specified coordinate system identifier.</returns>
		/// <param name="polygonWellKnownBinary">A byte array that contains a well known binary representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004983 RID: 18819 RVA: 0x0015F95D File Offset: 0x0015DB5D
		public static DbGeography PolygonFromBinary(byte[] polygonWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(polygonWellKnownBinary, "polygonWellKnownBinary");
			return DbSpatialServices.Default.GeographyPolygonFromBinary(polygonWellKnownBinary, coordinateSystemId);
		}

		/// <summary>Returns the multiline value from a binary value.</summary>
		/// <returns>The multiline value from a binary value.</returns>
		/// <param name="multiLineWellKnownBinary">The well-known binary value.</param>
		/// <param name="coordinateSystemId">The coordinate system identifier.</param>
		// Token: 0x06004984 RID: 18820 RVA: 0x0015F977 File Offset: 0x0015DB77
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "Match OGC, EDM")]
		public static DbGeography MultiLineFromBinary(byte[] multiLineWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(multiLineWellKnownBinary, "multiLineWellKnownBinary");
			return DbSpatialServices.Default.GeographyMultiLineFromBinary(multiLineWellKnownBinary, coordinateSystemId);
		}

		/// <summary>Returns the multipoint value from a well-known binary value.</summary>
		/// <returns>The multipoint value from a well-known binary value.</returns>
		/// <param name="multiPointWellKnownBinary">The well-known binary value.</param>
		/// <param name="coordinateSystemId">The coordinate system identifier.</param>
		// Token: 0x06004985 RID: 18821 RVA: 0x0015F991 File Offset: 0x0015DB91
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiPoint", Justification = "Match OGC, EDM")]
		public static DbGeography MultiPointFromBinary(byte[] multiPointWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(multiPointWellKnownBinary, "multiPointWellKnownBinary");
			return DbSpatialServices.Default.GeographyMultiPointFromBinary(multiPointWellKnownBinary, coordinateSystemId);
		}

		/// <summary>Returns the multi polygon value from a well-known binary value.</summary>
		/// <returns>The multi polygon value from a well-known binary value.</returns>
		/// <param name="multiPolygonWellKnownBinary">The multi polygon well-known binary value.</param>
		/// <param name="coordinateSystemId">The coordinate system identifier.</param>
		// Token: 0x06004986 RID: 18822 RVA: 0x0015F9AB File Offset: 0x0015DBAB
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		public static DbGeography MultiPolygonFromBinary(byte[] multiPolygonWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(multiPolygonWellKnownBinary, "multiPolygonWellKnownBinary");
			return DbSpatialServices.Default.GeographyMultiPolygonFromBinary(multiPolygonWellKnownBinary, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> collection value based on the specified well known binary value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known binary value with the specified coordinate system identifier.</returns>
		/// <param name="geographyCollectionWellKnownBinary">A byte array that contains a well known binary representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004987 RID: 18823 RVA: 0x0015F9C5 File Offset: 0x0015DBC5
		public static DbGeography GeographyCollectionFromBinary(byte[] geographyCollectionWellKnownBinary, int coordinateSystemId)
		{
			Check.NotNull<byte[]>(geographyCollectionWellKnownBinary, "geographyCollectionWellKnownBinary");
			return DbSpatialServices.Default.GeographyCollectionFromBinary(geographyCollectionWellKnownBinary, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value based on the specified Geography Markup Language (GML) value.
		/// </summary>
		/// <returns>
		/// A new DbGeography value as defined by the GML value with the default geography coordinate system identifier (SRID) (
		/// <see cref="P:System.Data.Entity.Spatial.DbGeography.DefaultCoordinateSystemId" />
		/// ).
		/// </returns>
		/// <param name="geographyMarkup">A string that contains a Geography Markup Language (GML) representation of the geography value.</param>
		// Token: 0x06004988 RID: 18824 RVA: 0x0015F9DF File Offset: 0x0015DBDF
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml")]
		public static DbGeography FromGml(string geographyMarkup)
		{
			Check.NotNull<string>(geographyMarkup, "geographyMarkup");
			return DbSpatialServices.Default.GeographyFromGml(geographyMarkup);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value based on the specified Geography Markup Language (GML) value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the GML value with the specified coordinate system identifier.</returns>
		/// <param name="geographyMarkup">A string that contains a Geography Markup Language (GML) representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004989 RID: 18825 RVA: 0x0015F9F8 File Offset: 0x0015DBF8
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml")]
		public static DbGeography FromGml(string geographyMarkup, int coordinateSystemId)
		{
			Check.NotNull<string>(geographyMarkup, "geographyMarkup");
			return DbSpatialServices.Default.GeographyFromGml(geographyMarkup, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value based on the specified well known text value.
		/// </summary>
		/// <returns>
		/// A new DbGeography value as defined by the well known text value with the default geography coordinate system identifier (SRID) (
		/// <see cref="P:System.Data.Entity.Spatial.DbGeography.DefaultCoordinateSystemId" />
		/// ).
		/// </returns>
		/// <param name="wellKnownText">A string that contains a well known text representation of the geography value.</param>
		// Token: 0x0600498A RID: 18826 RVA: 0x0015FA12 File Offset: 0x0015DC12
		public static DbGeography FromText(string wellKnownText)
		{
			Check.NotNull<string>(wellKnownText, "wellKnownText");
			return DbSpatialServices.Default.GeographyFromText(wellKnownText);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value based on the specified well known text value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known text value with the specified coordinate system identifier.</returns>
		/// <param name="wellKnownText">A string that contains a well known text representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x0600498B RID: 18827 RVA: 0x0015FA2B File Offset: 0x0015DC2B
		public static DbGeography FromText(string wellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(wellKnownText, "wellKnownText");
			return DbSpatialServices.Default.GeographyFromText(wellKnownText, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> line value based on the specified well known text value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known text value with the specified coordinate system identifier.</returns>
		/// <param name="lineWellKnownText">A string that contains a well known text representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x0600498C RID: 18828 RVA: 0x0015FA45 File Offset: 0x0015DC45
		public static DbGeography LineFromText(string lineWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(lineWellKnownText, "lineWellKnownText");
			return DbSpatialServices.Default.GeographyLineFromText(lineWellKnownText, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> point value based on the specified well known text value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known text value with the specified coordinate system identifier.</returns>
		/// <param name="pointWellKnownText">A string that contains a well known text representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x0600498D RID: 18829 RVA: 0x0015FA5F File Offset: 0x0015DC5F
		public static DbGeography PointFromText(string pointWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(pointWellKnownText, "pointWellKnownText");
			return DbSpatialServices.Default.GeographyPointFromText(pointWellKnownText, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> polygon value based on the specified well known text value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known text value with the specified coordinate system identifier.</returns>
		/// <param name="polygonWellKnownText">A string that contains a well known text representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x0600498E RID: 18830 RVA: 0x0015FA79 File Offset: 0x0015DC79
		public static DbGeography PolygonFromText(string polygonWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(polygonWellKnownText, "polygonWellKnownText");
			return DbSpatialServices.Default.GeographyPolygonFromText(polygonWellKnownText, coordinateSystemId);
		}

		/// <summary>Returns the multiline value from a well-known text value.</summary>
		/// <returns>The multiline value from a well-known text value.</returns>
		/// <param name="multiLineWellKnownText">The well-known text.</param>
		/// <param name="coordinateSystemId">The coordinate system identifier.</param>
		// Token: 0x0600498F RID: 18831 RVA: 0x0015FA93 File Offset: 0x0015DC93
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		public static DbGeography MultiLineFromText(string multiLineWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(multiLineWellKnownText, "multiLineWellKnownText");
			return DbSpatialServices.Default.GeographyMultiLineFromText(multiLineWellKnownText, coordinateSystemId);
		}

		/// <summary>Returns the multipoint value from a well-known text value.</summary>
		/// <returns>The multipoint value from a well-known text value.</returns>
		/// <param name="multiPointWellKnownText">The well-known text value.</param>
		/// <param name="coordinateSystemId">The coordinate system identifier.</param>
		// Token: 0x06004990 RID: 18832 RVA: 0x0015FAAD File Offset: 0x0015DCAD
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiPoint", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiPoint", Justification = "Match OGC, EDM")]
		public static DbGeography MultiPointFromText(string multiPointWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(multiPointWellKnownText, "multiPointWellKnownText");
			return DbSpatialServices.Default.GeographyMultiPointFromText(multiPointWellKnownText, coordinateSystemId);
		}

		/// <summary>Returns the multi polygon value from a well-known text value.</summary>
		/// <returns>The multi polygon value from a well-known text value.</returns>
		/// <param name="multiPolygonWellKnownText">The multi polygon well-known text value.</param>
		/// <param name="coordinateSystemId">The coordinate system identifier.</param>
		// Token: 0x06004991 RID: 18833 RVA: 0x0015FAC7 File Offset: 0x0015DCC7
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Match OGC, EDM")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "Match OGC, EDM")]
		public static DbGeography MultiPolygonFromText(string multiPolygonWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(multiPolygonWellKnownText, "multiPolygonWellKnownText");
			return DbSpatialServices.Default.GeographyMultiPolygonFromText(multiPolygonWellKnownText, coordinateSystemId);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Spatial.DbGeography" /> collection value based on the specified well known text value and coordinate system identifier (SRID).
		/// </summary>
		/// <returns>A new DbGeography value as defined by the well known text value with the specified coordinate system identifier.</returns>
		/// <param name="geographyCollectionWellKnownText">A string that contains a well known text representation of the geography value.</param>
		/// <param name="coordinateSystemId">The identifier of the coordinate system that the new DbGeography value should use.</param>
		// Token: 0x06004992 RID: 18834 RVA: 0x0015FAE1 File Offset: 0x0015DCE1
		public static DbGeography GeographyCollectionFromText(string geographyCollectionWellKnownText, int coordinateSystemId)
		{
			Check.NotNull<string>(geographyCollectionWellKnownText, "geographyCollectionWellKnownText");
			return DbSpatialServices.Default.GeographyCollectionFromText(geographyCollectionWellKnownText, coordinateSystemId);
		}

		/// <summary>Gets the identifier associated with the coordinate system.</summary>
		/// <returns>The identifier associated with the coordinate system.</returns>
		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06004993 RID: 18835 RVA: 0x0015FAFB File Offset: 0x0015DCFB
		public int CoordinateSystemId
		{
			get
			{
				return this._spatialProvider.GetCoordinateSystemId(this);
			}
		}

		/// <summary>
		/// Gets the dimension of the given <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value or, if the value is a collections, the largest element dimension.
		/// </summary>
		/// <returns>
		/// The dimension of the given <see cref="T:System.Data.Entity.Spatial.DbGeography" /> value.
		/// </returns>
		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06004994 RID: 18836 RVA: 0x0015FB09 File Offset: 0x0015DD09
		public int Dimension
		{
			get
			{
				return this._spatialProvider.GetDimension(this);
			}
		}

		/// <summary>Gets the spatial type name of the DBGeography.</summary>
		/// <returns>The spatial type name of the DBGeography.</returns>
		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06004995 RID: 18837 RVA: 0x0015FB17 File Offset: 0x0015DD17
		public string SpatialTypeName
		{
			get
			{
				return this._spatialProvider.GetSpatialTypeName(this);
			}
		}

		/// <summary>Gets a nullable Boolean value indicating whether this DbGeography value is empty.</summary>
		/// <returns>True if this DbGeography value is empty; otherwise, false.</returns>
		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06004996 RID: 18838 RVA: 0x0015FB25 File Offset: 0x0015DD25
		public bool IsEmpty
		{
			get
			{
				return this._spatialProvider.GetIsEmpty(this);
			}
		}

		/// <summary> Generates the well known text representation of this DbGeography value.  Includes only Longitude and Latitude for points. </summary>
		/// <returns>A string containing the well known text representation of this DbGeography value.</returns>
		// Token: 0x06004997 RID: 18839 RVA: 0x0015FB33 File Offset: 0x0015DD33
		public virtual string AsText()
		{
			return this._spatialProvider.AsText(this);
		}

		// Token: 0x06004998 RID: 18840 RVA: 0x0015FB41 File Offset: 0x0015DD41
		internal string AsTextIncludingElevationAndMeasure()
		{
			return this._spatialProvider.AsTextIncludingElevationAndMeasure(this);
		}

		/// <summary> Generates the well known binary representation of this DbGeography value. </summary>
		/// <returns>The well-known binary representation of this DbGeography value.</returns>
		// Token: 0x06004999 RID: 18841 RVA: 0x0015FB4F File Offset: 0x0015DD4F
		public byte[] AsBinary()
		{
			return this._spatialProvider.AsBinary(this);
		}

		/// <summary> Generates the Geography Markup Language (GML) representation of this DbGeography value. </summary>
		/// <returns>A string containing the GML representation of this DbGeography value.</returns>
		// Token: 0x0600499A RID: 18842 RVA: 0x0015FB5D File Offset: 0x0015DD5D
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml")]
		public string AsGml()
		{
			return this._spatialProvider.AsGml(this);
		}

		/// <summary> Determines whether this DbGeography is spatially equal to the specified DbGeography argument. </summary>
		/// <returns>true if other is spatially equal to this geography value; otherwise false.</returns>
		/// <param name="other">The geography value that should be compared with this geography value for equality.</param>
		// Token: 0x0600499B RID: 18843 RVA: 0x0015FB6B File Offset: 0x0015DD6B
		public bool SpatialEquals(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.SpatialEquals(this, other);
		}

		/// <summary> Determines whether this DbGeography is spatially disjoint from the specified DbGeography argument. </summary>
		/// <returns>true if other is disjoint from this geography value; otherwise false.</returns>
		/// <param name="other">The geography value that should be compared with this geography value for disjointness.</param>
		// Token: 0x0600499C RID: 18844 RVA: 0x0015FB86 File Offset: 0x0015DD86
		public bool Disjoint(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.Disjoint(this, other);
		}

		/// <summary> Determines whether this DbGeography value spatially intersects the specified DbGeography argument. </summary>
		/// <returns>true if other intersects this geography value; otherwise false.</returns>
		/// <param name="other">The geography value that should be compared with this geography value for intersection.</param>
		// Token: 0x0600499D RID: 18845 RVA: 0x0015FBA1 File Offset: 0x0015DDA1
		public bool Intersects(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.Intersects(this, other);
		}

		/// <summary>Returns a geography object that represents the union of all points whose distance from a geography instance is less than or equal to a specified value.</summary>
		/// <returns>A geography object that represents the union of all points</returns>
		/// <param name="distance">The distance.</param>
		// Token: 0x0600499E RID: 18846 RVA: 0x0015FBBC File Offset: 0x0015DDBC
		public DbGeography Buffer(double? distance)
		{
			Check.NotNull<double>(distance, "distance");
			return this._spatialProvider.Buffer(this, distance.Value);
		}

		/// <summary> Computes the distance between the closest points in this DbGeography value and another DbGeography value. </summary>
		/// <returns>A double value that specifies the distance between the two closest points in this geography value and other.</returns>
		/// <param name="other">The geography value for which the distance from this value should be computed.</param>
		// Token: 0x0600499F RID: 18847 RVA: 0x0015FBDD File Offset: 0x0015DDDD
		public double? Distance(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return new double?(this._spatialProvider.Distance(this, other));
		}

		/// <summary> Computes the intersection of this DbGeography value and another DbGeography value. </summary>
		/// <returns>A new DbGeography value representing the intersection between this geography value and other.</returns>
		/// <param name="other">The geography value for which the intersection with this value should be computed.</param>
		// Token: 0x060049A0 RID: 18848 RVA: 0x0015FBFD File Offset: 0x0015DDFD
		public DbGeography Intersection(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.Intersection(this, other);
		}

		/// <summary> Computes the union of this DbGeography value and another DbGeography value. </summary>
		/// <returns>A new DbGeography value representing the union between this geography value and other.</returns>
		/// <param name="other">The geography value for which the union with this value should be computed.</param>
		// Token: 0x060049A1 RID: 18849 RVA: 0x0015FC18 File Offset: 0x0015DE18
		public DbGeography Union(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.Union(this, other);
		}

		/// <summary> Computes the difference of this DbGeography value and another DbGeography value. </summary>
		/// <returns>A new DbGeography value representing the difference between this geography value and other.</returns>
		/// <param name="other">The geography value for which the difference with this value should be computed.</param>
		// Token: 0x060049A2 RID: 18850 RVA: 0x0015FC33 File Offset: 0x0015DE33
		public DbGeography Difference(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.Difference(this, other);
		}

		/// <summary> Computes the symmetric difference of this DbGeography value and another DbGeography value. </summary>
		/// <returns>A new DbGeography value representing the symmetric difference between this geography value and other.</returns>
		/// <param name="other">The geography value for which the symmetric difference with this value should be computed.</param>
		// Token: 0x060049A3 RID: 18851 RVA: 0x0015FC4E File Offset: 0x0015DE4E
		public DbGeography SymmetricDifference(DbGeography other)
		{
			Check.NotNull<DbGeography>(other, "other");
			return this._spatialProvider.SymmetricDifference(this, other);
		}

		/// <summary> Gets the number of elements in this DbGeography value, if it represents a geography collection. &lt;returns&gt;The number of elements in this geography value, if it represents a collection of other geography values; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>The number of elements in this DbGeography value.</returns>
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x060049A4 RID: 18852 RVA: 0x0015FC69 File Offset: 0x0015DE69
		public int? ElementCount
		{
			get
			{
				return this._spatialProvider.GetElementCount(this);
			}
		}

		/// <summary> Returns an element of this DbGeography value from a specific position, if it represents a geography collection. &lt;param name="index"&gt;The position within this geography value from which the element should be taken.&lt;/param&gt;&lt;returns&gt;The element in this geography value at the specified position, if it represents a collection of other geography values; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>An element of this DbGeography value from a specific position</returns>
		/// <param name="index">The index.</param>
		// Token: 0x060049A5 RID: 18853 RVA: 0x0015FC77 File Offset: 0x0015DE77
		public DbGeography ElementAt(int index)
		{
			return this._spatialProvider.ElementAt(this, index);
		}

		/// <summary> Gets the Latitude coordinate of this DbGeography value, if it represents a point. &lt;returns&gt;The Latitude coordinate value of this geography value, if it represents a point; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>The Latitude coordinate of this DbGeography value.</returns>
		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060049A6 RID: 18854 RVA: 0x0015FC86 File Offset: 0x0015DE86
		public double? Latitude
		{
			get
			{
				return this._spatialProvider.GetLatitude(this);
			}
		}

		/// <summary> Gets the Longitude coordinate of this DbGeography value, if it represents a point. &lt;returns&gt;The Longitude coordinate value of this geography value, if it represents a point; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>The Longitude coordinate of this DbGeography value.</returns>
		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060049A7 RID: 18855 RVA: 0x0015FC94 File Offset: 0x0015DE94
		public double? Longitude
		{
			get
			{
				return this._spatialProvider.GetLongitude(this);
			}
		}

		/// <summary> Gets the elevation (Z coordinate) of this DbGeography value, if it represents a point. &lt;returns&gt;The elevation (Z coordinate) value of this geography value, if it represents a point; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>The elevation (Z coordinate) of this DbGeography value.</returns>
		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060049A8 RID: 18856 RVA: 0x0015FCA2 File Offset: 0x0015DEA2
		public double? Elevation
		{
			get
			{
				return this._spatialProvider.GetElevation(this);
			}
		}

		/// <summary> Gets the M (Measure) coordinate of this DbGeography value, if it represents a point. &lt;returns&gt;The M (Measure) coordinate value of this geography value, if it represents a point; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>The M (Measure) coordinate of this DbGeography value.</returns>
		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060049A9 RID: 18857 RVA: 0x0015FCB0 File Offset: 0x0015DEB0
		public double? Measure
		{
			get
			{
				return this._spatialProvider.GetMeasure(this);
			}
		}

		/// <summary> Gets a nullable double value that indicates the length of this DbGeography value, which may be null if this value does not represent a curve. </summary>
		/// <returns>A nullable double value that indicates the length of this DbGeography value.</returns>
		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060049AA RID: 18858 RVA: 0x0015FCBE File Offset: 0x0015DEBE
		public double? Length
		{
			get
			{
				return this._spatialProvider.GetLength(this);
			}
		}

		/// <summary> Gets a DbGeography value representing the start point of this value, which may be null if this DbGeography value does not represent a curve. </summary>
		/// <returns>A DbGeography value representing the start point of this value.</returns>
		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060049AB RID: 18859 RVA: 0x0015FCCC File Offset: 0x0015DECC
		public DbGeography StartPoint
		{
			get
			{
				return this._spatialProvider.GetStartPoint(this);
			}
		}

		/// <summary> Gets a DbGeography value representing the start point of this value, which may be null if this DbGeography value does not represent a curve. </summary>
		/// <returns>A DbGeography value representing the start point of this value.</returns>
		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060049AC RID: 18860 RVA: 0x0015FCDA File Offset: 0x0015DEDA
		public DbGeography EndPoint
		{
			get
			{
				return this._spatialProvider.GetEndPoint(this);
			}
		}

		/// <summary> Gets a nullable Boolean value indicating whether this DbGeography value is closed, which may be null if this value does not represent a curve. </summary>
		/// <returns>True if this DbGeography value is closed; otherwise, false.</returns>
		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060049AD RID: 18861 RVA: 0x0015FCE8 File Offset: 0x0015DEE8
		public bool? IsClosed
		{
			get
			{
				return this._spatialProvider.GetIsClosed(this);
			}
		}

		/// <summary> Gets the number of points in this DbGeography value, if it represents a linestring or linear ring. &lt;returns&gt;The number of elements in this geography value, if it represents a linestring or linear ring; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>The number of points in this DbGeography value.</returns>
		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060049AE RID: 18862 RVA: 0x0015FCF6 File Offset: 0x0015DEF6
		public int? PointCount
		{
			get
			{
				return this._spatialProvider.GetPointCount(this);
			}
		}

		/// <summary> Returns an element of this DbGeography value from a specific position, if it represents a linestring or linear ring. &lt;param name="index"&gt;The position within this geography value from which the element should be taken.&lt;/param&gt;&lt;returns&gt;The element in this geography value at the specified position, if it represents a linestring or linear ring; otherwise null.&lt;/returns&gt;</summary>
		/// <returns>An element of this DbGeography value from a specific position</returns>
		/// <param name="index">The index.</param>
		// Token: 0x060049AF RID: 18863 RVA: 0x0015FD04 File Offset: 0x0015DF04
		public DbGeography PointAt(int index)
		{
			return this._spatialProvider.PointAt(this, index);
		}

		/// <summary> Gets a nullable double value that indicates the area of this DbGeography value, which may be null if this value does not represent a surface. </summary>
		/// <returns>A nullable double value that indicates the area of this DbGeography value.</returns>
		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060049B0 RID: 18864 RVA: 0x0015FD13 File Offset: 0x0015DF13
		public double? Area
		{
			get
			{
				return this._spatialProvider.GetArea(this);
			}
		}

		/// <summary> Returns a string representation of the geography value. </summary>
		/// <returns>A string representation of the geography value.</returns>
		// Token: 0x060049B1 RID: 18865 RVA: 0x0015FD24 File Offset: 0x0015DF24
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "SRID={1};{0}", new object[]
			{
				this.WellKnownValue.WellKnownText ?? base.ToString(),
				this.CoordinateSystemId
			});
		}

		// Token: 0x04001B4E RID: 6990
		private DbSpatialServices _spatialProvider;

		// Token: 0x04001B4F RID: 6991
		private object _providerValue;
	}
}
