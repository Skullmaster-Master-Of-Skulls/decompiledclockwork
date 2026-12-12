using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM row type.
	/// </summary>
	// Token: 0x020001EB RID: 491
	public class EdmRowTypeReference : EdmTypeReference, IEdmRowTypeReference, IEdmStructuredTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmRowTypeReference" /> class.
		/// </summary>
		/// <param name="rowType">Type that describes this value.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x06000BA4 RID: 2980 RVA: 0x00021CCD File Offset: 0x0001FECD
		public EdmRowTypeReference(IEdmRowType rowType, bool isNullable)
			: base(rowType, isNullable)
		{
		}
	}
}
