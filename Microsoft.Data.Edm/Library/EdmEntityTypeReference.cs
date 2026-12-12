using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM entity type.
	/// </summary>
	// Token: 0x020000FB RID: 251
	public class EdmEntityTypeReference : EdmTypeReference, IEdmEntityTypeReference, IEdmStructuredTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmEntityTypeReference" /> class.
		/// </summary>
		/// <param name="entityType">The definition refered to by this reference.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x060004E0 RID: 1248 RVA: 0x0000C63E File Offset: 0x0000A83E
		public EdmEntityTypeReference(IEdmEntityType entityType, bool isNullable)
			: base(entityType, isNullable)
		{
		}
	}
}
