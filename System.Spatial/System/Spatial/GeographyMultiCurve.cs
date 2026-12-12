using System;

namespace System.Spatial
{
	/// <summary>Represents the multi-curve of geography.</summary>
	// Token: 0x0200001B RID: 27
	public abstract class GeographyMultiCurve : GeographyCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyMultiCurve" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000EF RID: 239 RVA: 0x00003954 File Offset: 0x00001B54
		protected GeographyMultiCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
