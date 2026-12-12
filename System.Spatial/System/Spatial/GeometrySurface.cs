using System;

namespace System.Spatial
{
	/// <summary>Represents a geometry surface.</summary>
	// Token: 0x0200002C RID: 44
	public abstract class GeometrySurface : Geometry
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="coordinateSystem">The CoordinateSystem</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000141 RID: 321 RVA: 0x0000421A File Offset: 0x0000241A
		internal GeometrySurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
