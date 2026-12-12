using System;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Adapter from the type washed API to Geometry, where it assumes that coord1 is X.
	/// </summary>
	// Token: 0x02000068 RID: 104
	internal class TypeWashedToGeometryPipeline : TypeWashedPipeline
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="output">The pipeline to redirect the calls to</param>
		// Token: 0x060002A4 RID: 676 RVA: 0x00007984 File Offset: 0x00005B84
		public TypeWashedToGeometryPipeline(SpatialPipeline output)
		{
			this.output = output;
		}

		/// <summary>
		/// Gets a value indicating whether this instance is geography.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is geography; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00007998 File Offset: 0x00005B98
		public override bool IsGeography
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Set the coordinate system based on the given ID
		/// </summary>
		/// <param name="epsgId">The coordinate system ID to set. Null indicates the default should be used</param>
		// Token: 0x060002A6 RID: 678 RVA: 0x0000799C File Offset: 0x00005B9C
		internal override void SetCoordinateSystem(int? epsgId)
		{
			CoordinateSystem coordinateSystem = CoordinateSystem.Geometry(epsgId);
			this.output.SetCoordinateSystem(coordinateSystem);
		}

		/// <summary>
		/// Setup the pipeline for reuse
		/// </summary>
		// Token: 0x060002A7 RID: 679 RVA: 0x000079BC File Offset: 0x00005BBC
		internal override void Reset()
		{
			this.output.Reset();
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		// Token: 0x060002A8 RID: 680 RVA: 0x000079C9 File Offset: 0x00005BC9
		internal override void BeginGeo(SpatialType type)
		{
			this.output.BeginGeometry(type);
		}

		/// <summary>
		/// Begin drawing a figure
		/// </summary>
		/// <param name="coordinate1">1st Coordinate</param>
		/// <param name="coordinate2">2nd Coordinate</param>
		/// <param name="coordinate3">3rd Coordinate</param>
		/// <param name="coordinate4">4th Coordinate</param>
		// Token: 0x060002A9 RID: 681 RVA: 0x000079D7 File Offset: 0x00005BD7
		internal override void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
		{
			this.output.BeginFigure(new GeometryPosition(coordinate1, coordinate2, coordinate3, coordinate4));
		}

		/// <summary>
		/// Draw a line to a point in the specified coordinate
		/// </summary>
		/// <param name="coordinate1">1st Coordinate</param>
		/// <param name="coordinate2">2nd Coordinate</param>
		/// <param name="coordinate3">3rd Coordinate</param>
		/// <param name="coordinate4">4th Coordinate</param>
		// Token: 0x060002AA RID: 682 RVA: 0x000079EE File Offset: 0x00005BEE
		internal override void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
		{
			this.output.LineTo(new GeometryPosition(coordinate1, coordinate2, coordinate3, coordinate4));
		}

		/// <summary>
		/// Ends the current figure
		/// </summary>
		// Token: 0x060002AB RID: 683 RVA: 0x00007A05 File Offset: 0x00005C05
		internal override void EndFigure()
		{
			this.output.EndFigure();
		}

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x060002AC RID: 684 RVA: 0x00007A12 File Offset: 0x00005C12
		internal override void EndGeo()
		{
			this.output.EndGeometry();
		}

		/// <summary>
		/// The pipeline to redirect the calls to
		/// </summary>
		// Token: 0x040000B6 RID: 182
		private readonly GeometryPipeline output;
	}
}
