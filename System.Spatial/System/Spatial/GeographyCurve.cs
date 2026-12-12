using System;

namespace System.Spatial
{
	/// <summary>Represents the curve of geography.</summary>
	// Token: 0x02000018 RID: 24
	public abstract class GeographyCurve : Geography
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyCurve" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this geography curve.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000E4 RID: 228 RVA: 0x00003884 File Offset: 0x00001A84
		protected GeographyCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}
	}
}
