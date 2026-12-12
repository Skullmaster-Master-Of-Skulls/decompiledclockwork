using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a definition of an EDM entity type.
	/// </summary>
	// Token: 0x02000037 RID: 55
	public interface IEdmEntityType : IEdmStructuredType, IEdmSchemaType, IEdmType, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Gets the structural properties of the entity type that make up the entity key.
		/// </summary>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000B0 RID: 176
		IEnumerable<IEdmStructuralProperty> DeclaredKey { get; }
	}
}
