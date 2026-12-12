using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM primitive type.
	/// </summary>
	// Token: 0x020000E6 RID: 230
	public class EdmPrimitiveTypeReference : EdmTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmPrimitiveTypeReference" /> class.
		/// </summary>
		/// <param name="definition">The type this reference refers to.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x060004A1 RID: 1185 RVA: 0x0000C284 File Offset: 0x0000A484
		public EdmPrimitiveTypeReference(IEdmPrimitiveType definition, bool isNullable)
			: base(definition, isNullable)
		{
		}
	}
}
