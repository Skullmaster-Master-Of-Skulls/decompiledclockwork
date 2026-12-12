using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a definition of an EDM collection type.
	/// </summary>
	// Token: 0x0200006C RID: 108
	public interface IEdmCollectionType : IEdmType, IEdmElement
	{
		/// <summary>
		/// Gets the element type of this collection.
		/// </summary>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001C1 RID: 449
		IEdmTypeReference ElementType { get; }
	}
}
