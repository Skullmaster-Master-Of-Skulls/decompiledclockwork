using System;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Internal pipeline Inteface that washes the distinction between Geography and Geometry
	/// </summary>
	// Token: 0x0200000C RID: 12
	internal abstract class TypeWashedPipeline
	{
		/// <summary>
		/// Gets a value indicating whether this instance is geography.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is geography; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600008E RID: 142
		public abstract bool IsGeography { get; }

		/// <summary>
		/// Set the coordinate system based on the given EPSG ID
		/// </summary>
		/// <param name="epsgId">The coordinate system ID to set. Null indicates the default should be used</param>
		// Token: 0x0600008F RID: 143
		internal abstract void SetCoordinateSystem(int? epsgId);

		/// <summary>
		/// Setup the pipeline for reuse
		/// </summary>
		// Token: 0x06000090 RID: 144
		internal abstract void Reset();

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		// Token: 0x06000091 RID: 145
		internal abstract void BeginGeo(SpatialType type);

		/// <summary>
		/// Begin drawing a figure
		/// </summary>
		/// <param name="coordinate1">X or Latitude Coordinate</param>
		/// <param name="coordinate2">Y or Longitude Coordinate</param>
		/// <param name="coordinate3">Z Coordinate</param>
		/// <param name="coordinate4">M Coordinate</param>
		// Token: 0x06000092 RID: 146
		internal abstract void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4);

		/// <summary>
		/// Add a control point to the current figure
		/// </summary>
		/// <param name="coordinate1">First coordinate</param>
		/// <param name="coordinate2">Second coordinate</param>
		/// <param name="coordinate3">Third coordinate</param>
		/// <param name="coordinate4">Fourth coordinate</param>
		// Token: 0x06000093 RID: 147
		internal abstract void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4);

		/// <summary>
		/// Ends the current figure
		/// </summary>
		// Token: 0x06000094 RID: 148
		internal abstract void EndFigure();

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x06000095 RID: 149
		internal abstract void EndGeo();
	}
}
