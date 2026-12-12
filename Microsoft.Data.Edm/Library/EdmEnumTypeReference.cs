using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM enumeration type.
	/// </summary>
	// Token: 0x02000195 RID: 405
	public class EdmEnumTypeReference : EdmTypeReference, IEdmEnumTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmEnumTypeReference" /> class.
		/// </summary>
		/// <param name="enumType">The definition refered to by this reference.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x060008E0 RID: 2272 RVA: 0x00018467 File Offset: 0x00016667
		public EdmEnumTypeReference(IEdmEnumType enumType, bool isNullable)
			: base(enumType, isNullable)
		{
		}
	}
}
