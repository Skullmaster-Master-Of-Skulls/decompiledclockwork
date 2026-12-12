using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM complex type.
	/// </summary>
	// Token: 0x020000F0 RID: 240
	public class EdmComplexTypeReference : EdmTypeReference, IEdmComplexTypeReference, IEdmStructuredTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmComplexTypeReference" /> class.
		/// </summary>
		/// <param name="complexType">The type definition this reference refers to.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x060004BD RID: 1213 RVA: 0x0000C41B File Offset: 0x0000A61B
		public EdmComplexTypeReference(IEdmComplexType complexType, bool isNullable)
			: base(complexType, isNullable)
		{
		}
	}
}
