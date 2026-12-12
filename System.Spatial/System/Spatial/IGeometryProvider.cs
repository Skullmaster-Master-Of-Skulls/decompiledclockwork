using System;

namespace System.Spatial
{
	/// <summary>Provides access to the geometry objects that this object constructs.</summary>
	// Token: 0x0200002F RID: 47
	public interface IGeometryProvider
	{
		/// <summary>Fires when the provider constructs a geometry object.</summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600014A RID: 330
		// (remove) Token: 0x0600014B RID: 331
		event Action<Geometry> ProduceGeometry;

		/// <summary>Gets the geometry object that was constructed most recently.</summary>
		/// <returns>The geometry object that was constructed.</returns>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600014C RID: 332
		Geometry ConstructedGeometry { get; }
	}
}
