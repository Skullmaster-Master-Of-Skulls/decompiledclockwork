using System;

namespace System.Spatial
{
	/// <summary>Represents the geometry multi-curve.</summary>
	// Token: 0x02000026 RID: 38
	public abstract class GeometryMultiCurve : GeometryCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryMultiCurve" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000124 RID: 292 RVA: 0x00003EBC File Offset: 0x000020BC
		protected GeometryMultiCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
