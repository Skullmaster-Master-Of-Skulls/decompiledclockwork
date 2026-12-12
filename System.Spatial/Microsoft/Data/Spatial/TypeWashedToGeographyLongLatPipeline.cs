using System;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Adapter from the type washed API to Geography, where it assumes that coord1 is Longitude.
	/// </summary>
	// Token: 0x0200000E RID: 14
	internal class TypeWashedToGeographyLongLatPipeline : TypeWashedPipeline
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="output">The pipeline to redirect the calls to</param>
		// Token: 0x060000A0 RID: 160 RVA: 0x00002C37 File Offset: 0x00000E37
		public TypeWashedToGeographyLongLatPipeline(SpatialPipeline output)
		{
			this.output = output;
		}

		/// <summary>
		/// Gets a value indicating whether this instance is geography.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is geography; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002C4B File Offset: 0x00000E4B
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
		// Token: 0x060000A2 RID: 162 RVA: 0x00002C50 File Offset: 0x00000E50
		internal override void SetCoordinateSystem(int? epsgId)
		{
			CoordinateSystem coordinateSystem = CoordinateSystem.Geography(epsgId);
			this.output.SetCoordinateSystem(coordinateSystem);
		}

		/// <summary>
		/// Setup the pipeline for reuse
		/// </summary>
		// Token: 0x060000A3 RID: 163 RVA: 0x00002C70 File Offset: 0x00000E70
		internal override void Reset()
		{
			this.output.Reset();
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		// Token: 0x060000A4 RID: 164 RVA: 0x00002C7D File Offset: 0x00000E7D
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
		// Token: 0x060000A5 RID: 165 RVA: 0x00002C8B File Offset: 0x00000E8B
		internal override void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
		{
			this.output.BeginFigure(new GeographyPosition(coordinate2, coordinate1, coordinate3, coordinate4));
		}

		/// <summary>
		/// Draw a line to a point in the specified coordinate
		/// </summary>
		/// <param name="coordinate1">1st Coordinate</param>
		/// <param name="coordinate2">2nd Coordinate</param>
		/// <param name="coordinate3">3rd Coordinate</param>
		/// <param name="coordinate4">4th Coordinate</param>
		// Token: 0x060000A6 RID: 166 RVA: 0x00002CA2 File Offset: 0x00000EA2
		internal override void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
		{
			this.output.LineTo(new GeographyPosition(coordinate2, coordinate1, coordinate3, coordinate4));
		}

		/// <summary>
		/// Ends the current figure
		/// </summary>
		// Token: 0x060000A7 RID: 167 RVA: 0x00002CB9 File Offset: 0x00000EB9
		internal override void EndFigure()
		{
			this.output.EndFigure();
		}

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x060000A8 RID: 168 RVA: 0x00002CC6 File Offset: 0x00000EC6
		internal override void EndGeo()
		{
			this.output.EndGeography();
		}

		/// <summary>
		/// The pipeline to redirect the calls to
		/// </summary>
		// Token: 0x04000010 RID: 16
		private readonly GeographyPipeline output;
	}
}
