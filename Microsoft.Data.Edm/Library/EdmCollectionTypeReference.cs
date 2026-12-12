using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM collection type.
	/// </summary>
	// Token: 0x020001A8 RID: 424
	public class EdmCollectionTypeReference : EdmTypeReference, IEdmCollectionTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmCollectionTypeReference" /> class.
		/// </summary>
		/// <param name="collectionType">The type definition this reference refers to.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x0600092C RID: 2348 RVA: 0x00018936 File Offset: 0x00016B36
		public EdmCollectionTypeReference(IEdmCollectionType collectionType, bool isNullable)
			: base(collectionType, isNullable)
		{
		}
	}
}
