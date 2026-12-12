using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Defines EDM container element types.
	/// </summary>
	// Token: 0x020001BD RID: 445
	public enum EdmContainerElementKind
	{
		/// <summary>
		/// Represents an element where the container kind is unknown or in error.
		/// </summary>
		// Token: 0x040004F0 RID: 1264
		None,
		/// <summary>
		/// Represents an element implementing <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" />. 
		/// </summary>
		// Token: 0x040004F1 RID: 1265
		EntitySet,
		/// <summary>
		/// Represents an element implementing <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" />.
		/// </summary>
		// Token: 0x040004F2 RID: 1266
		FunctionImport
	}
}
