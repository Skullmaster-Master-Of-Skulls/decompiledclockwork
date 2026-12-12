using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a reference to an EDM spatial type.
	/// </summary>
	// Token: 0x02000094 RID: 148
	public interface IEdmSpatialTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Gets the Spatial Reference Identifier of this spatial type.
		/// </summary>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600026C RID: 620
		int? SpatialReferenceIdentifier { get; }
	}
}
