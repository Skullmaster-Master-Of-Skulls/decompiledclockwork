using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Defines EDM metatypes.
	/// </summary>
	// Token: 0x020001C3 RID: 451
	public enum EdmTypeKind
	{
		/// <summary>
		/// Represents a type with an unknown or error kind.
		/// </summary>
		// Token: 0x0400050B RID: 1291
		None,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmPrimitiveType" />. 
		/// </summary>
		// Token: 0x0400050C RID: 1292
		Primitive,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmEntityType" />. 
		/// </summary>
		// Token: 0x0400050D RID: 1293
		Entity,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmComplexType" />. 
		/// </summary>
		// Token: 0x0400050E RID: 1294
		Complex,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmRowType" />. 
		/// </summary>
		// Token: 0x0400050F RID: 1295
		Row,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmCollectionType" />. 
		/// </summary>
		// Token: 0x04000510 RID: 1296
		Collection,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmEntityReferenceType" />.
		/// </summary>
		// Token: 0x04000511 RID: 1297
		EntityReference,
		/// <summary>
		/// Represents a type implementing <see cref="T:Microsoft.Data.Edm.IEdmEnumType" />.
		/// </summary>
		// Token: 0x04000512 RID: 1298
		Enum
	}
}
