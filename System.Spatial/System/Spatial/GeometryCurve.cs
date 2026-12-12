using System;

namespace System.Spatial
{
	/// <summary>Represents the geometry curve.</summary>
	// Token: 0x02000024 RID: 36
	public abstract class GeometryCurve : Geometry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryCurve" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x0600011E RID: 286 RVA: 0x00003E50 File Offset: 0x00002050
		protected GeometryCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
