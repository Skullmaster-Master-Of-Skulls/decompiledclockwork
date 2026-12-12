using System;

namespace System.Spatial
{
	/// <summary>Represents the spatial interface.</summary>
	// Token: 0x02000014 RID: 20
	public interface ISpatial
	{
		/// <summary>Gets the coordinate system.</summary>
		/// <returns>The coordinate system.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000D3 RID: 211
		CoordinateSystem CoordinateSystem { get; }

		/// <summary>Gets a value that indicates whether the spatial type is empty.</summary>
		/// <returns>true if the spatial type is empty; otherwise, false.</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D4 RID: 212
		bool IsEmpty { get; }
	}
}
