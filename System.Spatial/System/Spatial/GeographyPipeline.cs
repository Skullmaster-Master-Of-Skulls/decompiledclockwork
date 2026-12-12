using System;

namespace System.Spatial
{
	/// <summary>Represents the pipeline of geography.</summary>
	// Token: 0x02000006 RID: 6
	public abstract class GeographyPipeline
	{
		/// <summary>Begins drawing a spatial object.</summary>
		/// <param name="type">The spatial type of the object.</param>
		// Token: 0x0600003E RID: 62
		public abstract void BeginGeography(SpatialType type);

		/// <summary>Begins drawing a figure.</summary>
		/// <param name="position">The position of the figure.</param>
		// Token: 0x0600003F RID: 63
		public abstract void BeginFigure(GeographyPosition position);

		/// <summary>Draws a point in the specified coordinate.</summary>
		/// <param name="position">The position of the line.</param>
		// Token: 0x06000040 RID: 64
		public abstract void LineTo(GeographyPosition position);

		/// <summary>Ends the current figure.</summary>
		// Token: 0x06000041 RID: 65
		public abstract void EndFigure();

		/// <summary>Ends the current spatial object.</summary>
		// Token: 0x06000042 RID: 66
		public abstract void EndGeography();

		/// <summary>Sets the coordinate system.</summary>
		/// <param name="coordinateSystem">The coordinate system to set.</param>
		// Token: 0x06000043 RID: 67
		public abstract void SetCoordinateSystem(CoordinateSystem coordinateSystem);

		/// <summary>Resets the pipeline.</summary>
		// Token: 0x06000044 RID: 68
		public abstract void Reset();
	}
}
