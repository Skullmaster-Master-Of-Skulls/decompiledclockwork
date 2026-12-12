using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Defines EDM term kinds.
	/// </summary>
	// Token: 0x02000129 RID: 297
	public enum EdmTermKind
	{
		/// <summary>
		/// Represents a term with unknown or error kind.
		/// </summary>
		// Token: 0x0400020B RID: 523
		None,
		/// <summary>
		/// Represents a term implementing <see cref="T:Microsoft.Data.Edm.IEdmStructuredType" /> and <see cref="T:Microsoft.Data.Edm.IEdmSchemaType" />.
		/// </summary>
		// Token: 0x0400020C RID: 524
		Type,
		/// <summary>
		/// Represents a term implementing <see cref="T:Microsoft.Data.Edm.IEdmValueTerm" />.
		/// </summary>
		// Token: 0x0400020D RID: 525
		Value
	}
}
