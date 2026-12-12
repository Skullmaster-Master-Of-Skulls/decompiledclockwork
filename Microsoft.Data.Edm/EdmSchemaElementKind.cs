using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Defines EDM schema element types.
	/// </summary>
	// Token: 0x020001C2 RID: 450
	public enum EdmSchemaElementKind
	{
		/// <summary>
		/// Represents a schema element with unknown or error kind.
		/// </summary>
		// Token: 0x04000505 RID: 1285
		None,
		/// <summary>
		/// Represents a schema element implementing <see cref="T:Microsoft.Data.Edm.IEdmSchemaType" />.
		/// </summary>
		// Token: 0x04000506 RID: 1286
		TypeDefinition,
		/// <summary>
		/// Represents a schema element implementing <see cref="T:Microsoft.Data.Edm.IEdmFunction" />.
		/// </summary>
		// Token: 0x04000507 RID: 1287
		Function,
		/// <summary>
		/// Represents a schema element implementing <see cref="T:Microsoft.Data.Edm.IEdmValueTerm" />.
		/// </summary>
		// Token: 0x04000508 RID: 1288
		ValueTerm,
		/// <summary>
		/// Represents a schema element implementing <see cref="T:Microsoft.Data.Edm.IEdmEntityContainer" />
		/// </summary>
		// Token: 0x04000509 RID: 1289
		EntityContainer
	}
}
