using System;

namespace System.Spatial
{
	/// <summary>Represents the geography surface.</summary>
	// Token: 0x02000016 RID: 22
	public abstract class GeographySurface : Geography
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographySurface" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000DF RID: 223 RVA: 0x00003815 File Offset: 0x00001A15
		protected GeographySurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
