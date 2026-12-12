using System;

namespace System.Spatial
{
	/// <summary>Represents the pipeline of geometry.</summary>
	// Token: 0x02000008 RID: 8
	public abstract class GeometryPipeline
	{
		/// <summary>Begins drawing a spatial object.</summary>
		/// <param name="type">The spatial type of the object.</param>
		// Token: 0x0600004E RID: 78
		public abstract void BeginGeometry(SpatialType type);

		/// <summary>Begins drawing a figure.</summary>
		/// <param name="position">The position of the figure.</param>
		// Token: 0x0600004F RID: 79
		public abstract void BeginFigure(GeometryPosition position);

		/// <summary>Draws a point in the specified coordinate.</summary>
		/// <param name="position">The position of the line.</param>
		// Token: 0x06000050 RID: 80
		public abstract void LineTo(GeometryPosition position);

		/// <summary>Ends the current figure.</summary>
		// Token: 0x06000051 RID: 81
		public abstract void EndFigure();

		/// <summary>Ends the current spatial object.</summary>
		// Token: 0x06000052 RID: 82
		public abstract void EndGeometry();

		/// <summary>Sets the coordinate system.</summary>
		/// <param name="coordinateSystem">The coordinate system to set.</param>
		// Token: 0x06000053 RID: 83
		public abstract void SetCoordinateSystem(CoordinateSystem coordinateSystem);

		/// <summary>Resets the pipeline.</summary>
		// Token: 0x06000054 RID: 84
		public abstract void Reset();
	}
}
