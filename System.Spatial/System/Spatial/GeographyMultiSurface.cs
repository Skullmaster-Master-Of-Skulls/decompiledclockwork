using System;

namespace System.Spatial
{
	/// <summary>Represents the multi-surface of geography.</summary>
	// Token: 0x0200001E RID: 30
	public abstract class GeographyMultiSurface : GeographyCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyMultiSurface" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000FA RID: 250 RVA: 0x00003A24 File Offset: 0x00001C24
		protected GeographyMultiSurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
