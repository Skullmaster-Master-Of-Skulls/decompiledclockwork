using System;
using System.Collections.ObjectModel;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Geometry Line String
	/// </summary>
	// Token: 0x0200005B RID: 91
	internal class GeometryLineStringImplementation : GeometryLineString
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="coordinateSystem">CoordinateSystem</param>
		/// <param name="creator">The implementation that created this instance.</param>
		/// <param name="points">The point list</param>
		// Token: 0x06000253 RID: 595 RVA: 0x000068F4 File Offset: 0x00004AF4
		internal GeometryLineStringImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeometryPoint[] points)
			: base(coordinateSystem, creator)
		{
			this.points = points ?? new GeometryPoint[0];
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="creator">The implementation that created this instance.</param>
		/// <param name="points">The point list</param>
		// Token: 0x06000254 RID: 596 RVA: 0x0000690F File Offset: 0x00004B0F
		internal GeometryLineStringImplementation(SpatialImplementation creator, params GeometryPoint[] points)
			: this(CoordinateSystem.DefaultGeometry, creator, points)
		{
		}

		/// <summary>
		/// Is LineString Empty
		/// </summary>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000691E File Offset: 0x00004B1E
		public override bool IsEmpty
		{
			get
			{
				return this.points.Length == 0;
			}
		}

		/// <summary>
		/// Point list
		/// </summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000692B File Offset: 0x00004B2B
		public override ReadOnlyCollection<GeometryPoint> Points
		{
			get
			{
				return new ReadOnlyCollection<GeometryPoint>(this.points);
			}
		}

		/// <summary>
		/// Sends the current spatial object to the given pipeline
		/// </summary>
		/// <param name="pipeline">The spatial pipeline</param>
		// Token: 0x06000257 RID: 599 RVA: 0x00006938 File Offset: 0x00004B38
		public override void SendTo(GeometryPipeline pipeline)
		{
			base.SendTo(pipeline);
			pipeline.BeginGeometry(SpatialType.LineString);
			this.SendFigure(pipeline);
			pipeline.EndGeometry();
		}

		/// <summary>
		/// Points array
		/// </summary>
		// Token: 0x0400006F RID: 111
		private GeometryPoint[] points;
	}
}
