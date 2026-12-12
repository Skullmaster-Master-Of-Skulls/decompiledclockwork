using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Defines EDM property types.
	/// </summary>
	// Token: 0x020001C1 RID: 449
	public enum EdmPropertyKind
	{
		/// <summary>
		/// Represents a property implementing <see cref="T:Microsoft.Data.Edm.IEdmStructuralProperty" />.
		/// </summary>
		// Token: 0x04000501 RID: 1281
		Structural,
		/// <summary>
		/// Represents a property implementing <see cref="T:Microsoft.Data.Edm.IEdmNavigationProperty" />. 
		/// </summary>
		// Token: 0x04000502 RID: 1282
		Navigation,
		/// <summary>
		/// Represents a property with an unknown or error kind.
		/// </summary>
		// Token: 0x04000503 RID: 1283
		None
	}
}
