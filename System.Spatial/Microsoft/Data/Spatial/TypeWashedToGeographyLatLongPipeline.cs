using System;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Adapter from the type washed API to Geography, where it assumes that coord1 is Latitude.
	/// </summary>
	// Token: 0x0200000D RID: 13
	internal class TypeWashedToGeographyLatLongPipeline : TypeWashedPipeline
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="output">The pipeline to redirect the calls to</param>
		// Token: 0x06000097 RID: 151 RVA: 0x00002B9A File Offset: 0x00000D9A
		public TypeWashedToGeographyLatLongPipeline(SpatialPipeline output)
		{
			this.output = output;
		}

		/// <summary>
		/// Gets a value indicating whether this instance is geography.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is geography; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002BAE File Offset: 0x00000DAE
		public override bool IsGeography
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Set the coordinate system based on the given ID
		/// </summary>
		/// <param name="epsgId">The coordinate system ID to set. Null indicates the default should be used</param>
		// Token: 0x06000099 RID: 153 RVA: 0x00002BB4 File Offset: 0x00000DB4
		internal override void SetCoordinateSystem(int? epsgId)
		{
			CoordinateSystem coordinateSystem = CoordinateSystem.Geography(epsgId);
			this.output.SetCoordinateSystem(coordinateSystem);
		}

		/// <summary>
		/// Setup the pipeline for reuse
		/// </summary>
		// Token: 0x0600009A RID: 154 RVA: 0x00002BD4 File Offset: 0x00000DD4
		internal override void Reset()
		{
			this.output.Reset();
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		// Token: 0x0600009B RID: 155 RVA: 0x00002BE1 File Offset: 0x00000DE1
		internal override void BeginGeo(SpatialType type)
		{
			this.output.BeginGeography(type);
		}

		/// <summary>
		/// Begin drawing a figure
		/// </summary>
		/// <param name="coordinate1">1st Coordinate</param>
		/// <param name="coordinate2">2nd Coordinate</param>
		/// <param name="coordinate3">3rd Coordinate</param>
		/// <param name="coordinate4">4th Coordinate</param>
		// Token: 0x0600009C RID: 156 RVA: 0x00002BEF File Offset: 0x00000DEF
		internal override void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
		{
			this.output.BeginFigure(new GeographyPosition(coordinate1, coordinate2, coordinate3, coordinate4));
		}

		/// <summary>
		/// Draw a line to a point in the specified coordinate
		/// </summary>
		/// <param name="coordinate1">1st Coordinate</param>
		/// <param name="coordinate2">2nd Coordinate</param>
		/// <param name="coordinate3">3rd Coordinate</param>
		/// <param name="coordinate4">4th Coordinate</param>
		// Token: 0x0600009D RID: 157 RVA: 0x00002C06 File Offset: 0x00000E06
		internal override void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
		{
			this.output.LineTo(new GeographyPosition(coordinate1, coordinate2, coordinate3, coordinate4));
		}

		/// <summary>
		/// Ends the current figure
		/// </summary>
		// Token: 0x0600009E RID: 158 RVA: 0x00002C1D File Offset: 0x00000E1D
		internal override void EndFigure()
		{
			this.output.EndFigure();
		}

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x0600009F RID: 159 RVA: 0x00002C2A File Offset: 0x00000E2A
		internal override void EndGeo()
		{
			this.output.EndGeography();
		}

		/// <summary>
		/// The pipeline to redirect the calls to
		/// </summary>
		// Token: 0x0400000F RID: 15
		private readonly GeographyPipeline output;
	}
}
